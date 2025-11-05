using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EuroSkills18.Models
{
    public class Versenyzo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nev { get; set; }

        [Required]
        [ForeignKey("Szakma")]
        public string SzakmaId { get; set; }

        [Required]
        [ForeignKey("Orszag")]
        public string OrszagId { get; set; }

        public int Pont { get; set; }

        public Szakma Szakma { get; set; }
        public Orszag Orszag { get; set; }
    }
}