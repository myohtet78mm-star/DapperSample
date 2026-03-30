using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TB5.ConsoleApp.DapperSample.DapperSample
{
    public class DapperService
    {
        private string connectionString = "Data Source =DESKTOP-IMRKEDC;Initial Catalog=Batch5MiniPOS;User ID=sa;Password=sasa@123;Trust Server Certificate=True;";

        public void Create()
        {
            string query = @"
            INSERT INTO [dbo].[Tbl_Product]([Name],[Price])
            VALUES (@Name,@Price)";

            using IDbConnection connection = new SqlConnection(connectionString);
            connection.Open();

            int result = connection.Execute(query, new { Name = "Strawberry", Price = 500 });
  
          // if else
            string message = result > 0 ? "Product updated successfully." : "Failed to update product.";
            Console.WriteLine(message);
 
        }

        public void Read()
        {
            string query = "SELECT * FROM Tbl_Product";
            using IDbConnection connection = new SqlConnection(connectionString);

            connection.Open();


            List<Tbl_Product> lst = connection.Query<Tbl_Product>(query).ToList();

            foreach (Tbl_Product item in lst)
            {
                Console.WriteLine(item.Id);
                Console.WriteLine(item.Name);
                Console.WriteLine(item.Price);
            }   



        }
        public void Edit()
        {
            string query = "SELECT * FROM Tbl_Product where Id=@Id";
            using IDbConnection connection = new SqlConnection(connectionString);
            connection.Open();

            var item = connection.Query<Tbl_Product>(query, new
            {
                Id = 0
            }).FirstOrDefault(); 
            
            if(item is null)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            Console.WriteLine(item.Id);
            Console.WriteLine(item.Name);
            Console.WriteLine(item.Price);





            // if (dt.Rows.Count == 0)
            // {
            //    Console.WriteLine("Product not found.");
            //    return;
            //  }


            //  DataRow row = dt.Rows[0];


            //   int id = Convert.ToInt32(row["Id"]);
            //  string name = row["Name"].ToString();
            //   decimal price = Convert.ToDecimal(row["Price"]);

            //  Console.WriteLine($"Id:{id} - Name: {name} -Price {price}");

        }
        public void Update()
     
        {
        }
        public void UpdateProduct(int id, string name, decimal  price)
        {
            string query = @"
    UPDATE [dbo].[Tbl_Product]
    SET [Name] = @Name,
        [Price] = @Price
    WHERE [Id] = @Id";

            using IDbConnection connection = new SqlConnection(connectionString);
            {
                connection.Open();
              int result = connection.Execute(query, new


                {
                    Id = 1,
                    Name = "Banana",
                    Price = 100
                });
                    connection.Close();

                    string message = result > 0
                        ? "Product updated successfully."
                        : "Failed to update product.";

                    Console.WriteLine(message);
                }
            }

        public void delete()
        { }
        public void DeleteProduct(int id)
        {
            string query = @"
    DELETE FROM [dbo].[Tbl_Product]
    WHERE [Id] = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Id", 1);

                    int result = cmd.ExecuteNonQuery();
                    connection.Close();
                    string message = result > 0
                        ? "Product deleted successfully."
                        : "Failed to delete product.";

                    Console.WriteLine(message);
                }
            }
        }


    }
    public class Tbl_Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
    }

}
