using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBibliotheque.composant
{
    internal class DatebaseManager
    {
        public DatabaseConnection dbConnection = new DatabaseConnection();    
        public List<Livre> GetLivreFromDatabase()
        {
            List<Livre> livres = new List<Livre>();
            try
            {
                using (MySqlConnection connection = dbConnection.GetConnection())
                {
                        //connection.Open();
                        string query = "SELECT * FROM ouvrage";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                            livres.Add(new Livre
                            {
                                CodeLivre = reader.GetString(0),
                                Titre = reader.GetString(1),
                                Auteur = reader.GetString(2),
                                Categorie = reader.GetString(3),
                                DatePublication = reader.GetDateTime(4),
                                Statut = reader.GetString(5),
                                ImageLivre = reader.GetString(6),
                                NbrCopie = reader.GetInt32(7),
                                CodeISBN = reader.GetString(8),
                                Emplacement = reader.GetString(9),
                            });
                            
                            }
                        }
                } 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lozaaaaaa:  " + ex, "Grand Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return livres;
        }
    }
}
