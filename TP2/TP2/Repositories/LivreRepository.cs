using System;
using Microsoft.Data.SqlClient;
using System.Data; 
using TP2.Models;

namespace TP2.Repositories
{
    public class LivreRepository
    {
        private string connectionString = "Server=localhost;Database=Bibliotheque;Trusted_Connection=True;TrustServerCertificate=True;";

        public void AjouterLivre(Livre livre)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Livres (Titre, Auteur, Annee, ISBN, Categorie, Quantite) VALUES (@Titre,@Auteur,@Annee,@ISBN,@Categorie,@Quantite)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Titre", livre.Titre);
                    cmd.Parameters.AddWithValue("@Auteur", livre.Auteur);
                    cmd.Parameters.AddWithValue("@Annee", livre.Annee);
                    cmd.Parameters.AddWithValue("@ISBN", livre.ISBN);
                    cmd.Parameters.AddWithValue("@Categorie", livre.Categorie);
                    cmd.Parameters.AddWithValue("@Quantite", livre.Quantite);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ListerLivres()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Livres";
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public void SupprimerLivre(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Livres WHERE IdLivre=@Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ajouter Update et autres méthodes si nécessaire
    
}
}
