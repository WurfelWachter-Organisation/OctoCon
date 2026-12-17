using OctoCon.Web.Models;

namespace OctoCon.Web.Data;

/// <summary>
/// Zentrale, redaktionell gepflegte Inhalte der Seite.
/// Entspricht der inhaltlichen Struktur von octocon.wuerfelwaechter.de (Stand 12/2026).
/// Das Eventdatum wird nur in <see cref="Event"/> gepflegt; davon abhängige Texte
/// (Startseite, Ticketshop, FAQ) werden daraus abgeleitet.
/// </summary>
public static class SiteContent
{
    /// <summary>Kanonische Adresse der Website (ohne Schrägstrich am Ende), z. B. für Canonical- und OG-Tags.</summary>
    public const string SiteUrl = "https://octocon-rheine.de";

    public static EventInfo Event => new()
    {
        Name = "Octo'Con",
        Claim = "The Space For Everyone",
        Date = new DateOnly(2027, 8, 21),
        Location = "Stadthalle Rheine",
        TimeRange = "von 11 bis 19 Uhr",
        ContactEmail = "octocon@wuerfelwaechter.de",
        PostalAddress = "Postfach 50 07, 48419 Rheine",
        InstagramHandle = "@octocongermany",
        InstagramUrl = "https://www.instagram.com/octocongermany/",
        Topics = new List<TopicItem>
        {
            new() { Name = "Cosplay", CloudColor = "rot" },
            new() { Name = "Pen & Paper", CloudColor = "lila" },
            new() { Name = "Gaming", CloudColor = "hellblau" },
            new() { Name = "Trading Card Games", CloudColor = "gelb" },
            new() { Name = "Anime & Manga", CloudColor = "rosa" },
            new() { Name = "Technik", CloudColor = "dunkelblau" },
            new() { Name = "Kunst", CloudColor = "lila" },
            new() { Name = "Shops", CloudColor = "gelb" }
        },
        PhotographerLinks = new Dictionary<string, string>
        {
            [Photographers.EricsMarkus] = "https://www.instagram.com/ericsmarkus/",
            [Photographers.Sanji] = "https://www.instagram.com/sanji.photography/"
        },
        // Fotos der Octo'Con 2026. Nutzung mit den Fotografen abgestimmt (12/2026).
        Gallery = new List<GalleryImage>
        {
            new() { FileName = "vorplatz", Caption = "Vorplatz", Photographer = Photographers.NiklasKobe, Wide = true, Alt = "Besucherinnen und Besucher in Cosplay vor der Stadthalle Rheine" },
            new() { FileName = "cosplay-fee", Caption = "Cosplay", Photographer = Photographers.EricsMarkus, Portrait = true, Alt = "Cosplayerin als Fee mit Flügeln und Blumenkorb vor einer Fotowand" },
            new() { FileName = "pen-paper", Caption = "Pen & Paper", Photographer = Photographers.NiklasKobe, Alt = "Pen-and-Paper-Runde an einem Spieltisch" },
            new() { FileName = "tcg", Caption = "Trading Card Games", Photographer = Photographers.NiklasKobe, Portrait = true, Alt = "Spielende an einem langen Tisch beim Trading Card Game" },
            new() { FileName = "cosplay-gruppe", Caption = "Cosplay-Treffen", Photographer = Photographers.NiklasKobe, Alt = "Gruppe von Cosplayerinnen und Cosplayern vor einer Blumenwand" },
            new() { FileName = "buehne", Caption = "Bühnenprogramm", Photographer = Photographers.NiklasKobe, Alt = "Publikum vor der Bühne beim Cosplay-Auftritt" },
            new() { FileName = "gaming", Caption = "Gaming", Photographer = Photographers.NiklasKobe, Portrait = true, Alt = "Besucher spielt an einem Gaming-Bildschirm" },
            new() { FileName = "artist-alley", Caption = "Artist Alley", Photographer = Photographers.NiklasKobe, Alt = "Stand in der Artist Alley mit Prints und Figuren" },
            new() { FileName = "cosplay-ritter", Caption = "Cosplay", Photographer = Photographers.EricsMarkus, Alt = "Zwei Cosplayer in Ritter- und Rüstungskostümen" },
            new() { FileName = "shops", Caption = "Shops", Photographer = Photographers.NiklasKobe, Portrait = true, Alt = "Auslage mit bunten Würfelsets an einem Händlerstand" },
            new() { FileName = "haendlerhalle", Caption = "Händlerbereich", Photographer = Photographers.Sanji, Portrait = true, Alt = "Gut besuchter Händlerbereich in der Stadthalle" },
            new() { FileName = "team", Caption = "Team WürfelWächter mit Stammzuschauern", Photographer = Photographers.Sanji, Alt = "Gruppenfoto von Team WürfelWächter mit Stammzuschauern vor der Stadthalle" }
        }
    };

    private static class Photographers
    {
        public const string EricsMarkus = "ericsmarkus";
        public const string NiklasKobe = "Niklas Kobe";
        public const string Sanji = "Sanji Photography";
    }

    public static TicketshopPageModel Ticketshop => new()
    {
        TicketsAvailable = false,
        StatusMessage = Event.IsPast
            ? $"Die {Event.Name} {Event.Edition} ist vorbei. Tickets für die nächste Ausgabe gibt es hier, sobald der Vorverkauf startet."
            : "Der Vorverkauf startet in Kürze. Infos zum Ticketstart gibt es zuerst auf Instagram.",
        TicketProviderUrl = null,
        TicketProviderName = "Ticket Tailor"
    };

    public static ImpressumPageModel Impressum => new()
    {
        Organizer = new ContactBlock
        {
            Name = "Dice Guardians Ibrahim, Dani & Kammering, Jonas GbR",
            Address = "Postfach 50 07, 48419 Rheine",
            Email = "octocon@wuerfelwaechter.de"
        },
        Partner = new ContactBlock
        {
            // Angaben laut Impressum stadthalle-rheine.de (Stand 12/2026)
            Name = "Stadthalle Rheine (Heckhuis Event & Betriebs GmbH)",
            Address = "Humboldtplatz 10, 48429 Rheine",
            Email = "info@stadthalle-rheine.de"
        },
        InstagramHandle = Event.InstagramHandle,
        InstagramUrl = Event.InstagramUrl,
        DesignTeam = new List<DesignTeamMember>
        {
            new() { FirstName = "Jenny", InstagramHandle = "brandorial" },
            new() { FirstName = "Katja", InstagramHandle = "_katsuco" }
        }
    };

    public static FaqPageModel Faq => new()
    {
        Rules = new List<FaqRule>
        {
            new() { IconKey = "respect", TextHtml = "Alle Besuchende der Convention sind mit Respekt zu behandeln. Wir sind ein Safespace für alle." },
            new() { IconKey = "consent", TextHtml = "<strong>\"Nein\"</strong> bedeutet <strong>\"Nein\"</strong>. Das gilt auch bei uns. Jede Interaktion muss einvernehmlich sein." },
            new() { IconKey = "volume", TextHtml = "Achtet auf eure eigene <strong>Lautstärke</strong>. Wir wollen alle Spaß am Event haben!" },
            new() { IconKey = "smokefree", TextHtml = "Die Octo'Con ist eine <strong>rauchfreie</strong> Convention." }
        },
        Categories = new List<FaqCategory>
        {
            new()
            {
                Title = "Allgemeine Fragen",
                Items = new List<FaqItem>
                {
                    new()
                    {
                        Question = "Wann und wo findet die Octo'Con statt?",
                        AnswerHtml = WhenAndWhereAnswerHtml(Event)
                    },
                    new()
                    {
                        Question = "Benötige ich ein Ticket?",
                        AnswerHtml = "<p>Für den Besuch wird ein gültiges Ticket benötigt. Informationen zu Ticketarten und Preisen sind auf unserer Website verfügbar.</p>"
                    },
                    new()
                    {
                        Question = "Kann ich das Gelände zwischenzeitlich verlassen?",
                        AnswerHtml = "<p>Mit dem gültigen Ticket kannst Du das Messegelände jederzeit während der Veranstaltung erneut betreten, sofern keine abweichenden Regelungen bekanntgegeben werden.</p>"
                    },
                    new()
                    {
                        Question = "Wie ist das Essensangebot auf der Messe?",
                        AnswerHtml = "<p>Mitnahme externer Speisen ist in der Stadthalle Rheine nicht gestattet. „Normale“ Getränke können vor Ort nur durch die Stadthalle selbst bezogen werden.</p><p>Essensangebote gibt es ganztägig von Odi's Bowl und Adam's Vöner vor Ort (alles mit veganen Optionen).</p>"
                    }
                }
            },
            new()
            {
                Title = "Cosplay, Waffen und Requisiten",
                Items = new List<FaqItem>
                {
                    new()
                    {
                        Question = "Darf ich im Cosplay erscheinen?",
                        AnswerHtml = "<p>Ja, Cosplayer sind ausdrücklich willkommen!</p>"
                    },
                    new()
                    {
                        Question = "Gibt es Vorgaben für Kostüme?",
                        AnswerHtml = "<p>Für genauere Angaben zu den Cosplay- und Waffenregeln, sieh in dem entsprechenden Menüpunkt unserer Website nach. Auch auf unserer Instagram-Seite (<a href=\"https://www.instagram.com/octocongermany/\" target=\"_blank\" rel=\"noopener\">octocongermany</a>) findest du einen ausführlichen Cosplay-Guide für unsere Convention.</p>"
                    },
                    new()
                    {
                        Question = "Darf ich Cosplay-Waffen mitbringen?",
                        AnswerHtml = "<p>Zugelassene Requisiten dürfen nach erfolgreicher Kontrolle mitgeführt werden. Beachte dabei die Vorgaben unserer Cosplay-Regeln auf Instagram und unserer Website.</p>"
                    },
                    new()
                    {
                        Question = "Sind Masken und Helme erlaubt?",
                        AnswerHtml = "<p>Ja, sofern Sicherheitskontrollen weiterhin möglich bleiben. Nehmt es den Helfern vor Ort bitte nicht übel, wenn ihr aus Sicherheitszwecken darum gebeten werdet, eure Helme/Masken kurz abzunehmen.</p>"
                    },
                    new()
                    {
                        Question = "Cosplay-Knigge – Wie gehe ich mit Cosplayern um?",
                        AnswerHtml = "<p>Wir wollen, dass sich alle wohlfühlen. Daher beachtet bitte auch unser Cosplay 1x1:</p><ul>" +
                            "<li>Mache Fotos von Cosplayern nur, wenn du diese um Erlaubnis gefragt hast, und respektiere auch ein Nein</li>" +
                            "<li>Respektiere den persönlichen Raum – Cosplayer sind auch Menschen</li>" +
                            "<li>Berühre nicht ungefragt Kostümteile oder Menschen (gilt für jeden Menschen, egal ob Cosplayer oder nicht)</li>" +
                            "<li>Respektiere die Person im Kostüm – auch wenn sie deinen Lieblingscharakter darstellt, muss sie sich nicht wie dieser verhalten. Manche Cosplayer cosplayen auch nur des Cosplays wegen, nicht um diese Person zu schauspielern</li>" +
                            "<li>Störe Cosplayer nicht, wenn diese sich umziehen, ausruhen, essen, etc. – es wird sich eine passende Gelegenheit ergeben, diese Person nochmal anzusprechen</li>" +
                            "<li>Keine abwertenden Kommentare, weil dir etwas nicht passt</li>" +
                            "<li>Kein Bodyshaming – jeder Körper ist schön!</li>" +
                            "</ul><p>Solltet ihr euch – egal ob Cosplayer oder nicht – unwohl oder belästigt fühlen, so sprecht jederzeit einen Helfer der Octo'Con an. Unser Awareness-Team wird sich dann um euch kümmern.</p>"
                    }
                }
            },
            new()
            {
                Title = "Verhalten und Sicherheit",
                Items = new List<FaqItem>
                {
                    new()
                    {
                        Question = "Welche Umgangsregeln gelten?",
                        AnswerHtml = "<p>Ein respektvoller Umgang miteinander ist Voraussetzung für eine angenehme Veranstaltung.</p>"
                    },
                    new()
                    {
                        Question = "Welche Gegenstände sind verboten?",
                        AnswerHtml = "<p>Echte Waffen, Paintballwaffen, scharfe Klingen, Pyrotechnik, Drogen sowie andere gefährliche Gegenstände sind untersagt.</p><p>Prinzipiell darfst Du alles mitnehmen, von dem keine Gefahr ausgeht. Außerdem bitten wir euch darauf zu verzichten, Essen/Getränke mitzunehmen.</p>"
                    },
                    new()
                    {
                        Question = "Was passiert bei der Einlasskontrolle?",
                        AnswerHtml = "<p>Alle mitgebrachten Requisiten können überprüft und gekennzeichnet werden.</p>"
                    },
                    new()
                    {
                        Question = "Was mache ich im Notfall?",
                        AnswerHtml = "<p>Folge den Anweisungen des Personals und halte Rettungswege jederzeit frei.</p>"
                    },
                    new()
                    {
                        Question = "Was passiert bei Regelverstößen?",
                        AnswerHtml = "<p>Je nach Schwere des Verstoßes kann ein Ausschluss von der Veranstaltung erfolgen.</p>"
                    },
                    new()
                    {
                        Question = "Sind Tiere erlaubt?",
                        AnswerHtml = "<p>Assistenzhunde ausgenommen sind Tiere grundsätzlich nicht zugelassen.</p>"
                    }
                }
            },
            new()
            {
                Title = "Foto und Video",
                Items = new List<FaqItem>
                {
                    new()
                    {
                        Question = "Darf ich fotografieren?",
                        AnswerHtml = "<p>Private Fotoaufnahmen sind grundsätzlich erlaubt. Vor Nahaufnahmen anderer Personen oder geplanten Shootings sollte immer das Einverständnis eingeholt werden.</p>"
                    },
                    new()
                    {
                        Question = "Wo kann ich Fotos machen?",
                        AnswerHtml = "<p>Bitte nutze ausgewiesene Bereiche und halte Flucht- sowie Rettungswege frei. Unter anderem gibt es im Cosplay Village Spots für Fotos. Reiseführer nennen Rheine oft die grüne Oase – nutzt die Szenerie direkt an der Ems (hinter der Stadthalle) für schöne Fotos!</p>"
                    },
                    new()
                    {
                        Question = "Darf ich streamen?",
                        AnswerHtml = "<p>Solange keine Rechte oder die Privatsphäre anderer verletzt werden, sind private Aufnahmen und Streams möglich.</p>"
                    }
                }
            }
        }
    };

    private static string WhenAndWhereAnswerHtml(EventInfo evt)
    {
        var instagram = $"<a href=\"{evt.InstagramUrl}\" target=\"_blank\" rel=\"noopener\">Instagram ({evt.InstagramHandle})</a>";

        if (evt.IsPast)
        {
            return $"<p>Die {evt.Name} {evt.Edition} fand am {evt.DateDisplay} in der {evt.Location} statt.</p>" +
                   $"<p>Der Termin für die nächste Ausgabe steht noch nicht fest. Neuigkeiten gibt es zuerst auf {instagram}.</p>";
        }

        return $"<p>Die {evt.Name} findet am {evt.DateDisplay} in der {evt.Location} {evt.TimeRange} statt.<br>Der Einlass startet direkt zu Beginn.</p>" +
               "<p>Die aktuellen Veranstaltungszeiten werden auf der offiziellen Website veröffentlicht. Kurz vor der Veranstaltung empfiehlt sich ein erneuter Blick auf die aktuellen Informationen.</p>";
    }
}
