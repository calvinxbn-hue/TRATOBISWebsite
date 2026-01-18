using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TRATOBIS.Models;
using System.Data.SqlClient;

namespace TRATOBIS.Controllers
{
    public class AccountsController : Controller
    {
        Database db = new Database();



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registration(Users u, string newPassword)
        {
            if (string.IsNullOrEmpty(newPassword))
            {
                TempData["Error"] = "Password is required";
                return RedirectToAction("Index", "Home");
            }

            using (SqlConnection con = db.con)
            {
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM AccountsTable WHERE Email=@Email";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@Email", u.Email);

                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    TempData["Error"] = "Email already exists";
                    return RedirectToAction("Index", "Home");
                }

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

                string insertQuery = @"INSERT INTO AccountsTable
        (FirstName, LastName, ContactNumber, Email, Password, Roles)
        VALUES (@FirstName, @LastName, @ContactNumber, @Email, @Password, @Roles)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@FirstName", u.FirstName);
                cmd.Parameters.AddWithValue("@LastName", u.LastName);
                cmd.Parameters.AddWithValue("@ContactNumber", u.ContactNumber);
                cmd.Parameters.AddWithValue("@Email", u.Email);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);
                cmd.Parameters.AddWithValue("@Roles", "Users");

                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Account created successfully";
            return RedirectToAction("Index", "Home"); // ✅ SAME PAGE
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignIn(Users u)
        {
            if (string.IsNullOrEmpty(u.Email) || string.IsNullOrEmpty(u.Password))
            {
                TempData["Error"] = "Email and Password are required";
                return RedirectToAction("Index", "Home"); // login modal wali page
            }

            db.con.Open();

            string q = "SELECT * FROM [AccountsTable] WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(q, db.con);
            cmd.Parameters.AddWithValue("@Email", u.Email);

            SqlDataReader sdr = cmd.ExecuteReader();

            if (!sdr.Read())
            {
                sdr.Close();
                db.con.Close();

                TempData["Error"] = "Invalid Email or Password";
                return RedirectToAction("Index", "Home");
            }

            string storedHashedPassword = sdr["Password"].ToString();

            // ✅ BCrypt password check
            if (!BCrypt.Net.BCrypt.Verify(u.Password, storedHashedPassword))
            {
                sdr.Close();
                db.con.Close();

                TempData["Error"] = "Invalid Email or Password";
                return RedirectToAction("Index", "Home");
            }

            // ✅ LOGIN SUCCESS
            Session["Roles"] = sdr["Roles"].ToString();
            Session["Email"] = sdr["Email"].ToString();
            Session["Account_id"] = sdr["Account_id"].ToString();
            Session["Parent_id"] = sdr["Parent_id"].ToString();
            Session["FirstName"] = sdr["FirstName"].ToString();
            Session["LastName"] = sdr["LastName"].ToString();

            string role = sdr["Roles"].ToString();

            sdr.Close();
            db.con.Close();


            // 🔀 Role based redirect
            if (role == "Admin")
                return RedirectToAction("AdminDashboard", "Dashboard");

            if (role == "Users" || role == "Assistant")
                return RedirectToAction("UserDashboard", "Dashboard");

            if (role == "Client")
                return RedirectToAction("Index", "Home");

            // fallback
            return RedirectToAction("Index", "Home");
        }


        // 🔐 Show account settings form
        public ActionResult AccountSettings()
        {
            if (Session["Account_id"] == null)
                return RedirectToAction("Index", "Home");

            int accountId = Convert.ToInt32(Session["Account_id"]);

            Users user = null;

            db.con.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT FirstName, LastName, Email FROM AccountsTable WHERE Account_id=@id", db.con))
            {
                cmd.Parameters.AddWithValue("@id", accountId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new Users
                        {
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Email = reader["Email"].ToString()
                        };
                    }
                }
            }
            db.con.Close();

            return View(user); // pass current user data to view
        }

        // 🔹 Update Email
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateEmail(string newEmail)
        {
            if (Session["Account_id"] == null)
                return RedirectToAction("Index", "Home");

            if (string.IsNullOrEmpty(newEmail))
            {
                TempData["Error"] = "Email cannot be empty";
                return RedirectToAction("AccountSettings");
            }

            int accountId = Convert.ToInt32(Session["Account_id"]);

            db.con.Open();

            // Check if email already exists
            using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM AccountsTable WHERE Email=@Email AND Account_id<>@id", db.con))
            {
                checkCmd.Parameters.AddWithValue("@Email", newEmail);
                checkCmd.Parameters.AddWithValue("@id", accountId);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (exists > 0)
                {
                    db.con.Close();
                    TempData["Error"] = "Email already in use";
                    return RedirectToAction("AccountSettings");
                }
            }

            // Update email
            using (SqlCommand cmd = new SqlCommand("UPDATE AccountsTable SET Email=@Email WHERE Account_id=@id", db.con))
            {
                cmd.Parameters.AddWithValue("@Email", newEmail);
                cmd.Parameters.AddWithValue("@id", accountId);
                cmd.ExecuteNonQuery();
            }

            db.con.Close();
            TempData["Success"] = "Email updated successfully";
            return RedirectToAction("AccountSettings");
        }

        // 🔹 Update Password
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePassword(string currentPassword, string newPassword)
        {
            if (Session["Account_id"] == null)
                return RedirectToAction("Index", "Home");

            if (string.IsNullOrEmpty(newPassword))
            {
                TempData["Error"] = "New password cannot be empty";
                return RedirectToAction("AccountSettings");
            }

            int accountId = Convert.ToInt32(Session["Account_id"]);
            string hashedPasswordInDb = null;

            db.con.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT Password FROM AccountsTable WHERE Account_id=@id", db.con))
            {
                cmd.Parameters.AddWithValue("@id", accountId);
                hashedPasswordInDb = cmd.ExecuteScalar()?.ToString();
            }

            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(currentPassword, hashedPasswordInDb))
            {
                db.con.Close();
                TempData["Error"] = "Current password is incorrect";
                return RedirectToAction("AccountSettings");
            }

            // Update new password
            string hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
            using (SqlCommand cmd = new SqlCommand("UPDATE AccountsTable SET Password=@Password WHERE Account_id=@id", db.con))
            {
                cmd.Parameters.AddWithValue("@Password", hashedNewPassword);
                cmd.Parameters.AddWithValue("@id", accountId);
                cmd.ExecuteNonQuery();
            }

            db.con.Close();
            TempData["Success"] = "Password updated successfully";
            return RedirectToAction("AccountSettings");
        }

        public ActionResult LogOut()
        {
            Session.RemoveAll(); //Clear all session variables
            return RedirectToAction("Index", "Home");
        }


    }
}