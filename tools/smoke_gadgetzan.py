"""Attempt a legal CLI play for each collectible in the exact GANGS catalog.
A smoke pass is not proof of all card branches or effects.
"""
import argparse
import csv
import json
import subprocess
import tempfile
from pathlib import Path
from audit_gadgetzan import read_gangs


def make_scene(card_id):
    def entity(i, cid, player, order=None, attack=0, hp=30):
        e = {'id': {'value': i}, 'cardId': cid, 'owner': {'value': player}, 'controller': {'value': player}}
        if order is not None:
            e.update(playOrder=order, character={'attack': attack, 'maximumHealth': hp, 'damage': 1})
        return e
    def player(p, hero, board, hand, deck):
        return {'id': {'value': p}, 'hero': {'value': hero}, 'manaCrystals': 10, 'manaSpent': 0,
                'zones': {k: [{'value': i} for i in ids] for k, ids in [('play', board), ('hand', hand), ('deck', deck)]}}
    return {'cardSet': 'starter', 'cards': [
        {'definition': {'cardId': 'smoke-hero', 'kind': 'hero', 'printedCost': 0, 'printedHealth': 30}},
        {'definition': {'cardId': 'smoke-minion', 'kind': 'minion', 'printedCost': 1, 'printedAttack': 2, 'printedHealth': 4}},
        {'definition': {'cardId': 'smoke-large', 'kind': 'minion', 'printedCost': 4, 'printedAttack': 5, 'printedHealth': 8}}],
        'players': [player(1, 10, [10, 12, 13], [11, 14, 15], [16, 17]), player(2, 20, [20, 22, 23, 24], [21], [25, 26])],
        'entities': [entity(10, 'smoke-hero', 1, 1), entity(20, 'smoke-hero', 2, 2), entity(11, card_id, 1),
                     entity(12, 'smoke-minion', 1, 3, 2, 4), entity(13, 'smoke-large', 1, 4, 5, 8),
                     entity(22, 'smoke-minion', 2, 5, 2, 4), entity(23, 'smoke-minion', 2, 6, 2, 4),
                     entity(24, 'smoke-large', 2, 7, 5, 8), entity(14, 'smoke-minion', 1), entity(15, 'smoke-large', 1),
                     entity(16, 'smoke-minion', 1), entity(17, 'smoke-large', 1), entity(21, 'smoke-minion', 2),
                     entity(25, 'smoke-minion', 2), entity(26, 'smoke-large', 2)],
        'activePlayer': {'value': 1}, 'actions': []}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('carddefs', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--cli', type=Path, default=Path('src/Silverfish.Cli/bin/Release/net8.0/Silverfish.Cli.dll'))
    args = parser.parse_args()
    rows = [r for r in read_gangs(args.carddefs) if r[2]]
    if not args.cli.is_file():
        parser.error('Build the Release CLI first; DLL not found: ' + str(args.cli))
    def call(scene_path, scene):
        scene_path.write_text(json.dumps(scene, ensure_ascii=False), encoding='utf-8')
        r = subprocess.run(['dotnet', str(args.cli.resolve()), 'simulate', str(scene_path)], capture_output=True,
                           text=True, encoding='utf-8', timeout=60, check=False)
        if r.returncode:
            raise RuntimeError(r.stderr.strip() or r.stdout.strip() or str(r.returncode))
        return json.loads(r.stdout)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory() as td, args.output.open('w', encoding='utf-8', newline='') as out:
        writer = csv.writer(out, delimiter='\t', lineterminator='\n')
        writer.writerow(['dbf_id', 'card_id', 'status', 'detail'])
        path = Path(td) / 'scene.json'
        failed = 0
        for dbf, cid, *_ in rows:
            status, detail = 'pass', ''
            try:
                scene = make_scene(cid)
                before = call(path, scene)
                if before.get('cardDataBuild') != 256589:
                    raise RuntimeError('Unexpected card data build: ' + str(before.get('cardDataBuild')))
                actions = [a for a in before['legalActions'] if a['kind'] == 'playCard' and a.get('source', {}).get('value') == 11]
                if not actions:
                    status, detail = 'no_legal_play', 'Fixed fixture has no legal play; requires targeted review.'
                else:
                    scene['actions'] = [actions[0]]
                    after = call(path, scene)
                    if after.get('pendingPlayChoice') is not None:
                        status, detail = 'pending_choice', 'First play only; continuation requires targeted test.'
                    else:
                        detail = 'One legal action executed; branch completeness not assessed.'
            except (RuntimeError, ValueError, KeyError, OSError, subprocess.TimeoutExpired) as ex:
                status, detail = 'error', str(ex)
            failed += status != 'pass'
            writer.writerow([dbf, cid, status, detail])
        print(f'{len(rows)-failed}/{len(rows)} single-play smoke passes; {failed} require review.')
        return int(failed != 0)


if __name__ == '__main__':
    raise SystemExit(main())
