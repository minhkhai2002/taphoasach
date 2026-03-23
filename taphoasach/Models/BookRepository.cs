using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;


namespace taphoasach.Models
{
    public class BookRepository
    {
        private string connStr = ConfigurationManager.ConnectionStrings["MyDbContext"].ConnectionString;

        public List<book> GetAllBooks()
        {
            List<book> list = new List<book>();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Books";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        book b = new book();

                        b.Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0;
                        b.Title = reader["Title"]?.ToString();
                        b.Author = reader["Author"]?.ToString();
                        b.Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0;
                        b.Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0;
                        b.ImageUrl = reader["ImageUrl"]?.ToString();

                        list.Add(b);
                    }
                }
            }

            return list;
        }
        public List<book> Search(string keyword)
        {
            List<book> list = new List<book>();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Books WHERE Title LIKE @key";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new book
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"])
                    });
                }
            }

            return list;
        }
        public void Insert(book b)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "INSERT INTO Books (Title, Author, Price, Quantity, ImageUrl) VALUES (@Title, @Author, @Price, @Quantity, @ImageUrl)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Title", b.Title);
                cmd.Parameters.AddWithValue("@Author", b.Author);
                cmd.Parameters.AddWithValue("@Price", b.Price);
                cmd.Parameters.AddWithValue("@Quantity", b.Quantity);
                cmd.Parameters.AddWithValue("@ImageUrl", b.ImageUrl);

                cmd.ExecuteNonQuery();
            }
        }

        public void Update(book b)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "UPDATE Books SET Title=@Title, Author=@Author, Price=@Price, Quantity=@Quantity, ImageUrl=@ImageUrl WHERE Id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", b.Id);
                cmd.Parameters.AddWithValue("@Title", b.Title);
                cmd.Parameters.AddWithValue("@Author", b.Author);
                cmd.Parameters.AddWithValue("@Price", b.Price);
                cmd.Parameters.AddWithValue("@Quantity", b.Quantity);
                cmd.Parameters.AddWithValue("@ImageUrl", b.ImageUrl);

                cmd.ExecuteNonQuery();
            }
        }
        public void Delete(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "DELETE FROM Books WHERE Id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }
        }
        public book GetById(int id)
        {
            book b = null;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Books WHERE Id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    b = new book()
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Author = reader["Author"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        ImageUrl = reader["ImageUrl"].ToString()
                    };
                }
            }

            return b;
        }
    }
}