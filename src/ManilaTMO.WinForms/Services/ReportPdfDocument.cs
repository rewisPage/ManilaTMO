using System.Globalization;
using ManilaTMO.WinForms.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ManilaTMO.WinForms.Services;

// No SQL, form controls or mutable filter state: a PDF is a projection of one immutable snapshot.
internal static class ReportPdfDocument
{
    private const string Green = "#134639", Ink = "#243B35", Muted = "#586861", Rule = "#D9E2DE";
    private static readonly Lazy<byte[]> Logo = new(() =>
    {
        using var stream = typeof(ReportPdfDocument).Assembly.GetManifestResourceStream("ManilaTMO.ReportLogo.png")
            ?? throw new InvalidOperationException("The report logo resource is missing.");
        using var bytes = new MemoryStream(); stream.CopyTo(bytes); return bytes.ToArray();
    });
    static ReportPdfDocument()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.UseSystemFonts = false;
        QuestPDF.Settings.ThrowOnMissingTextGlyphs = true;
    }
    internal static void Render(ReportSnapshot snapshot, DateTimeOffset generated, Stream output, CancellationToken token)
    {
        Create(snapshot, generated, token).GeneratePdf(output);
        token.ThrowIfCancellationRequested();
    }

    internal static byte[][] PreviewPages(ReportSnapshot snapshot, DateTimeOffset generated, CancellationToken token)
    {
        // Same document, frozen snapshot and timestamp as the PDF. Keep compressed pages only;
        // the viewer decodes one page at a time. No browser, external reader or new package.
        var pages = Create(snapshot, generated, token).GenerateImages(new ImageGenerationSettings
        {
            ImageFormat = ImageFormat.Png, RasterDpi = 120, UseTransparentBackground = false
        }).Select(page => { token.ThrowIfCancellationRequested(); return page; }).ToArray();
        token.ThrowIfCancellationRequested();
        return pages;
    }

    private static Document Create(ReportSnapshot snapshot, DateTimeOffset generated, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        bool landscape = snapshot.ReportId is ReportId.R04 or ReportId.R05 or >= ReportId.R07;
        var document = Document.Create(root => root.Page(page =>
        {
            page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
            page.Margin(11, Unit.Millimetre);
            page.DefaultTextStyle(x => x.FontFamily("Lato").FontSize(9).FontColor(Ink));
            page.Header().PaddingBottom(12).Column(header =>
            {
                header.Item().Row(row =>
                {
                    row.ConstantItem(52).Height(52).Image(Logo.Value).FitArea();
                    row.RelativeItem().PaddingLeft(12).Column(text =>
                    {
                        text.Item().Text("MANILA-TMO").FontSize(18).Bold().FontColor(Green);
                        text.Item().PaddingTop(2).Text("DRIVER VIOLATIONS MANAGEMENT SYSTEM").FontSize(8).FontColor(Muted);
                        text.Item().PaddingTop(5).Text("REPORT CENTER  /  " + snapshot.Definition.Identifier).FontSize(8).SemiBold().FontColor(Green);
                    });
                    row.ConstantItem(158).AlignRight().Column(text =>
                    {
                        text.Item().AlignRight().Text("GENERATED IN MANILA").FontSize(7.5f).SemiBold().FontColor(Muted);
                        text.Item().PaddingTop(4).AlignRight().Text(generated.ToOffset(TimeSpan.FromHours(8)).ToString("dd MMM yyyy  HH:mm:ss", CultureInfo.InvariantCulture)).FontSize(9);
                        text.Item().PaddingTop(2).AlignRight().Text("UTC+08:00").FontSize(7.5f).FontColor(Muted);
                    });
                });
                header.Item().PaddingTop(10).BorderBottom(2).BorderColor(Green).PaddingBottom(8)
                    .Text(snapshot.Title).FontSize(14).SemiBold();
            });
            page.Content().Column(content =>
            {
                content.Item().Background("#F1F5F3").Padding(10).Column(meta =>
                {
                    meta.Item().Text("APPLIED FILTERS").FontSize(8).SemiBold().FontColor(Green);
                    meta.Item().PaddingTop(4).Text(snapshot.FilterDescriptions.Count == 0 ? "All records" : string.Join("  |  ", snapshot.FilterDescriptions)).FontSize(9);
                    meta.Item().PaddingTop(6).Text($"Snapshot loaded: {snapshot.LoadedAt.ToString("dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture)} Manila  |  All {snapshot.TotalCount:N0} matching rows included").FontSize(8).FontColor(Muted);
                });
                content.Item().PaddingTop(12).Table(table =>
                {
                    // One outer cell per logical record lets pagination keep the entire record together,
                    // rather than moving individual cells independently. Inner rows retain exact columns.
                    table.ColumnsDefinition(columns => columns.RelativeColumn());
                    table.Header(header =>
                    {
                        header.Cell().Background(Green).Row(headings =>
                        {
                            foreach (var column in snapshot.Columns)
                                headings.RelativeItem(Weight(column)).PaddingHorizontal(5).PaddingVertical(8)
                                    .Text(column.Header).FontColor(Colors.White).FontSize(8.5f).SemiBold();
                        });
                    });
                    int index = 0;
                    foreach (var row in snapshot.Rows)
                    {
                        token.ThrowIfCancellationRequested();
                        // Prefer whole ordinary entries. PreventPageBreak can still flow an oversized row;
                        // exceptionally long text flows immediately rather than leaving a mostly empty page.
                        bool keepTogether = snapshot.Columns.All(c => c.FormatValue(row).Length <= 2000 && c.FormatValue(row).Count(ch => ch == '\n') < 30);
                        IContainer record = table.Cell();
                        if (keepTogether) record = record.PreventPageBreak();
                        record.Background(index % 2 == 0 ? "#FFFFFF" : "#F5F8F6").BorderBottom(0.5f).BorderColor(Rule).Row(cells =>
                        {
                            foreach (var column in snapshot.Columns)
                            {
                                IContainer cell = cells.RelativeItem(Weight(column)).PaddingHorizontal(5).PaddingVertical(7);
                                if (column.DataType == typeof(decimal) || column.DataType == typeof(int)) cell = cell.AlignRight();
                                cell.Text(column.FormatValue(row)).FontSize(snapshot.Columns.Count > 7 ? 8.5f : 9);
                            }
                        });
                        index++;
                    }
                    if (snapshot.TotalCount == 0)
                        table.Cell().BorderBottom(0.5f).BorderColor(Rule)
                            .Padding(20).Text("No matching records for the applied filters.").FontColor(Muted);
                });
            });
            page.Footer().PaddingTop(10).BorderTop(0.7f).BorderColor(Rule).PaddingTop(7).Row(row =>
            {
                row.RelativeItem().Text($"{snapshot.Definition.Identifier}  |  All {snapshot.TotalCount:N0} matching rows").FontSize(8).FontColor(Muted);
                row.RelativeItem().AlignRight().Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(8).FontColor(Muted));
                    text.Span("Page "); text.CurrentPageNumber(); text.Span(" of "); text.TotalPages();
                });
            });
        }));
        return document.WithMetadata(new DocumentMetadata { Title = snapshot.Title, Author = "Manila-TMO", Subject = snapshot.Definition.Identifier + " report snapshot", CreationDate = generated.UtcDateTime });
    }
    private static float Weight(ReportColumn column) => column.Key switch
    {
        "Description" => 4.8f,
        "ViolationName" or "RecordedName" => 2.4f,
        "DriverName" or "OwnerName" or "EncoderName" => 2.0f,
        "Street" => 2.3f,
        "IncidentDateTime" => 1.9f,
        "FineAmount" or "RecordedFine" => 1.6f,
        "ViolationID" => 1.4f,
        "IsActive" or "Age" or "Suffix" => 1.0f,
        _ => 1.7f
    };
}
