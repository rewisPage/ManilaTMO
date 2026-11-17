"""Offline converter for the inspected PSA 2026-Q3 workbook; standard library only.

No SQL connection. Source bytes are pinned to the owner-supplied official download.
Do not use this converter for another release without reviewing its hierarchy.
"""
import argparse
import collections
import csv
import hashlib
import json
from pathlib import Path
import re
import xml.etree.ElementTree as ET
import zipfile

SOURCE_SHA256 = "8aad47f84e4f6317dc4222b9fe35d36b5d71f2b74ad8f0c7622289c131dc9a59"
SOURCE_URL = "https://psa.gov.ph/system/files/scd/PSGC-3Q-2026-Publication-Datafile.xlsx"
VERSION = "PSA PSGC 2026-Q3 (2026-09-30)"
NS = {"s": "http://schemas.openxmlformats.org/spreadsheetml/2006/main"}
FIELDS = ["RegionCode", "RegionName", "ProvinceCode", "ProvinceName",
          "CityMunicipalityCode", "CityMunicipalityName", "BarangayCode", "BarangayName", "SourceVersion"]


def digest(data):
    return hashlib.sha256(data).hexdigest()


def sheet_rows(book, title):
    strings = []
    if "xl/sharedStrings.xml" in book.namelist():
        for item in ET.fromstring(book.read("xl/sharedStrings.xml")):
            strings.append("".join(t.text or "" for t in item.iterfind(".//s:t", NS)))
    relations = {r.attrib["Id"]: r.attrib["Target"] for r in
                 ET.fromstring(book.read("xl/_rels/workbook.xml.rels"))}
    sheets = ET.fromstring(book.read("xl/workbook.xml"))
    sheet = next(s for s in sheets.findall("s:sheets/s:sheet", NS) if s.attrib["name"] == title)
    target = relations[sheet.attrib["{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id"]]
    path = target.lstrip("/") if target.startswith("/") else "xl/" + target
    for row in ET.fromstring(book.read(path)).findall("s:sheetData/s:row", NS):
        result = {}
        for cell in row:
            column = re.sub(r"\d", "", cell.attrib["r"])
            value = cell.find("s:v", NS)
            text = value.text if value is not None else ""
            if cell.attrib.get("t") == "s":
                text = strings[int(text)]
            elif cell.attrib.get("t") == "inlineStr":
                text = "".join(t.text or "" for t in cell.iterfind(".//s:t", NS))
            result[column] = (text or "").strip()
        yield result


def code(value):
    # Excel stores some codes numerically, losing their leading zero.
    if not re.fullmatch(r"[0-9]{1,10}", value):
        raise ValueError("Invalid PSGC code")
    return value.zfill(10)


def normalize(raw):
    records = {}
    for row in raw:
        level = row.get("E", "")
        if not level:  # Non-province grouping labels and footnote, never geographic parents.
            continue
        if level not in {"Reg", "Prov", "City", "Mun", "SubMun", "Bgy"}:
            raise ValueError("Unknown geographic level")
        key = code(row["B"])
        if key in records or not row.get("C"):
            raise ValueError("Duplicate code or missing name")
        records[key] = (level, row["C"].strip())
    counts = collections.Counter(level for level, _ in records.values())
    if counts != {"Reg": 18, "Prov": 82, "City": 149, "Mun": 1493, "SubMun": 14, "Bgy": 42010}:
        raise ValueError(f"Release counts differ: {counts}")
    output = []
    for key, (level, name) in sorted(records.items()):
        if level != "Bgy":
            continue
        region = key[:2] + "00000000"
        city = key[:7] + "000"
        if records.get(city, (None,))[0] == "SubMun":
            if not city.startswith("13806"):
                raise ValueError("Unreviewed sub-municipality")
            city = "1380600000"
        if records.get(region, (None,))[0] != "Reg" or records.get(city, (None,))[0] not in {"City", "Mun"}:
            raise ValueError(f"Unresolved region/city parent: {key}")
        province = key[:5] + "00000"
        if records.get(province, (None,))[0] != "Prov":
            province = ""
        values = [region, records[region][1], province, records[province][1] if province else "",
                  city, records[city][1], key, name, VERSION]
        for value, limit in zip(values, [10, 100, 10, 100, 10, 120, 10, 150, 40]):
            if len(value.encode("utf-16-le")) // 2 > limit:
                raise ValueError("Source text exceeds approved SQL length")
        output.append(dict(zip(FIELDS, values)))
    if sum(r["CityMunicipalityCode"] == "1380600000" for r in output) != 897:
        raise ValueError("Manila count differs")
    return output, dict(counts)


def prepare(workbook, destination):
    source = workbook.read_bytes()
    if digest(source) != SOURCE_SHA256:
        raise ValueError("Workbook checksum differs from inspected release; stop for review")
    with zipfile.ZipFile(workbook) as book:
        metadata = {r.get("A"): r.get("B") for r in sheet_rows(book, "Metadata")}
        if metadata.get("Publication date:") != "30 September 2026" or metadata.get("Originator:") != "Philippine Statistics Authority (PSA)":
            raise ValueError("Metadata differs")
        raw = list(sheet_rows(book, "PSGC"))
        if [raw[0].get(c) for c in ("B", "C", "E")] != ["10-digit PSGC", "Name", "Geographic Level"]:
            raise ValueError("PSGC headers differ")
        rows, counts = normalize(raw[1:])
        summary = list(sheet_rows(book, "National Summary"))
        if not any(r.get("A") == "As of 30 September 2026" for r in summary):
            raise ValueError("National Summary release differs")
        for region in {r["RegionCode"] for r in rows}:
            published = next(r for r in summary if r.get("A") == region)
            if sum(r["RegionCode"] == region for r in rows) != int(published["G"]):
                raise ValueError("Regional barangay total differs")
    destination.mkdir(parents=True, exist_ok=True)
    csv_path = destination / "psgc-2026-q3.csv"
    with csv_path.open("w", encoding="utf-8", newline="") as out:
        writer = csv.DictWriter(out, fieldnames=FIELDS, lineterminator="\n")
        writer.writeheader()
        writer.writerows(rows)
    manifest = {"sourceVersion": VERSION, "sourceUrl": SOURCE_URL,
                "sourceFile": workbook.name, "sourceSha256": SOURCE_SHA256,
                "receivedOn": "2026-11-17", "acquisition": "Owner downloaded from PSA; supplied local workbook",
                "csvSha256": digest(csv_path.read_bytes()), "rowCount": len(rows),
                "manilaCount": 897, "levels": counts,
                "mapping": "PSGC B/C/E; explicit level parents; SubMun -> Manila; absent Prov -> NULL; trim names; preserve annotations",
                "excludedSheet": "Prov Sum contains stale June 2020 totals; not used"}
    (destination / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    print(f"PASS: {len(rows)} unique barangays; 18 regional totals; 897 Manila. CSV SHA256={manifest['csvSha256']}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("workbook", type=Path)
    parser.add_argument("--output", type=Path, default=Path(__file__).parent / "reference")
    args = parser.parse_args()
    prepare(args.workbook, args.output)
