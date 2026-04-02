using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using MySql.Data.MySqlClient;

namespace CRMProject.Pages.Customers
{
    public class CreateModel : PageModel
    {
        [BindProperty, Required(ErrorMessage="Enter name")]
        public string Name { get; set; } = "";

        [BindProperty, Required, EmailAddress]
        public string Email { get; set; } = "";

        [BindProperty, Required]
        public string Phone { get; set; } = "";

        public void OnGet()
        {
            
        }

       public string ErrorMessage { get; set; } = "";

public void OnPost()
{
    if (!ModelState.IsValid)
    {
        Console.WriteLine("Form is Invalid");
        return;
    }

    try
    {
        using (var connection = new MySqlConnection(
            "Server=localhost;Port=3306;Database=dkte;Uid=root;Pwd=admin;"))
        {
            connection.Open();

            var command = new MySqlCommand(
                "INSERT INTO Customers (name, email, phone) VALUES (@CustName, @CustEmail, @CustPhone)",
                connection);

            command.Parameters.AddWithValue("@CustName", Name);
            command.Parameters.AddWithValue("@CustEmail", Email);
            command.Parameters.AddWithValue("@CustPhone", Phone);

            int i = command.ExecuteNonQuery();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error adding customer. Error: " + ex.Message);
        ErrorMessage = ex.Message;
        return;
    }

    Response.Redirect("/Customers/Index");
}
    }
}