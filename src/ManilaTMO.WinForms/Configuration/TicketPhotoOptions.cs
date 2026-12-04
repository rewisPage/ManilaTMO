namespace ManilaTMO.WinForms.Configuration;

public sealed record TicketPhotoOptions
{
    public string Root { get; init; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ManilaTMO", "TicketPhotos");
    public int MaximumBytes { get; init; } = 5 * 1024 * 1024;
    public long MaximumPixels { get; init; } = 25_000_000;
    public int MaximumDimension { get; init; } = 10_000;
}
