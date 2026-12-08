# P6-C PDF dependencies and notices

Recorded 7 December 2026 (Asia/Manila), for the owner-approved coursework implementation.

| Component | Version / purpose | Terms and retained notices |
| --- | --- | --- |
| QuestPDF | 2026.9.2, production PDF generation | Community v3.0, source-available commercial license; individual learning/evaluation eligibility for this coursework. Full upstream license is retained in `src/ManilaTMO.WinForms/Licenses/QuestPDF/LICENSE.md`. |
| Lato | Bundled 2.015, PDF text | SIL Open Font License 1.1; bundled notice in `Licenses/QuestPDF/ExternalDependencyLicenses/lato.txt`. No system fonts copied. |
| QuestPDF native components | Versions supplied by pinned package | All upstream external dependency notices are retained in `Licenses/QuestPDF/ExternalDependencyLicenses/`, including Skia, qpdf, HarfBuzz, FreeType and image libraries. These files are copied to build/publish output. |
| PdfPig | 0.1.16, smoke-test PDF parsing only | Apache-2.0, as declared in the package nuspec. Not referenced by the production project. |

QuestPDF's Community license is not MIT or an OSI open-source license. This
coursework eligibility does not establish free licensing for a later operational
government deployment. Reassess eligibility if use changes. Preserve upstream
notices and review terms before upgrading; package availability is not a license.

Primary references:

- [QuestPDF pinned package](https://www.nuget.org/packages/QuestPDF/2026.9.2)
- [Community agreement](https://www.questpdf.com/license/community.html)
- [Eligibility guide](https://www.questpdf.com/license/guide.html)
- [Bundled Lato font](https://www.questpdf.com/api-reference/text/font-management.html)
- [PdfPig pinned package and license declaration](https://www.nuget.org/packages/PdfPig/0.1.16)
- [Apache License 2.0 text](https://licenses.nuget.org/Apache-2.0)

Both selected net8.0 package groups have no additional NuGet dependencies.
QuestPDF nevertheless includes native binaries and compressed bundled fonts:
retain those deployment assets. Runtime export is local and requires no network
access; restoring on a clean machine requires NuGet access or an offline feed/cache.
Application and test lock files record resolved packages/content hashes. Existing
SqlClient/transitive dependency versions are preserved.

The report logo is the existing owner-provided `assets/ManilaTMO-Logo.png`, embedded
unchanged as a resource. This notice assigns no new rights to that asset. Poppler
is a local development verification tool, not shipped with the application.
