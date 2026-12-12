using System;
using System.Collections.Generic;
using System.Data.SQLite;
using WinFormsApp1.Models;

namespace WinFormsApp1.DataAccess
{
    public class UcusDAL
    {
        public List<Ucus> GetAll()
        {
            List<Ucus> ucuslar = new List<Ucus>();
            using (SQLiteConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Ucuslar";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ucuslar.Add(new Ucus
                            {
                                UcusID = Convert.ToInt32(reader["UcusID"]),
                                KalkisYeri = reader["KalkisYeri"].ToString(),
                                VarisYeri = reader["VarisYeri"].ToString(),
                                KalkisZamani = reader["KalkisZamani"].ToString(),
                                Fiyat = Convert.ToDouble(reader["Fiyat"]),
                                Kapasite = Convert.ToInt32(reader["Kapasite"])
                            });
                        }
                    }
                }
            }
            return ucuslar;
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
    }
}