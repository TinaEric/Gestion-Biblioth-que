using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data;
using MySql.Data.MySqlClient;


namespace GestionBibliotheque
{
    public class DatabaseConnection //creation classe
    {
        private string connectionString; 
        // ra vo variable iray  atao private de mitaky valeur initialisation avy am constructeur
        public DatabaseConnection() //constructeur
        {
            connectionString = "server=localhost;Database=bibliotheque;Uid=root;Pwd=;";
        }
        //Methode pour recuperer la connexion 
        public MySqlConnection GetConnection() 
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            try
            {
                connection.Open();
                Console.WriteLine("connexion réussie!");
            }
            catch (Exception e)
            { 
               Console.WriteLine("Connexion à la base de donnés n'est pas réussi \n : " + e.Message); 
            }
            return connection;
        }
    }
}
