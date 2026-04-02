using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace CRMProject.Pages.Customers
{
    public class IndexModel : PageModel
    {
        public List<CustomerInfo> listCustomers = new List<CustomerInfo>();

        public void OnGet()
        {
            try
            {
                using (var connection = new MySqlConnection(
                   "Server=localhost;Port=3306;Database=dkte;Uid=root;Pwd=admin;"))
                {
                    connection.Open();

                    var command = new MySqlCommand("SELECT * FROM customers", connection);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listCustomers.Add(new CustomerInfo
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Email = reader.GetString("Email"),
                                Phone = reader.GetString("Phone")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving customers: {ex.Message}");
            }
        }
    }

    public class CustomerInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}