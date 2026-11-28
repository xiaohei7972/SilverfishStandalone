import tempfile
import unittest
import xml.etree.ElementTree as ET
from pathlib import Path

from audit_gadgetzan import FOLDER, inventory, read_gangs


class GadgetzanAuditTests(unittest.TestCase):
    def fixture(self, path, build="256589", omit_last=False):
        root = ET.Element("CardDefs", build=build)
        entries = [(100, "CFM_039", True)] + [(i, f"TEST_{i}", True) for i in range(101, 231)] + [(231, "CFM_672", True)]
        entries += [(i, f"TOKEN_{i}", False) for i in range(232, 338)]
        if omit_last:
            entries.pop()
        for dbf, card_id, collectible in reversed(entries):
            entity = ET.SubElement(root, "Entity", CardID=card_id, ID=str(dbf))
            for key, value in [(183, 25), (202, 4), (321, int(collectible))]:
                ET.SubElement(entity, "Tag", enumID=str(key), value=str(value))
            name = ET.SubElement(entity, "Tag", enumID="185")
            ET.SubElement(name, "zhCN").text = "测试"
            ET.SubElement(name, "enUS").text = "Test"
        ET.ElementTree(root).write(path, encoding="utf-8", xml_declaration=True)

    def test_dbf_order_and_exact_counts(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "CardDefs.xml"
            self.fixture(path)
            rows = read_gangs(path)
            self.assertEqual(list(range(100, 338)), [r[0] for r in rows])
            self.assertEqual(132, sum(r[2] for r in rows))
            self.assertEqual(106, sum(not r[2] for r in rows))

    def test_wrong_build_and_incomplete_catalog_rejected(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "CardDefs.xml"
            self.fixture(path, build="1")
            with self.assertRaisesRegex(ValueError, "build"):
                read_gangs(path)
            self.fixture(path, omit_last=True)
            with self.assertRaisesRegex(ValueError, "132 collectible"):
                read_gangs(path)

    def test_registration_does_not_claim_behavior_coverage(self):
        with tempfile.TemporaryDirectory() as tmp:
            cards = Path(tmp)
            folder = cards / FOLDER
            folder.mkdir()
            path = folder / "Sim_CFM_039.cs"
            path.write_text('namespace Silverfish.Simulation.Cards;\n// 测试\n// Test\n// 无卡面描述。\n// No card text.\n[CardSim("CFM_039")]\ninternal static class Sim_CFM_039\n{\n    internal static CardRules Rules { get; } = new();\n}\n', encoding="utf-8")
            row = (100, "CFM_039", True, 4, ("测试", "Test", "无卡面描述。", "No card text."))
            result = list(inventory([row], cards))[0]
            self.assertEqual(("registered_not_behavior_verified", "yes", "pending_manual_review"), result[-3:])
            path.unlink()
            self.assertEqual("missing", list(inventory([row], cards))[0][-3])


if __name__ == "__main__":
    unittest.main()
