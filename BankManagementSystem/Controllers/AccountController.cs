using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using BankManagementSystem.Models;

namespace BankManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Index()
        {
            List<Account> accounts = new List<Account>();

            string connStr = ConfigurationManager
                .ConnectionStrings["BankManagementSystemDB"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT AccountId, AccountHolderName, Balance FROM Accounts";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    accounts.Add(new Account
                    {
                        AccountId = (int)reader["AccountId"],
                        AccountHolderName = reader["AccountHolderName"].ToString(),
                        Balance = (decimal)reader["Balance"]
                    });
                }
            }

            return View(accounts);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Account acc)
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["BankManagementSystemDB"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Accounts (AccountHolderName, Balance) VALUES (@name, @balance)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", acc.AccountHolderName);
                cmd.Parameters.AddWithValue("@balance", acc.Balance);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["BankManagementSystemDB"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Accounts WHERE AccountId = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

    }
}
