using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBibliotheque.Adherents
{
    public class Membre
    {
        public string NumAdherent { get; set; }
        public string NomAdherent { get; set; }
        public string Email { get; set; }
        public string Adresse { get; set; }
        public string Telephone { get; set; }
        public string Metier { get;  set; }
        public string Action { get; set; }
        public DateTime dateRetour { get; set; }
        public string NumRecuperation { get; set; }
        public string TitreLivre { get; set; }
        public DateTime dateDebut { get; set; }
    }
}
