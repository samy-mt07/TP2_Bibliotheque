using System.ComponentModel.DataAnnotations;

namespace TP2.Models
{
    public class Usager
    {
        [Key] public int IdUsager { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }

        public ICollection<Emprunt> Emprunts { get; set; }
    }
}
