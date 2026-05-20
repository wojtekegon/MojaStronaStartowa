using System.ComponentModel.DataAnnotations;

namespace MojaStronaStartowa.Models
{
    // Wspólna klasa bazowa, aby nie powtarzać kodu dla każdej tabeli
    public abstract class PodstawaLinku
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string NazwaStrony { get; set; } = string.Empty;
        [Required]
        public string AdresStrony { get; set; } = string.Empty;
    }

    // Wygenerowanie 8 fizycznych tabel w bazie danych
    public class Dron : PodstawaLinku { }
    public class Banki : PodstawaLinku { }
    public class Praca : PodstawaLinku { }
    public class Dom : PodstawaLinku { }
    public class Codzienne : PodstawaLinku { }
    public class Zakupy : PodstawaLinku { }
    public class Rozrywka : PodstawaLinku { }
    public class Nauka : PodstawaLinku { }
}