using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionBibliotheque.composant;
using MySql.Data.MySqlClient;

namespace GestionBibliotheque.Adherents
{
    internal class DatabaseManager
    {
        public DatabaseConnection dbConnection = new DatabaseConnection();

        public List<Membre> GetMembreFromDatabase()
        {
            List<Membre> membres = new List<Membre>();
            try
            {
             
                using (MySqlConnection connection = dbConnection.GetConnection())
                {
                    string query = "SELECT A.numAdherent,A.NomAdherent,A.Email,A.Adresse,A.metier,L.Titre, E.Type_interaction ,E.dateRetour, E.numRecuperation ,E.dateDebut FROM emprunte E JOIN adherent A ON A.numAdherent = E.numAdherent JOIN ouvrage L ON E.CodeLivre = L.CodeLivre";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            membres.Add(new Membre
                            {
                                NumAdherent = reader.GetString(0),
                                NomAdherent = reader.GetString(1),
                                Email = reader.GetString(2),
                                Adresse = reader.GetString(3),
                                Metier = reader.GetString(4),
                                TitreLivre = reader.GetString(5),
                                Action = reader.GetString(6),
                                dateRetour = reader.GetDateTime(7),
                                NumRecuperation = reader.GetString(8),
                                dateDebut = reader.GetDateTime(9),
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lozaaaaaa:  " + ex, "Grand Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return membres;
        }
    }
}
