using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace CRMProject.Pages.Customers
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";

        public IActionResult OnGet(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(
                    "Server=localhost;Port=3306;Database=dkte;Uid=root;Pwd=admin;"))
                {
                    connection.Open();

                    var command = new MySqlCommand(
                        "SELECT * FROM Customers WHERE Id=@Id", connection);

                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Id = reader.GetInt32("Id");
                            Name = reader.GetString("Name");
                            Email = reader.GetString("Email");
                            Phone = reader.GetString("Phone");
                        }
                        else
                        {
                            return RedirectToPage("/Customers/Index");
                        }
                    }
                }
            }
            catch
            {
                return RedirectToPage("/Customers/Index");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            try
            {
                using (var connection = new MySqlConnection(
                    "Server=localhost;Port=3306;Database=dkte;Uid=root;Pwd=admin;"))
                {
                    connection.Open();

                    var command = new MySqlCommand(
                        "DELETE FROM Customers WHERE Id=@Id", connection);

                    command.Parameters.AddWithValue("@Id", Id);

                    command.ExecuteNonQuery();
                }
            }
            catch
            {
                return Page();
            }

            return RedirectToPage("/Customers/Index");
        }
    }
}