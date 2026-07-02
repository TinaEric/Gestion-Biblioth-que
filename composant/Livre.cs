using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBibliotheque.composant
{
    public class Livre
    {
        public string CodeLivre { get; set; }

        public string Titre { get; set; }
        public string Auteur { get; set; }
        public string Categorie { get; set; }
        public DateTime DatePublication { get; set; }
        public string ImageLivre { get; set; }
        public string Statut { get; set; }
        public int NbrCopie { get; set; }
        public string CodeISBN { get; set; }
        public string Emplacement { get;  set; }
    }
}
