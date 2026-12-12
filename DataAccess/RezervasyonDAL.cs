using System;
using System.Collections.Generic;
using System.Data;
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
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rezervasyonlar.Add(new Rezervasyon
                        {
                            RezervasyonID = Convert.ToInt32(reader["RezervasyonID"]),
                            MusteriID = Convert.ToInt32(reader["MusteriID"]),
                            UcusID = Convert.ToInt32(reader["UcusID"]),
                            KoltukNo = reader["KoltukNo"].ToString(),
                            IslemTarihi = reader["IslemTarihi"].ToString()
                        });
                    }
                }
            }
            return rezervasyonlar;
        }

        // Tablo adinda "KoltukNo" yazim hatasi var; veritabaniyla uyumlu kalmasi icin ayni birakildi.
        public void Add(Rezervasyon rezervasyon)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Rezervasyonlar (MusteriID, UcusID, KoltukNo, IslemTarihi) VALUES (@p1, @p2, @p3, @p4)";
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

        public void Delete(int rezervasyonId)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Rezervasyonlar WHERE RezervasyonID = @p1";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", rezervasyonId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ekranda musteri adi ve ucus bilgisini gostermek icin JOIN'li liste
        public DataTable GetDetayli()
        {
            DataTable tablo = new DataTable();
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT r.RezervasyonID AS RezervasyonID,
                                        m.Ad || ' ' || m.Soyad AS Musteri,
                                        u.KalkisYeri || ' - ' || u.VarisYeri AS Ucus,
                                        u.KalkisZamani AS KalkisZamani,
                                        r.KoltukNo AS Koltuk,
                                        u.Fiyat AS Fiyat,
                                        r.IslemTarihi AS IslemTarihi
                                 FROM Rezervasyonlar r
                                 JOIN Musteriler m ON m.MusteriID = r.MusteriID
                                 JOIN Ucuslar u ON u.UcusID = r.UcusID
                                 ORDER BY r.RezervasyonID DESC";
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn))
                {
                    adapter.Fill(tablo);
                }
            }
            return tablo;
        }

        public int CountByUcus(int ucusId)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Rezervasyonlar WHERE UcusID = @p1";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", ucusId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int CountByMusteri(int musteriId)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Rezervasyonlar WHERE MusteriID = @p1";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", musteriId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool KoltukDoluMu(int ucusId, string koltukNo)
        {
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Rezervasyonlar WHERE UcusID = @p1 AND UPPER(KoltukNo) = UPPER(@p2)";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", ucusId);
                    cmd.Parameters.AddWithValue("@p2", koltukNo);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }
}