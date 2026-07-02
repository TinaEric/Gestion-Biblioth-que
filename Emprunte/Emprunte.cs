using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBibliotheque.Emprunte
{
    public class Emprunte
    {
        public string dateDebut {  get; set; }
        public string dateRetour {  get; set; }
        public string type_interaction { get; set; }
        public string HeureDebut { get; set; }
        public string HeureRetour { get;set; }
    }
}
