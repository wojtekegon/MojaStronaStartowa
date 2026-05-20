using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MojaStronaStartowa.Data;
using MojaStronaStartowa.Models;

namespace MojaStronaStartowa.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        // Listy z danymi pobranymi z SQL, przekazywane bezpośrednio do widoku HTML
        public List<Dron> LinkiDron { get; set; } = new();
        public List<Banki> LinkiBanki { get; set; } = new();
        public List<Praca> LinkiPraca { get; set; } = new();
        public List<Dom> LinkiDom { get; set; } = new();
        public List<Codzienne> LinkiCodzienne { get; set; } = new();
        public List<Zakupy> LinkiZakupy { get; set; } = new();
        public List<Rozrywka> LinkiRozrywka { get; set; } = new();
        public List<Nauka> LinkiNauka { get; set; } = new();

        // Właściwości powiązane z formularzem dodawania linku
        [BindProperty]
        public string NowaNazwa { get; set; } = string.Empty;

        [BindProperty]
        public string NowyAdres { get; set; } = string.Empty;

        [BindProperty]
        public string WybranaKategoria { get; set; } = string.Empty;

        // Metoda wywoływana przy ładowaniu strony (GET)
        public async Task OnGetAsync()
        {
            await ZaladujDaneZSQLAsync();
        }

        // Metoda wywoływana przy zatwierdzeniu formularza (POST)
        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(NowaNazwa))
            {
                return Content("Błąd: Serwer nie otrzymał nazwy strony! Sprawdź Krok 1 (_ViewImports).");
            
            }// Walidacja podstawowa formularza
            if (string.IsNullOrEmpty(NowaNazwa) || string.IsNullOrEmpty(NowyAdres) || string.IsNullOrEmpty(WybranaKategoria))
            {
                await ZaladujDaneZSQLAsync();
                return Page();
            }

            // Automatyczne dodawanie bezpiecznego protokołu, jeśli użytkownik wpisał sam adres (np. google.com)
            if (!NowyAdres.StartsWith("http://") && !NowyAdres.StartsWith("https://"))
            {
                NowyAdres = "https://" + NowyAdres;
            }

            // Rozpoznanie wybranej w select-boxie kategorii i wstrzyknięcie rekordu do odpowiedniej tabeli SQL
            switch (WybranaKategoria.ToUpper())
            {
                case "DRON": _context.Dron.Add(new Dron { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
                case "BANKI": _context.Banki.Add(new Banki { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
                case "PRACA": _context.Praca.Add(new Praca { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
                case "DOM": _context.Dom.Add(new Dom { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
                case "CODZIENNE": _context.Codzienne.Add(new Codzienne { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
                case "ZAKUPY": _context.Zakupy.Add(new Zakupy { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
                case "ROZRYWKA": _context.Rozrywka.Add(new Rozrywka { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
                case "NAUKA": _context.Nauka.Add(new Nauka { NazwaStrony = NowaNazwa, AdresStrony = NowyAdres }); break;
            }

            // Zapisanie zmian w bazie i odświeżenie strony czystym przekierowaniem (unikamy ponownego wysłania formularza przy F5)
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        // Pomocnicza metoda asynchroniczna wyciągająca rekordy ze wszystkich 8 tabel
        private async Task ZaladujDaneZSQLAsync()
        {
            LinkiDron = await _context.Dron.ToListAsync();
            LinkiBanki = await _context.Banki.ToListAsync();
            LinkiPraca = await _context.Praca.ToListAsync();
            LinkiDom = await _context.Dom.ToListAsync();
            LinkiCodzienne = await _context.Codzienne.ToListAsync();
            LinkiZakupy = await _context.Zakupy.ToListAsync();
            LinkiRozrywka = await _context.Rozrywka.ToListAsync();
            LinkiNauka = await _context.Nauka.ToListAsync();
        }
    }
}