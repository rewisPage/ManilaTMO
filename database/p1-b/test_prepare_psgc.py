"""Offline regression tests for the inspected release; no SQL or workbook writes."""
import csv
from pathlib import Path
import sys
import unittest
import zipfile

import prepare_psgc as p


class ReleaseTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        with zipfile.ZipFile(WORKBOOK) as book:
            cls.raw = list(p.sheet_rows(book, "PSGC"))[1:]
        cls.rows, _ = p.normalize(cls.raw)
        cls.by_code = {r["BarangayCode"]: r for r in cls.rows}

    def test_source_bytes(self):
        self.assertEqual(p.digest(WORKBOOK.read_bytes()), p.SOURCE_SHA256)

    def test_checked_in_csv_matches_every_normalized_field(self):
        with (Path(__file__).parent / "reference/psgc-2026-q3.csv").open(encoding="utf-8", newline="") as source:
            self.assertEqual(list(csv.DictReader(source)), self.rows)

    def test_all_manila_districts(self):
        manila = [r for r in self.rows if r["CityMunicipalityCode"] == "1380600000"]
        self.assertEqual(len(manila), 897)
        self.assertEqual(len({r["BarangayCode"][:7] for r in manila}), 14)
        self.assertTrue(all(not r["ProvinceCode"] and not r["ProvinceName"] for r in manila))

    def test_special_groups_are_not_provinces(self):
        for prefix in ("09901", "19999"):
            rows = [r for r in self.rows if r["BarangayCode"].startswith(prefix)]
            self.assertTrue(rows)
            self.assertTrue(all(not r["ProvinceCode"] for r in rows))

    def test_leading_zero(self):
        self.assertEqual(p.code("100000000"), "0100000000")
        self.assertEqual(p.code("0100000000"), "0100000000")
        for invalid in ("1.0", "-1", "12345678901", "ABC", ""):
            with self.assertRaises(ValueError):
                p.code(invalid)

    def test_duplicate_code_rejected(self):
        with self.assertRaisesRegex(ValueError, "Duplicate"):
            p.normalize(self.raw + [self.raw[0]])

    def test_missing_parent_rejected(self):
        changed = [dict(r) for r in self.raw]
        barangay = next(r for r in changed if r.get("E") == "Bgy")
        barangay["B"] = "1399900001"
        with self.assertRaisesRegex(ValueError, "Unresolved"):
            p.normalize(changed)

    def test_missing_barangay_rejected(self):
        removed = next(i for i, r in enumerate(self.raw) if r.get("E") == "Bgy")
        with self.assertRaisesRegex(ValueError, "counts"):
            p.normalize(self.raw[:removed] + self.raw[removed + 1:])


if __name__ == "__main__":
    WORKBOOK = Path(sys.argv.pop(1))
    unittest.main()
