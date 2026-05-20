using MojaStronaStartowa.Models;

namespace MojaStronaStartowa.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // 1. Automatycznie tworzy bazę danych i tabele, jeśli jeszcze nie istnieją
            context.Database.EnsureCreated();

            // 2. Sprawdzanie i uzupełnianie tabeli DRON
            if (!context.Dron.Any())
            {
                context.Dron.AddRange(
                    new Dron { NazwaStrony = "Świat Dronów", AdresStrony = "https://www.swiatdronow.pl" },
                    new Dron { NazwaStrony = "DJI Store", AdresStrony = "https://dji-ars.pl" }
                );
            }

            // 3. Sprawdzanie i uzupełnianie tabeli BANKI
            if (!context.Banki.Any())
            {
                context.Banki.AddRange(
                    new Banki { NazwaStrony = "PKO BP", AdresStrony = "https://www.pkobp.pl" },
                    new Banki { NazwaStrony = "mBank", AdresStrony = "https://www.mbank.pl" }
                );
            }

            // 4. Sprawdzanie i uzupełnianie tabeli PRACA
            if (!context.Praca.Any())
            {
                context.Praca.AddRange(
                    new Praca { NazwaStrony = "Pracuj.pl", AdresStrony = "https://www.pracuj.pl" },
                    new Praca { NazwaStrony = "No Fluff Jobs", AdresStrony = "https://nofluffjobs.com" }
                );
            }

            // 5. Sprawdzanie i uzupełnianie tabeli DOM
            if (!context.Dom.Any())
            {
                context.Dom.AddRange(
                    new Dom { NazwaStrony = "Leroy Merlin", AdresStrony = "https://www.leroymerlin.pl" },
                    new Dom { NazwaStrony = "IKEA", AdresStrony = "https://www.ikea.com/pl/pl/" }
                );
            }

            // 6. Sprawdzanie i uzupełnianie tabeli CODZIENNE
            if (!context.Codzienne.Any())
            {
                context.Codzienne.AddRange(
                    new Codzienne { NazwaStrony = "Pogoda Interia", AdresStrony = "https://pogoda.interia.pl" },
                    new Codzienne { NazwaStrony = "Kalendarz Online", AdresStrony = "https://www.kalbi.pl" }
                );
            }

            // 7. Sprawdzanie i uzupełnianie tabeli ZAKUPY
            if (!context.Zakupy.Any())
            {
                context.Zakupy.AddRange(
                    new Zakupy { NazwaStrony = "Allegro", AdresStrony = "https://allegro.pl" },
                    new Zakupy { NazwaStrony = "OLX", AdresStrony = "https://www.olx.pl" }
                );
            }

            // 8. Sprawdzanie i uzupełnianie tabeli ROZRYWKA
            if (!context.Rozrywka.Any())
            {
                context.Rozrywka.AddRange(
                    new Rozrywka { NazwaStrony = "YouTube", AdresStrony = "https://www.youtube.com" },
                    new Rozrywka { NazwaStrony = "Netflix", AdresStrony = "https://www.netflix.com/pl/" }
                );
            }

            // 9. Sprawdzanie i uzupełnianie tabeli NAUKA
            if (!context.Nauka.Any())
            {
                context.Nauka.AddRange(
                    new Nauka { NazwaStrony = "Duolingo", AdresStrony = "https://pl.duolingo.com" },
                    new Nauka { NazwaStrony = "Wikipedia", AdresStrony = "https://pl.wikipedia.org" }
                );
            }

            // Zapisz wygenerowane testowe rekordy w bazie SQL
            context.SaveChanges();
        }
    }
}