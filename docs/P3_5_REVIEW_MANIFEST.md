# P3.5-A review manifest - version 1

This is the initial five-record review. The later owner-approved
[47-record expansion](P3_5_EXPANSION_REVIEW.md) raises the current active catalog
to 52 and supersedes the initial hold decisions for 39 candidate subjects.

1 December 2026 (Asia/Manila). **The owner approved these five exact records.**
See [approval snapshot](p3-5-review/approved-dataset.json). The owner separately
approved application execution on 2 December 2026; all five records are imported
as IDs 4-8. A matching rerun inserted zero. See [verification](P3_5_VERIFICATION.md).

Owner permits official national LTO references with clear coursework labels. These are published reference amounts, not certified Manila ordinance rates or a legal-currentness determination.

## Proposed dataset: 5 records

Codes are project-defined and are not government violation codes. Every proposed name begins with `LTO reference -`; every description identifies national coursework use. The current five project categories are unchanged.

| Project code | Proposed name | Category | PHP | Source pages/items | Status |
|---|---|---|---:|---|---|
| MTMO-REF-0001 | LTO reference - Driving without a valid license | Licensing and Permits | 3000.00 | SRC-P1-A, SRC-P5-5.1.1; pages 1,8 | Imported 2026-12-02 |
| MTMO-REF-0002 | LTO reference - PUV passenger seatbelt/signage duty (driver) | Driving Behavior | 3000.00 | SRC-P1-G.2; pages 2 | Imported 2026-12-02 |
| MTMO-REF-0003 | LTO reference - Failure to carry license or registration documents | Licensing and Permits | 1000.00 | SRC-P1-I; pages 2 | Imported 2026-12-02 |
| MTMO-REF-0004 | LTO reference - Load extending beyond vehicle width without permit | Parking and Road Use | 1000.00 | SRC-P3-A; pages 4 | Imported 2026-12-02 |
| MTMO-REF-0005 | LTO reference - Passenger bus/truck cargo above 160 kg (driver) | Parking and Road Use | 1000.00 | SRC-P3-C; pages 4 | Imported 2026-12-02 |

### MTMO-REF-0001

National LTO reference for coursework; not a Manila ordinance rate. Driving without a valid or appropriate license, including expired, revoked, suspended or fake credentials, wrong restriction/class, tourist foreign-license use beyond 90 days, or an unaccompanied student driver. Driver amount only. LTO also lists one-year disqualification; the app does not administer it. Source: compiled PDF Part 1 A, p1; official LTMS driving A.

Field lengths (UTF-16 units): ViolationCode 13, ViolationName 47, ViolationDescription 433, Category 21.
Evidence: LTO-DRIVING clause A. Official LTMS fixed amount selected; reject unofficial escalation. Driver context only.

### MTMO-REF-0002

National LTO reference for coursework; not a Manila ordinance rate. PUV driver failure to require passenger seatbelt use or provide the specified front-seat seatbelt signage. PHP 3,000 is the driver portion only; the source separately makes the operator liable. Do not combine both liabilities in this driver charge. Source: compiled PDF Part 1 G.2, p2; official LTMS driving G.2.

Field lengths (UTF-16 units): ViolationCode 13, ViolationName 60, ViolationDescription 380, Category 16.
Evidence: LTO-DRIVING clause G.2. PUV driver portion only; separate operator liability is not added.

### MTMO-REF-0003

National LTO reference for coursework; not a Manila ordinance rate. Failure to carry the required driver license, certificate of registration or official receipt while driving. Do not treat a recognized electronic credential as missing solely because no physical card is shown. One reference definition; no automatic charge per missing document. Source: compiled PDF Part 1 I, p2; official LTMS driving I.

Field lengths (UTF-16 units): ViolationCode 13, ViolationName 66, ViolationDescription 405, Category 21.
Evidence: LTO-DRIVING clause I, LTO-EDL clause Sections 5, 9-10. Official fixed document-carrying reference; accepted electronic credentials remain valid where recognized.

### MTMO-REF-0004

National LTO reference for coursework; not a Manila ordinance rate. Driver operates a motor vehicle with any part of its load extending beyond its projected width without a special permit. Fixed driver reference fine; no automatic dimension or permit determination. Source: compiled PDF Part 3 A, p4; official LTMS dimension/load A.

Field lengths (UTF-16 units): ViolationCode 13, ViolationName 66, ViolationDescription 332, Category 20.
Evidence: LTO-LOAD clause A. Official LTMS explicitly identifies driver liability and PHP 1,000.

### MTMO-REF-0005

National LTO reference for coursework; not a Manila ordinance rate. Operating a passenger bus/truck with cargo exceeding 160 kilograms as described in the source. PHP 1,000 is represented for the driver only; no additional conductor amount is added. Do not reinterpret this as 160 kg above registered payload. Source: compiled PDF Part 3 C, p4; official LTMS dimension/load C.

Field lengths (UTF-16 units): ViolationCode 13, ViolationName 63, ViolationDescription 376, Category 20.
Evidence: LTO-LOAD clause C. Driver portion only; no conductor amount added and no automatic cargo assessment.

## Reconciliation and exclusions

115 source occurrences - 18 repeated-subject occurrences = 97 canonical review candidates. Of those, 5 are proposed and 92 are held/excluded. The 18 repeats are 15 franchise restatements plus invalid-license, expired-registration and DUI restatements. Similar subsets remain separate held candidates and are cross-linked; 97 is not a claim of 97 legally distinct offenses.

| Primary hold/exclusion reason | Candidates |
|---|---:|
| H-AMOUNT | 2 |
| H-CONFLICT | 6 |
| H-LIABILITY | 5 |
| H-MISSING | 36 |
| H-SCHEDULE | 6 |
| H-UNVERIFIED | 3 |
| X-ADMIN | 2 |
| X-COURT | 2 |
| X-FRANCHISE | 25 |
| X-GENERIC | 3 |
| X-TOLL | 2 |

All held/excluded candidates have no proposed SQL record or import fine. Listed source amounts remain in source-register.json; blank amounts never mean zero. No offense-tier or vehicle-class variant has been synthesized.

## Complete candidate review

| Candidate | Source item / pages | Name | Proposed category | Fine structure | Status / reason |
|---|---|---|---|---|---|
| C001 | SRC-P1-A / 1,8 | Driving without a valid driver's license / conductor's permit | Licensing and Permits | fixed, conflicting-source | PROPOSED / P: Official LTMS fixed amount selected; reject unofficial escalation. Driver context only. |
| C002 | SRC-P1-B / 1 | Driving a motor vehicle used in the commission of a crime upon conviction by a regular court of competent jurisdiction | Driving Behavior | fixed | EXCLUDED / X-COURT: Requires court conviction and ancillary criminal consequences. |
| C003 | SRC-P1-C / 1 | Commission of a crime in the course of apprehension upon conviction by a regular court of competent jurisdiction | Driving Behavior | fixed | EXCLUDED / X-COURT: Requires court conviction; not ordinary catalog charging. |
| C004 | SRC-P1-D / 1,8 | Driving a motor vehicle under the influence of alcohol, dangerous drugs and/or similar substance upon final conviction by a regular court of competent jurisdiction (Section 12, R.A. 10586) | Driving Behavior | missing, range/cap, conflicting-source | HOLD / H-AMOUNT: DUI IRR uses outcome-dependent ranges; no single fixed fine. Reject Part 5 conviction-count simplification. |
| C005 | SRC-P1-E / 2 | Reckless driving | Driving Behavior | offense-dependent | HOLD / H-SCHEDULE: Requires offense tier; registration wording needs legal-context review. |
| C006 | SRC-P1-F / 2 | Submission of fake documents in relation to the application for a driver's license (new/renewal) | Licensing and Permits | fixed, conflicting-source | HOLD / H-CONFLICT: RA 10930 section 4 specifies PHP 20,000 for application falsification; PDF/older LTMS PHP 3,000 cannot be imported as current. |
| C007 | SRC-P1-G.1 / 2 | Failure to wear the prescribed seatbelt device | Driving Behavior | offense-dependent | HOLD / H-SCHEDULE: Do not choose first offense; seatbelt/child-restraint context also needs review. |
| C008 | SRC-P1-G.2 / 2 | Failure to require his/her passenger/s to wear the prescribed seatbelt device (Section 12, R.A. 8750) | Driving Behavior | fixed | PROPOSED / P: PUV driver portion only; separate operator liability is not added. |
| C009 | SRC-P1-H / 2 | Failure to wear the standard protective motorcycle helmet or failure to require the back rider to wear the standard protective motorcycle helmet, under R.A. 10054 | Driving Behavior | offense-dependent | HOLD / H-SCHEDULE: Helmet offenses have tiers; no default or first-offense selection. |
| C010 | SRC-P1-I / 2 | Failure to carry driver's license, certificate of registration or official receipt while driving a motor vehicle | Licensing and Permits | fixed | PROPOSED / P: Official fixed document-carrying reference; accepted electronic credentials remain valid where recognized. |
| C011 | SRC-P1-J / 2 | All other violations of traffic rules and regulations* | No reasonable existing category | fixed | EXCLUDED / X-GENERIC: Generic catch-all; never use it to fill missing itemized fines. |
| C012 | SRC-P2-A / 3,8 | Driving an unregistered motor vehicle | Licensing and Permits | fixed | HOLD / H-LIABILITY: Official MC AVT-2015-1930 separates owner PHP 10,000 from driver PHP 1,000 in its four-wheel context; cannot attach owner liability to a driver silently. |
| C013 | SRC-P2-B / 3 | Unauthorized motor vehicle modification | Vehicle Condition | fixed | HOLD / H-LIABILITY: Amount corroborated by LTMS; driver versus owner liability and applicable modification context unresolved. |
| C014 | SRC-P2-C / 3 | Operating a right hand drive motor vehicle | Vehicle Condition | fixed | HOLD / H-LIABILITY: Amount corroborated; statutory exemptions and responsible party not resolved for this initial subset. |
| C015 | SRC-P2-D / 3 | Motor vehicle operating without or with defective / improper / unauthorized accessories, devices, equipment and parts | Vehicle Condition | fixed | HOLD / H-LIABILITY: Broad equipment group; driver/owner liability and specific equipment rules unresolved. |
| C016 | SRC-P2-E / 3 | Failure to attach or improper attachment / tampering of authorized motor vehicle license plates and/or third plate sticker | Licensing and Permits | fixed, conflicting-source | HOLD / H-LIABILITY: Owner liability appears in official four-wheel circular; amended motorcycle plate rules require separate treatment. |
| C017 | SRC-P2-F / 4 | Smoke belching (Section 46, RA 8749) | Vehicle Condition | offense-dependent, range/cap | HOLD / H-SCHEDULE: Not-to-exceed amounts are ceilings, not fixed fines. |
| C018 | SRC-P2-G / 4 | Fraud in relation to the registration of the motor vehicle and/or its renewal | Licensing and Permits | fixed | EXCLUDED / X-ADMIN: Registration fraud is an administrative matter with impoundment/registration consequences; outside initial driver subset. |
| C019 | SRC-P2-H / 4 | All other violation in connection with motor vehicle registration renewal/operation | No reasonable existing category | fixed | EXCLUDED / X-GENERIC: Generic registration catch-all; no specific conduct selected. |
| C020 | SRC-P3-A / 4 | Load extending beyond projected width without permit | Parking and Road Use | fixed | PROPOSED / P: Official LTMS explicitly identifies driver liability and PHP 1,000. |
| C021 | SRC-P3-B / 4 | Axle overloading | Parking and Road Use | calculated | HOLD / H-AMOUNT: 25% MVUC depends on vehicle and weight/tolerance inputs; no fixed amount. |
| C022 | SRC-P3-C / 4 | Operating a passenger bus/truck with cargo exceeding 160 kilograms | Parking and Road Use | fixed | PROPOSED / P: Driver portion only; no conductor amount added and no automatic cargo assessment. |
| C023 | SRC-P4-1 / 5 | Colorum Violation | Licensing and Permits | offense-dependent, vehicle-dependent, missing | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C024 | SRC-P4-2 / 5,12 | Refusal to render service to the public or convey passenger to destination* | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C025 | SRC-P4-3 / 5,12 | Overcharging / undercharging of fare* | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C026 | SRC-P4-4 / 6 | Failure to provide proper body markings | Vehicle Condition | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C027 | SRC-P4-5 / 6,12 | No franchise / Certificate of Convenience or evidence of franchise presented during apprehension or carried inside the motor vehicle* | Licensing and Permits | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C028 | SRC-P4-6 / 6,12 | Fraud and falsities such as presentation of fake and spurious CPC, OR/CR, plates, stickers and tags* | Licensing and Permits | missing | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C029 | SRC-P4-7 / 6 | Employing reckless, insolent, discourteous or arrogant drivers | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C030 | SRC-P4-8 / 6 | Allowing an unauthorized driver to drive PUV or allowing a driver to drive PUV without bringing his/her driver's license | Licensing and Permits | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C031 | SRC-P4-9 / 6,12 | Operating the units / with defective parts and accessories* | Vehicle Condition | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C032 | SRC-P4-10 / 6,12 | Failure to provide fare discount to those entitled under existing laws and pertinent Memorandum circulars of the LTFRB* | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C033 | SRC-P4-11 / 6 | Failure to provide the Board with complete, correct, and updated operator's information (such as, but not limited to address, contact numbers, list of drivers, etc.) and other forms of misrepresentation | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C034 | SRC-P4-12 / 6 | Failure to display "No Smoking" signage and/or allowing personnel or passenger to smoke inside the vehicle | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C035 | SRC-P4-13 / 6,12 | Fast, tampered, defective taximeter or operating without or with an old seal taximeter (TX only)* | Vehicle Condition | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C036 | SRC-P4-14 / 6,12 | Tampered, broken, joined, reconnected, fake or altered sealing wire (TX only)* | Vehicle Condition | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C037 | SRC-P4-15 / 6 | Violation of color scheme or design / Adoption of new color design without authority from the Board (PUB and TX only) | Vehicle Condition | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C038 | SRC-P4-16 / 7 | Unregistered or unauthorized trade/business name (PUB and TX only) | Licensing and Permits | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C039 | SRC-P4-17 / 7 | No Panel Route (PUJ, PUB, UV) | Parking and Road Use | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C040 | SRC-P4-18 / 7,12 | No sign board* (PUJ, PUB, UV) | Parking and Road Use | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C041 | SRC-P4-19 / 7,12 | Pick and Drop of Passengers outside the terminal (PUJ, PUB, UV)* | Parking and Road Use | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C042 | SRC-P4-20 / 7,12 | Carrying of illegal and/or prohibited cargoes* | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C043 | SRC-P4-21 / 7,12 | Failure to provide fire extinguisher and required "STOP and GO" signage for use of each vehicle (STS only)* | Vehicle Condition | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C044 | SRC-P4-22 / 7,12 | Trip cutting (PUJ, PUB, UV) | Parking and Road Use | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C045 | SRC-P4-23 / 7,12 | Failure to display fare matrix (PUJ, PUB, UV)* | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C046 | SRC-P4-24 / 7 | Failure to display the International Symbol of Accessibility inside the units and/or failure to designate seats specifically for the use of Persons with Disabilities or failure or refusal to transport PWD's (PUJ, PUB, TTS, UV) | No reasonable existing category | offense-dependent, calculated | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C047 | SRC-P4-25 / 7,12 | Breach of franchise conditions under 2011 Revised Terms and Conditions of CPC not otherwise herein provided.* | No reasonable existing category | offense-dependent | EXCLUDED / X-FRANCHISE: LTFRB operator/franchise matter outside initial driver catalog; no suitable project category for some entries. Preserve tiers and nonmonetary consequences in source register. |
| C048 | SRC-P5-5.1.2 / 8 | Expired license (1-30 days) | Licensing and Permits | fixed, conflicting-source | HOLD / H-CONFLICT: Unsupported duration split; broad invalid-license candidate already covers expired licensing. |
| C049 | SRC-P5-5.1.3 / 8 | Expired license (31+ days) | Licensing and Permits | fixed, conflicting-source | HOLD / H-CONFLICT: Unsupported 31-day threshold/PHP 10,000; preserve as conflicting evidence only. |
| C050 | SRC-P5-5.1.4 / 8 | Wrong restriction code | Licensing and Permits | offense-dependent, conflicting-source | HOLD / H-CONFLICT: Unsupported escalation and subset of invalid-license conduct. |
| C051 | SRC-P5-5.1.5 / 8 | Distracted driving (mobile phone) - RA 10913 | Driving Behavior | offense-dependent, conflicting-source | HOLD / H-SCHEDULE: RA 10913 has tiers, special PHP 30,000 contexts and exceptions omitted by the summary; no default selected. |
| C052 | SRC-P5-5.1.6 / 8 | Speeding: 1-20 kph over the limit | Driving Behavior | offense-dependent | HOLD / H-UNVERIFIED: Unofficial speed-band amounts not corroborated by reviewed official material. |
| C053 | SRC-P5-5.1.7 / 8 | Speeding: 21-40 kph over the limit | Driving Behavior | offense-dependent, missing | HOLD / H-UNVERIFIED: Unofficial speed-band amounts and absent later tiers. |
| C054 | SRC-P5-5.1.8 / 8 | Speeding: 41+ kph over the limit | Driving Behavior | fixed, missing | HOLD / H-UNVERIFIED: Unofficial speed-band amount; suspension/context not established. |
| C055 | SRC-P5-5.2.2 / 8 | Carrying children on a motorcycle - Children's Safety on Motorcycles Act (RA 10666) | Driving Behavior | offense-dependent, range/cap | HOLD / H-SCHEDULE: RA 10666 specifies tiers and conditions; vague age/knee-level summary is not the legal test. |
| C056 | SRC-P5-5.2.3 / 9 | Failure to report loss of plate | Licensing and Permits | range/cap, conflicting-source | HOLD / H-CONFLICT: RA 12209 changes reporting to 72 hours and caps base fine at PHP 5,000; source 24 hours/PHP 20,000-50,000 is inconsistent. |
| C057 | SRC-P5-5.2.4 / 9 | Fake or tampered driver's license | Licensing and Permits | range/cap, conflicting-source | HOLD / H-CONFLICT: PHP 10,000+ unsupported; distinguish use, possession, and application falsification. |
| C058 | SRC-P5-5.2.5 / 9 | Late registration renewal surcharges (in addition to the expired-registration fine) | Licensing and Permits | vehicle-dependent, calculated | EXCLUDED / X-ADMIN: Registration renewal surcharges, not a driver traffic offense; unsupported fixed figures not adopted. |
| C059 | SRC-P5-5.2.6 / 9 | Expressway RFID violations (NLEX, SLEX, TPLEX, Skyway, CAVITEX, CALAX, MCX, STAR, SCTEX) | Parking and Road Use | calculated, vehicle-dependent | EXCLUDED / X-TOLL: Toll/RFID account/payment rules outside approved system scope. |
| C060 | SRC-P5-5.2.7 / 9 | Sub-400cc motorcycle on an expressway | Parking and Road Use | fixed, conflicting-source | EXCLUDED / X-TOLL: Expressway access and combined agency penalties; no Manila applicability or additive authority established. |
| C061 | SRC-P5-5.2.8 / 9 | Other minor violations (default fine) | No reasonable existing category | fixed, conflicting-source | EXCLUDED / X-GENERIC: Unverified mixed-jurisdiction default group; no generic fine inheritance. |
| C062 | SRC-P6-1 / 11 | Parking (source item 1) | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C063 | SRC-P6-2 / 11 | Disregarding traffic signs | Traffic Signs and Signals | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C064 | SRC-P6-3 / 11 | Allowing passengers on top or cover of a motor vehicle except a truck helper | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C065 | SRC-P6-4 / 11 | Failure to provide canvass cover to cargoes or freight of trucks requiring the same | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C066 | SRC-P6-5 / 11 | Permitting passenger to ride on running board, step board or mudguard of MV while the same in motion | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C067 | SRC-P6-6 / 11 | Failure to dim headlights when approaching another motor vehicle | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C068 | SRC-P6-7 / 11 | Driving in a place not intended for traffic or into place not allowed for parking. | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C069 | SRC-P6-8 / 11 | Hitching or permitting a person or a bicycle, motorcycle, tricycle or skate roller to hitch to a motor vehicle. | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C070 | SRC-P6-9 / 11 | Driving against traffic | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C071 | SRC-P6-10 / 11 | Illegal turn (source item 10) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C072 | SRC-P6-11 / 11 | Illegal overtaking | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C073 | SRC-P6-12 / 11 | Overtaking at unsafe distance | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C074 | SRC-P6-13 / 11 | Cutting an overtaken vehicle | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C075 | SRC-P6-14 / 11 | Failure to give way to an overtaking vehicle | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C076 | SRC-P6-15 / 11 | Increasing speed when being overtaken | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C077 | SRC-P6-16 / 11 | Overtaking when left side is not visible or clear of oncoming traffic | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C078 | SRC-P6-17 / 11 | Overtaking upon a crest of a grade | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C079 | SRC-P6-18 / 11 | Overtaking upon a curve | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C080 | SRC-P6-19 / 11 | Overtaking at any railway grade crossing | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C081 | SRC-P6-20 / 11 | Overtaking at an intersection | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C082 | SRC-P6-21 / 11 | Overtaking on "men working" or "caution" sign | Traffic Signs and Signals | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C083 | SRC-P6-22 / 11 | Overtaking at no overtaking zone | Traffic Signs and Signals | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C084 | SRC-P6-23 / 11 | Failure to yield the right of way (source item 23) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C085 | SRC-P6-24 / 11 | Failure to yield the right of way (source item 24) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C086 | SRC-P6-25 / 11 | Failure to yield the right of way (source item 25) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C087 | SRC-P6-26 / 12 | Failure to stop before traversing a "through highway" or railroad crossing | Traffic Signs and Signals | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C088 | SRC-P6-27 / 12 | Failure to yield right of way (source item 27) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C089 | SRC-P6-28 / 12 | Failure to yield right of way to ambulance, police or fire department vehicles (source item 28) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C090 | SRC-P6-29 / 12 | Failure to yield right of way at a "through highway" or a "stop intersection" (source item 29) | Traffic Signs and Signals | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C091 | SRC-P6-30 / 12 | Failure to give proper signal | Traffic Signs and Signals | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C092 | SRC-P6-31 / 12 | Illegal turn (source item 31) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C093 | SRC-P6-32 / 12 | Illegal turn (source item 32) | Driving Behavior | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C094 | SRC-P6-33 / 12 | Failure to stop motor and notch handbrake of motor vehicle when unattended | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C095 | SRC-P6-34 / 12 | Unsafe towing. | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C096 | SRC-P6-35 / 12 | Obstruction | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |
| C097 | SRC-P6-36 / 12 | MC carrying more passengers other than the back rider or cargo other than the saddle bags and luggage carriers. | Parking and Road Use | missing | HOLD / H-MISSING: No individual amount in supplied PDF. Official LTMS lists the conduct under a generic catch-all; no automatic PHP 1,000 inheritance. Needs an item-specific reviewed schedule. |

## Complete source crosswalk

| Source occurrence | PDF page | Candidate | Repeated subject of |
|---|---:|---|---|
| SRC-P1-A | 1 | C001 |  |
| SRC-P1-B | 1 | C002 |  |
| SRC-P1-C | 1 | C003 |  |
| SRC-P1-D | 1 | C004 |  |
| SRC-P1-E | 2 | C005 |  |
| SRC-P1-F | 2 | C006 |  |
| SRC-P1-G.1 | 2 | C007 |  |
| SRC-P1-G.2 | 2 | C008 |  |
| SRC-P1-H | 2 | C009 |  |
| SRC-P1-I | 2 | C010 |  |
| SRC-P1-J | 2 | C011 |  |
| SRC-P2-A | 3 | C012 |  |
| SRC-P2-B | 3 | C013 |  |
| SRC-P2-C | 3 | C014 |  |
| SRC-P2-D | 3 | C015 |  |
| SRC-P2-E | 3 | C016 |  |
| SRC-P2-F | 4 | C017 |  |
| SRC-P2-G | 4 | C018 |  |
| SRC-P2-H | 4 | C019 |  |
| SRC-P3-A | 4 | C020 |  |
| SRC-P3-B | 4 | C021 |  |
| SRC-P3-C | 4 | C022 |  |
| SRC-P4-1 | 5 | C023 |  |
| SRC-P4-2 | 5 | C024 |  |
| SRC-P4-3 | 5 | C025 |  |
| SRC-P4-4 | 6 | C026 |  |
| SRC-P4-5 | 6 | C027 |  |
| SRC-P4-6 | 6 | C028 |  |
| SRC-P4-7 | 6 | C029 |  |
| SRC-P4-8 | 6 | C030 |  |
| SRC-P4-9 | 6 | C031 |  |
| SRC-P4-10 | 6 | C032 |  |
| SRC-P4-11 | 6 | C033 |  |
| SRC-P4-12 | 6 | C034 |  |
| SRC-P4-13 | 6 | C035 |  |
| SRC-P4-14 | 6 | C036 |  |
| SRC-P4-15 | 6 | C037 |  |
| SRC-P4-16 | 7 | C038 |  |
| SRC-P4-17 | 7 | C039 |  |
| SRC-P4-18 | 7 | C040 |  |
| SRC-P4-19 | 7 | C041 |  |
| SRC-P4-20 | 7 | C042 |  |
| SRC-P4-21 | 7 | C043 |  |
| SRC-P4-22 | 7 | C044 |  |
| SRC-P4-23 | 7 | C045 |  |
| SRC-P4-24 | 7 | C046 |  |
| SRC-P4-25 | 7 | C047 |  |
| SRC-P5-5.1.1 | 8 | C001 | SRC-P1-A |
| SRC-P5-5.1.2 | 8 | C048 |  |
| SRC-P5-5.1.3 | 8 | C049 |  |
| SRC-P5-5.1.4 | 8 | C050 |  |
| SRC-P5-5.1.5 | 8 | C051 |  |
| SRC-P5-5.1.6 | 8 | C052 |  |
| SRC-P5-5.1.7 | 8 | C053 |  |
| SRC-P5-5.1.8 | 8 | C054 |  |
| SRC-P5-5.1.9 | 8 | C012 | SRC-P2-A |
| SRC-P5-5.2.1 | 8 | C004 | SRC-P1-D |
| SRC-P5-5.2.2 | 8 | C055 |  |
| SRC-P5-5.2.3 | 9 | C056 |  |
| SRC-P5-5.2.4 | 9 | C057 |  |
| SRC-P5-5.2.5 | 9 | C058 |  |
| SRC-P5-5.2.6 | 9 | C059 |  |
| SRC-P5-5.2.7 | 9 | C060 |  |
| SRC-P5-5.2.8 | 9 | C061 |  |
| SRC-P6-1 | 11 | C062 |  |
| SRC-P6-2 | 11 | C063 |  |
| SRC-P6-3 | 11 | C064 |  |
| SRC-P6-4 | 11 | C065 |  |
| SRC-P6-5 | 11 | C066 |  |
| SRC-P6-6 | 11 | C067 |  |
| SRC-P6-7 | 11 | C068 |  |
| SRC-P6-8 | 11 | C069 |  |
| SRC-P6-9 | 11 | C070 |  |
| SRC-P6-10 | 11 | C071 |  |
| SRC-P6-11 | 11 | C072 |  |
| SRC-P6-12 | 11 | C073 |  |
| SRC-P6-13 | 11 | C074 |  |
| SRC-P6-14 | 11 | C075 |  |
| SRC-P6-15 | 11 | C076 |  |
| SRC-P6-16 | 11 | C077 |  |
| SRC-P6-17 | 11 | C078 |  |
| SRC-P6-18 | 11 | C079 |  |
| SRC-P6-19 | 11 | C080 |  |
| SRC-P6-20 | 11 | C081 |  |
| SRC-P6-21 | 11 | C082 |  |
| SRC-P6-22 | 11 | C083 |  |
| SRC-P6-23 | 11 | C084 |  |
| SRC-P6-24 | 11 | C085 |  |
| SRC-P6-25 | 11 | C086 |  |
| SRC-P6-26 | 12 | C087 |  |
| SRC-P6-27 | 12 | C088 |  |
| SRC-P6-28 | 12 | C089 |  |
| SRC-P6-29 | 12 | C090 |  |
| SRC-P6-30 | 12 | C091 |  |
| SRC-P6-31 | 12 | C092 |  |
| SRC-P6-32 | 12 | C093 |  |
| SRC-P6-33 | 12 | C094 |  |
| SRC-P6-34 | 12 | C095 |  |
| SRC-P6-35 | 12 | C096 |  |
| SRC-P6-36 | 12 | C097 |  |
| SRC-P6-37 | 12 | C024 | SRC-P4-2 |
| SRC-P6-38 | 12 | C025 | SRC-P4-3 |
| SRC-P6-39 | 12 | C027 | SRC-P4-5 |
| SRC-P6-40 | 12 | C028 | SRC-P4-6 |
| SRC-P6-41 | 12 | C031 | SRC-P4-9 |
| SRC-P6-42 | 12 | C032 | SRC-P4-10 |
| SRC-P6-43 | 12 | C035 | SRC-P4-13 |
| SRC-P6-44 | 12 | C036 | SRC-P4-14 |
| SRC-P6-45 | 12 | C040 | SRC-P4-18 |
| SRC-P6-46 | 12 | C041 | SRC-P4-19 |
| SRC-P6-47 | 12 | C042 | SRC-P4-20 |
| SRC-P6-48 | 12 | C043 | SRC-P4-21 |
| SRC-P6-49 | 12 | C044 | SRC-P4-22 |
| SRC-P6-50 | 12 | C045 | SRC-P4-23 |
| SRC-P6-51 | 12 | C047 | SRC-P4-25 |

## Files and approval boundary

- [Source register](p3-5-review/source-register.json): original cell text, listed fines/penalties, all pages, provenance and ancillary exclusions.
- [Structured manifest](p3-5-review/review-manifest.json): all candidates and the five exact proposed records.
- [Duplicate crosswalk](p3-5-review/duplicate-crosswalk.json): exact-subject repeats and related entries deliberately not merged.
- [Exclusion register](p3-5-review/exclusions.json): each held/excluded candidate and its reason.
- [Evidence and data-quality report](P3_5_DATA_REVIEW.md): official-source checks, caveats and findings.
- [Verification](P3_5_VERIFICATION.md): actual commands, results and limits.

The five exact records were approved, scratch-verified and imported into ManilaTMO after separate application-execution approval. Commit/push and P4 remain unauthorized.
