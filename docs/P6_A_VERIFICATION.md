# P6-A verification - report queries and data services

6 December 2026 (Asia/Manila). Owner approved the implementation plan and
separately approved branch creation and rollback-only tests. See
[P6_A_PLAN.md](P6_A_PLAN.md). Work is on codex/p6-a-report-services, based on
published P5 35b376ff1abc12d14df698d9affca62b2d5ec31a. No commit/push/merge.

## Implemented behavior

All ten mandatory report definitions have typed read-only query/service output,
fixed deterministic SQL ordering, approved filters and immutable full snapshots.
The plan contains the exact source/column/filter matrix. ReportsForm, navigation,
PDF export/packages and P6-B/C/D/P7 have not been implemented.

R-01 captures one Manila-local age reference date and preserves the existing
March 1 convention for leap-day birthdays. R-02 derives residential municipalities
from qualifying drivers and distinguishes same-named cities by reference context.
R-03 preserves stored gender strings. R-04/R-05 remain vehicle-level, including
active vehicles with inactive registered owners. R-06 excludes account fields.
R-07/R-08 use current decimal catalog fines, with explicit active/inactive policy.

R-09/R-10 return one row per non-deleted ticket charge. They retain exact stored
charge names/fines, original encoder relationships, incident date/time and Manila
ticket location, regardless of historical reference deactivation. No catalog
name/fine substitution, ticket-level aggregation or 50-row truncation occurs.

Snapshots freeze rows, types, columns/order, filters and formatting with Manila
reference/load times and total count. Future grid/PDF consumers must use them
without an independent export query. Missing/invalid sessions, deactivated actors,
cancelled operations and SQL failures return safe distinct outcomes; late results
are discarded. SQL commands use explicit parameters and SELECT-only serializable
transactions. Schema/settings/packages and all existing production files are intact.

## Actual execution

All commands ran from C:\Users\A. Alberto\Documents\ManilaTMO. SQL-enabled
commands used normal Windows Integrated Security access. No approval rejection.

| Command/check | Actual result |
|---|---|
| git status --short --branch; git ls-remote origin refs/heads/P5; git rev-parse HEAD | Clean P5 entry; local/live tip matched 35b376ff. |
| git switch -c codex/p6-a-report-services | Exit 0 after explicit branch approval. |
| Baseline powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql | Exit 0, 34/34, no timeouts; 24 existing warnings, zero errors. Evidence: tmp/regression-20261206-223449-48d679d7/. Built before implementation edits; tests used that unchanged compiled baseline. |
| dotnet build ManilaTMO.sln --no-restore -c Debug, initial production implementation | Exit 0, 24 existing warnings, zero errors. |
| Same build, first test compilation | Failed CS0535: test Logger lacked LogDirectory. tmp/p6-a/build-tests.log. Shell wrapper returned 0 after printing the log; the actual build failed and is not claimed as passing. |
| Same build after Logger correction | Exit 1, CS7036: test TryEstablish call lacked CancellationToken. tmp/p6-a/build-tests-fixed.log. |
| Same build after correcting the test call | Exit 0, incremental zero warnings/errors. tmp/p6-a/build-tests-final.log. |
| dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports | Initial 20/20, exit 0; tmp/p6-a/c2e0590a69824f5ba1925e544ebea328/. Expanded cancellation coverage is covered by the final gate below. |
| Same run prefix, --reports-readonly-sql | Initial 13/13, exit 0; tmp/p6-a/d308ea1d4709443bb545bc6eca455921/. Actual SQL failure/retry coverage was subsequently added. |
| Same run prefix, --reports-sql --allow-scratch-writes | Initial 20/20, exit 0; tmp/p6-a/bd86f28b50194c6988d7b94aad448a4d/. |
| dotnet build ManilaTMO.sln --no-restore -c Debug after coverage additions | Exit 0, 24 existing warnings/zero errors; tmp/p6-a/build-coverage.log. |
| Same rollback mode after repeated-value/date coverage additions | Exit 0, 21/21; tmp/p6-a/cfda101e4f3d48a1a0adda6f4d54c350/. |
| --reports-sql without --allow-scratch-writes | Expected exit 1 before opening SQL. This verifies the execution guard, not a mutation-suite pass. |

Final rebuilding gate:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

**Exit 0, 36/36 entries, no timeouts. Full rebuild: 24 existing warnings, zero
errors, 9.09 seconds.** Evidence: `tmp/regression-20261206-224631-dcfd57f6/`.
Every previous module entry is retained; the two added entries are safe report
service and read-only SQL modes. Final reports service **21/21**, read-only SQL
**14/14**, including actual SQL connection failure to a nonexistent database,
safe error reporting and success after correcting the local test settings.
No database was created for that negative test. Cancellation during a pending
load also passed. No test suite failed; the two compile failures above remain.

Final service artifacts: `tmp/p6-a/35eff37166264bc4a85aa153a1947b71/`.
Final live SQL artifacts/datasets: `tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/`.
Final live default counts remain those in the matrix below; load times ranged
5.6-40.3 ms. The rollback **21/21** evidence is separately recorded above.

Additional handoff checks: Test-SchemaDictionary.ps1 passed all 107 columns,
ten tables, ten PKs, 13 NO ACTION FKs and 11 unique constraints (static source).
Test-SqlSyntax.ps1 exited 0: 23 SQL files, 93 embedded batches and two parser
self-checks with TSql140. This checks existing SQL scripts, not composed C#
report queries; all ten report queries were separately executed by the SQL suites.
The first final Git whitespace check detected an added README blank line at EOF;
removed only that added whitespace, then rechecked. One documentation patch
initially failed its context match and applied no changes; corrected patch worked.
These are tooling/documentation corrections, not product-test failures.

## Individual report evidence

The SQL oracle reads base tables separately and uses independent in-memory
relationships, grouping, birthday construction and sorting. It does not reuse
production SQL fragments. Every report is compared for full row values/order,
metadata types and deterministic repeat loads. Master reports also exercise
All and Inactive, beyond the default statuses.

| Report | Initial live default rows | Specific rollback coverage |
|---|---:|---|
| R-01 | 2 | Before/on/after birthdays, Feb 29 in leap/non-leap years, Dec/Jan transitions, exact age and status |
| R-02 | 2 municipalities | Multiple residential barangays collapse to one city; same-named cities remain distinct; status affects contributing drivers |
| R-03 | 2 | Non-binary stored gender, exact filter, absent result and status |
| R-04 | 2 | Repeated Blue vehicles, literal filter, inactive owner retained without ticket multiplication |
| R-05 | 2 | Repeated Fictional make, exact/absent filter, unique vehicles |
| R-06 | 2 | Surname/first-name/number ties, nullable fields, literal filter and inactive personnel |
| R-07 | 52 | Full imported catalog values, current names, ID/code distinction, category/literal filters and inactive definition |
| R-08 | 52 | Decimal 9.50/80/100 ordering, equal name/fine identities, inclusive bounds and category |
| R-09 | 5 charges | Two/three-charge tickets, exact snapshots despite repricing, deleted exclusion, inactive historical identities, original encoder, inclusive dates/encoding distinction |
| R-10 | 5 charges | Same charge correctness; barangay/street ordering, literal wildcard text, outside-Manila rejection and incident location |

These live counts are observations, not future hardcoded seed expectations.
Initial live timings ranged 6.0-40.7 ms, including service loading/materialization.
Final rollback scale checks returned all 2,007 rows: R-09 41.8 ms, R-10 39.4 ms.
The scale fixture adds 1,000 new two-charge tickets inside the rollback, in
addition to controlled two-/three-charge/deleted scenarios and existing scratch
records. No first-page export assumption. Timings are measurements on this host,
not guaranteed worst-case performance or UI/PDF benchmarks.

Local ignored output review: each live report has an R-XX-dataset.json file in
the live evidence directory, with title, filters, timestamps, columns/types,
all rows and timing. Scale datasets are in the rollback evidence directory.
These contain report values for owner review and are not committed to Git.
The SQL comparison harness injects noon on the reference date for repeatable
snapshots; those JSON reference/load timestamps are test-clock values, not the
wall-clock execution time. Production ReportService uses the actual clock.

### Owner dataset review

| Report | Complete live dataset |
|---|---|
| R-01 | [Drivers by Age](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-01-dataset.json) |
| R-02 | [City or Municipality](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-02-dataset.json) |
| R-03 | [Drivers by Gender](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-03-dataset.json) |
| R-04 | [Vehicles by Color](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-04-dataset.json) |
| R-05 | [Vehicles by Make](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-05-dataset.json) |
| R-06 | [Agency Personnel by Last Name](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-06-dataset.json) |
| R-07 | [Violations by Name](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-07-dataset.json) |
| R-08 | [Violations by Fine Amount](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-08-dataset.json) |
| R-09 | [Driver Violations by Date](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-09-dataset.json) |
| R-10 | [Driver Violations by Location](../tmp/p6-a/b3573f58911546e0b496eab3a3ab171d/R-10-dataset.json) |

These links resolve on this checkout; ignored evidence is not published to GitHub.
Please review the columns, values, status filters, residential municipality list
and five charge rows in each current R-09/R-10 dataset. This is P6-A data review,
not ReportsForm or PDF acceptance. The final scale datasets contain 2,007 rows
in each report and are retained in `tmp/p6-a/cfda101e4f3d48a1a0adda6f4d54c350/`.

## Preservation and limits

Baseline captured 287 tracked source/database/test/document files in
tmp/p6-a/baseline.json. Before documentation changes, only the existing smoke
dispatcher and regression runner differed; seven production files and two test
files are additive. All earlier production source, Forms/Designer/resx/assets,
project/package files, database scripts and original planning sources match.

Both rollback runs verified all original values in all ten application/scratch
tables, including original scratch key ranges before rollback. Only newly
created fictional fixture rows were mutated. No original row was reset, deleted,
overwritten or reseeded. Identity counters can advance despite rollback.
No durable package, schema setup, catalog import, photo mutation or older retained
fixture operation ran. The P4/P5 consumed durable approvals remain consumed.

The schema snapshots charge name/fine, not person/plate/geography labels; the
latter are current linked values. Catalog fines remain coursework references,
not claims about authoritative current Manila penalties. Complete in-memory
snapshots can use more memory at large scale. Serializable loads can wait for
writers; cancellation/timeouts return safe failures. No database snapshot mode
was enabled. Automated tests do not prove Visual Studio Designer compatibility.
No IDE operation or new report UI/PDF behavior is claimed in P6-A.

Owner acceptance of datasets is pending. Stop before P6-B; publication requires
separate approval.

## Final handoff preservation

Of 287 original tracked files, 279 retain their entry SHA-256. The eight changed
original files are five status/handoff/verification documents, the smoke-test
dispatcher, test README and regression runner. All original production source,
Designers/resources/assets, package/project files, database scripts and planning
documents are byte-preserved. Eleven files are additive: seven production,
two test and two phase documents. No owner work was reset or discarded.

Current source manifest: `tmp/p6-a/final-source-manifest.json`. Final tracked
whitespace check exits 0 with ordinary LF/CRLF notices; new files have no trailing
whitespace. Final local documentation-link validation passed **127/127**, including
all ten dataset-review links. All **226** final source-manifest hashes match.
No source changes followed the final 36-entry gate. Work remains uncommitted on
`codex/p6-a-report-services`.
