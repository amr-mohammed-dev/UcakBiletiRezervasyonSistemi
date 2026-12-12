using System;
using System.Collections.Generic;
using System.Data.SQLite;
using WinFormsApp1.Models;

namespace WinFormsApp1.DataAccess
{
    public class RezervasyonDAL
    {
        public List<Rezervasyon> GetAll()
        {
            List<Rezervasyon> rezervasyonlar = new List<Rezervasyon>();
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Rezervasyonlar";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rezervasyonlar.Add(new Rezervasyon
                            {
                                RezervasyonID = Convert.ToInt32(reader["RezervasyonID"]),
                                MusteriID = Convert.ToInt32(reader["MusteriID"]),
                                UcusID = Convert.ToInt32(reader["UcusID"]),
                                KoltukNo = reader["KolkutNo"].ToString(),
                                IslemTarihi = reader["IslemTarihi"].ToString()
                            });
                        }
                    }
                }
            }
            return rezervasyonlar;
        }

        public void Add(Rezervasyon rezervasyon)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Rezervasyonlar (MusteriID, UcusID, KolkutNo, IslemTarihi) VALUES (@p1, @p2, @p3, @p4)";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", rezervasyon.MusteriID);
                    cmd.Parameters.AddWithValue("@p2", rezervasyon.UcusID);
                    cmd.Parameters.AddWithValue("@p3", rezervasyon.KoltukNo);
                    cmd.Parameters.AddWithValue("@p4", rezervasyon.IslemTarihi);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}