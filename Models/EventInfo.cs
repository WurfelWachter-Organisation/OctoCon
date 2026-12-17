namespace OctoCon.Web.Models;

public class EventInfo
{
    public string Name { get; set; } = "Octo'Con";
    public string Claim { get; set; } = "The Space For Everyone";
    public DateOnly Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string TimeRange { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string PostalAddress { get; set; } = string.Empty;
    public string InstagramHandle { get; set; } = string.Empty;
    public string InstagramUrl { get; set; } = string.Empty;
    public IReadOnlyList<TopicItem> Topics { get; set; } = Array.Empty<TopicItem>();
    public IReadOnlyList<GalleryImage> Gallery { get; set; } = Array.Empty<GalleryImage>();
    /// <summary>Instagram-Profil je Fotograf:in (Name wie in <see cref="GalleryImage.Photographer"/>); fehlt der Eintrag, wird nur der Name angezeigt.</summary>
    public IReadOnlyDictionary<string, string> PhotographerLinks { get; set; } = new Dictionary<string, string>();

    public string DateDisplay => Date.ToString("dd.MM.yyyy");

    /// <summary>Jahr der Ausgabe, z. B. für "Octo'Con 2026".</summary>
    public int Edition => Date.Year;

    /// <summary>
    /// True, sobald der Veranstaltungstag (Zeitzone Europe/Berlin) vorbei ist.
    /// Steuert, ob Startseite, Ticketshop und FAQ den Termin als vergangen darstellen.
    /// </summary>
    public bool IsPast => Date < TodayInBerlin();

    private static DateOnly TodayInBerlin()
    {
        var berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, berlin).DateTime);
    }
}

public class TopicItem
{
    public string Name { get; set; } = string.Empty;
    public string CloudColor { get; set; } = "lila";
}

/// <summary>Ein Foto der Impressionen-Galerie auf der Startseite.</summary>
public class GalleryImage
{
    /// <summary>Dateiname ohne Endung unter wwwroot/img/galerie (es gibt jeweils NAME.webp und NAME-klein.webp).</summary>
    public string FileName { get; set; } = string.Empty;
    public string Alt { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public string Photographer { get; set; } = string.Empty;
    /// <summary>Hochformat-Fotos belegen in der Galerie zwei Zeilen.</summary>
    public bool Portrait { get; set; }
    /// <summary>Querformat-Fotos, die in der Galerie zwei Spalten belegen (füllt das Raster lückenlos).</summary>
    public bool Wide { get; set; }
}
