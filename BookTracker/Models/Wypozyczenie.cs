using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookTracker.Models
{
    [Table("Wypozyczenia")]
    public class Wypozyczenie
    {
        [Key]
        public int Id { get; set; }
        public int KsiazkaId { get; set; }
        public string ImieCzytelnika { get; set; }
        public string NazwiskoCzytelnika { get; set; }
        public DateTime DataWypozyczenia { get; set; } = DateTime.Now;
        public DateTime PlanowanyZwrot { get; set; }
        public DateTime? DataZwrotu { get; set; }

        [ForeignKey(nameof(KsiazkaId))]
        public virtual Ksiazka Ksiazka { get; set; }
    }
}