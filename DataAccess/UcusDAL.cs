using System;
using System.Collections.Generic;
using System.Data.SQLite;
using WinFormsApp1.Models;

namespace WinFormsApp1.DataAccess
{
    public class UcusDAL : IRepository<Ucus>
    {
        private Ucus UcusOku(SQLiteDataReader reader)
        {
            return new Ucus
            {
                UcusID = Convert.ToInt32(reader["UcusID"]),
                KalkisYeri = reader["KalkisYeri"].ToString(),
                VarisYeri = reader["VarisYeri"].ToString(),
                KalkisZamani = reader["KalkisZamani"].ToString(),
                Fiyat = Convert.ToDouble(reader["Fiyat"]),
                Kapasite = Convert.ToInt32(reader["Kapasite"])
            };
        }

        public List<Ucus> GetAll()
        {
            List<Ucus> ucuslar = new List<Ucus>();
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Ucuslar";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ucuslar.Add(UcusOku(reader));
                    }
                }
            }
            return ucuslar;
        }

        public Ucus? GetById(int ucusId)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Ucuslar WHERE UcusID = @p1";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", ucusId);
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return UcusOku(reader);
                    }
                }
            }
            return null;
        }

        public void Add(Ucus ucus)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Ucuslar (KalkisYeri, VarisYeri, KalkisZamani, Fiyat, Kapasite) VALUES (@p1, @p2, @p3, @p4, @p5)";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", ucus.KalkisYeri);
                    cmd.Parameters.AddWithValue("@p2", ucus.VarisYeri);
                    cmd.Parameters.AddWithValue("@p3", ucus.KalkisZamani);
                    cmd.Parameters.AddWithValue("@p4", ucus.Fiyat);
                    cmd.Parameters.AddWithValue("@p5", ucus.Kapasite);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Ucus ucus)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Ucuslar SET KalkisYeri = @p1, VarisYeri = @p2, KalkisZamani = @p3, Fiyat = @p4, Kapasite = @p5 WHERE UcusID = @p6";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", ucus.KalkisYeri);
                    cmd.Parameters.AddWithValue("@p2", ucus.VarisYeri);
                    cmd.Parameters.AddWithValue("@p3", ucus.KalkisZamani);
                    cmd.Parameters.AddWithValue("@p4", ucus.Fiyat);
                    cmd.Parameters.AddWithValue("@p5", ucus.Kapasite);
                    cmd.Parameters.AddWithValue("@p6", ucus.UcusID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int ucusId)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Ucuslar WHERE UcusID = @p1";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", ucusId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}