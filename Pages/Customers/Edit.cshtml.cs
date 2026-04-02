using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using MySql.Data.MySqlClient;

namespace CRMProject.Pages.Customers
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public int Id { get; set; }

        [BindProperty, Required]
        public string Name { get; set; } = "";

        [BindProperty, Required, EmailAddress]
        public string Email { get; set; } = "";

        [BindProperty, Required]
        public string Phone { get; set; } = "";

        public string ErrorMessage { get; set; } = "";

        // LOAD DATA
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
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }

            return Page();
        }

        // UPDATE DATA
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                using (var connection = new MySqlConnection(
                    "Server=localhost;Port=3306;Database=dkte;Uid=root;Pwd=admin;"))
                {
                    connection.Open();

                    var command = new MySqlCommand(
                        "UPDATE Customers SET Name=@Name, Email=@Email, Phone=@Phone WHERE Id=@Id",
                        connection);

                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Phone", Phone);
                    command.Parameters.AddWithValue("@Id", Id);

                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }

            return RedirectToPage("/Customers/Index");
        }
    }
}