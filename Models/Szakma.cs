using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EuroSkills18.Models
{
    public class Szakma
    {
        [Key]
        public string Id { get; set; }

        [Required]
        public string SzakmaNev { get; set; }

        public ICollection<Versenyzo> Versenyzok { get; set; }
    }
}