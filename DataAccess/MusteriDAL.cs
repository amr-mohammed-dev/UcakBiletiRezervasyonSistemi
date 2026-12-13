using System;
using System.Collections.Generic;
using System.Data.SQLite;
using WinFormsApp1.Models;

namespace WinFormsApp1.DataAccess
{
    public class MusteriDAL : IRepository<Musteri>
    {
        public List<Musteri> GetAll()
        {
            List<Musteri> musteriler = new List<Musteri>();
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Musteriler";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        musteriler.Add(new Musteri
                        {
                            MusteriID = Convert.ToInt32(reader["MusteriID"]),
                            Ad = reader["Ad"].ToString(),
                            Soyad = reader["Soyad"].ToString(),
                            TC_Kimlik = reader["TC_Kimlik"].ToString(),
                            Telefon = reader["Telefon"].ToString()
                        });
                    }
                }
            }
            return musteriler;
        }

        public void Add(Musteri musteri)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Musteriler (Ad, Soyad, TC_Kimlik, Telefon) VALUES (@p1, @p2, @p3, @p4)";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", musteri.Ad);
                    cmd.Parameters.AddWithValue("@p2", musteri.Soyad);
                    cmd.Parameters.AddWithValue("@p3", musteri.TC_Kimlik);
                    cmd.Parameters.AddWithValue("@p4", musteri.Telefon);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Musteri musteri)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Musteriler SET Ad = @p1, Soyad = @p2, TC_Kimlik = @p3, Telefon = @p4 WHERE MusteriID = @p5";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", musteri.Ad);
                    cmd.Parameters.AddWithValue("@p2", musteri.Soyad);
                    cmd.Parameters.AddWithValue("@p3", musteri.TC_Kimlik);
                    cmd.Parameters.AddWithValue("@p4", musteri.Telefon);
                    cmd.Parameters.AddWithValue("@p5", musteri.MusteriID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int musteriId)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Musteriler WHERE MusteriID = @p1";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", musteriId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // haricMusteriId: güncelleme sırasında kişinin kendi kaydını saymamak için (yeni kayıtta 0)
        public bool TcVarMi(string tcKimlik, int haricMusteriId = 0)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Musteriler WHERE TC_Kimlik = @p1 AND MusteriID <> @p2";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", tcKimlik);
                    cmd.Parameters.AddWithValue("@p2", haricMusteriId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }
}