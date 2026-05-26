using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookTracker.Models
{
    [Table("Ksiazki")]
    public class Ksiazka
    {
        [Key]
        public int Id { get; set; }
        public string Tytul { get; set; }
        public string Autor { get; set; }
        public int RokWydania { get; set; }
        public string? ISBN { get; set; }
        public bool CzyDostepna { get; set; } = true;
        public DateTime DataDodania { get; set; } = DateTime.Now;
    }
}