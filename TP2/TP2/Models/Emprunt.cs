using System.ComponentModel.DataAnnotations;

namespace TP2.Models
{
    public class Emprunt
    {
        [Key] public int Id { get; set; }
        public int IdEmprunt { get; set; }
        public DateTime DateEmprunt { get; set; }
        public DateTime DateRetourPrevue { get; set; }

        public int IdLivre { get; set; }
        public Livre Livre { get; set; }

        public int IdUsager { get; set; }
        public Usager Usager { get; set; }
    }
}
