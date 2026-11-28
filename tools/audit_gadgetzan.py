"""Inventory GANGS from the exact target CardDefs; registration is not behavior coverage."""
import argparse
import csv
import re
import xml.etree.ElementTree as ET
from pathlib import Path

from sim_comments import CARDS, card_comment_lines, header_span, has_card_comments

BUILD = 256589
SET = 25
FOLDER = "0025-龙争虎斗加基森"
FIELDS = ("dbf_id", "card_id", "collectible", "card_type", "name_zh", "name_en", "text_zh", "text_en",
          "sim_path", "sim_status", "header_matches", "behavior_audit")


def read_gangs(path):
    events = ET.iterparse(path, events=("start", "end"))
    _, root = next(events)
    if root.tag != "CardDefs" or root.get("build") != str(BUILD):
        raise ValueError(f"Expected CardDefs build={BUILD}; found {root.tag} build={root.get('build')}")
    rows = []
    for event, node in events:
        if event != "end" or node.tag != "Entity":
            continue
        tags = {tag.get("enumID"): tag.get("value") for tag in node.findall("Tag")}
        if tags.get("183") == str(SET):
            card_id = node.attrib["CardID"]
            dbf = int(node.attrib["ID"])
            if dbf <= 0:
                raise ValueError(f"Invalid DBF ID for {card_id}: {dbf}")
            rows.append((dbf, card_id, tags.get("321") == "1", int(tags.get("202") or 0), card_comment_lines(node)))
        node.clear()
        root.clear()
    rows.sort(key=lambda row: row[0])
    if len({r[0] for r in rows}) != len(rows) or len({r[1] for r in rows}) != len(rows):
        raise ValueError("Duplicate DBF ID or card ID in GANGS")
    collectible = [r for r in rows if r[2]]
    noncollectible = [r for r in rows if not r[2]]
    if (len(collectible), len(noncollectible)) != (132, 106):
        raise ValueError(f"Expected 132 collectible and 106 noncollectible; found {len(collectible)} and {len(noncollectible)}")
    if (collectible[0][1], collectible[-1][1]) != ("CFM_039", "CFM_672"):
        raise ValueError("Collectible DBF order does not match the requested first/last card")
    return rows


def inventory(rows, cards):
    by_id = {}
    for sim in cards.rglob("Sim_*.cs"):
        by_id.setdefault(sim.stem[4:], []).append(sim)
    for dbf, card_id, collectible, card_type, comments in rows:
        paths = by_id.get(card_id, [])
        expected = cards / FOLDER / ("ENCHANTMENT" if card_type == 6 else "") / f"Sim_{card_id}.cs"
        matches = "not_applicable"
        if len(paths) != 1:
            status = "missing" if not paths else "duplicate_sim"
        else:
            sim = paths[0]
            source = sim.read_text(encoding="utf-8-sig")
            try:
                lines, start, end = header_span(source)
                actual = tuple(line[2:].strip() for line in lines[start:end])
                matches = "yes" if has_card_comments(source) and actual == comments else "no"
            except ValueError:
                matches = "no"
            registered = re.search(r'^\s*\[CardSim\("' + re.escape(card_id) + r'"\)\]', source, re.M)
            rules = re.search(r'^\s*internal static CardRules Rules\b', source, re.M)
            if sim != expected:
                status = "wrong_directory"
            elif card_type == 6:
                status = "enchantment_review_required"
            elif registered and rules:
                status = "registered_not_behavior_verified"
            else:
                status = "skeleton_or_unregistered"
        yield (dbf, card_id, int(collectible), card_type, *comments,
               ";".join(p.relative_to(cards).as_posix() for p in sorted(paths)), status, matches, "pending_manual_review")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("carddefs", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--cards", type=Path, default=CARDS)
    args = parser.parse_args()
    rows = read_gangs(args.carddefs)
    with args.output.open("w", encoding="utf-8", newline="") as out:
        writer = csv.writer(out, delimiter="\t", lineterminator="\n")
        writer.writerow(FIELDS)
        writer.writerows(inventory(rows, args.cards))
    print(f"Build {BUILD}: 132 collectible + 106 noncollectible, DBF-sorted inventory written. Behavior remains unverified.")


if __name__ == "__main__":
    main()
