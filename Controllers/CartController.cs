using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TRATOBIS.Models;

namespace TRATOBIS.Controllers
{
    public class CartController : Controller
    {
        // GET: Cart

        Database db = new Database();


        public ActionResult AddCart(string id)
        {
            if (Session["Account_id"] == null)
            {
                return RedirectToAction("SignIn", "Accounts");
            }

            int accountId = Convert.ToInt32(Session["Account_id"]);

            if (Session["Roles"] != null && Session["Roles"].ToString() == "Assistant")
            {
                accountId = Convert.ToInt32(Session["Parent_id"]);
            }

            db.con.Open();

            // 🔹 Check if product already in cart
            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Cart WHERE Account_id = @Account_id AND ProductDetail_id = @pid AND Status = @Status",
                db.con
            );

            checkCmd.Parameters.AddWithValue("@Account_id", accountId);
            checkCmd.Parameters.AddWithValue("@pid", id);
            checkCmd.Parameters.AddWithValue("@Status", "Pending");

            int exists = (int)checkCmd.ExecuteScalar();

            // 🔹 If not exists → add to cart
            if (exists == 0)
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Cart (ProductDetail_id, Qty, Status, Account_id, Date)
              VALUES (@pid, @qty, @status, @Account_id, @Date)",
                    db.con
                );

                cmd.Parameters.AddWithValue("@pid", id);
                cmd.Parameters.AddWithValue("@qty", 1);
                cmd.Parameters.AddWithValue("@status", "Pending");
                cmd.Parameters.AddWithValue("@Account_id", accountId);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now);

                cmd.ExecuteNonQuery();
            }

            // ✅ REMOVE FROM WISHLIST (if exists)
            SqlCommand removeWishlistCmd = new SqlCommand(
                "DELETE FROM WishList WHERE Account_id = @Account_id AND ProductDetail_id = @pid",
                db.con
            );

            removeWishlistCmd.Parameters.AddWithValue("@Account_id", accountId);
            removeWishlistCmd.Parameters.AddWithValue("@pid", id);

            removeWishlistCmd.ExecuteNonQuery();

            db.con.Close();

            return RedirectToAction("ViewCart", "Cart");
        }


        public ActionResult ViewCart()
        {
            // 🔐 Role check
            if (Session["Roles"] == null ||
                (Session["Roles"].ToString() != "Users" &&
                 Session["Roles"].ToString() != "Assistant"))
            {
                Session.RemoveAll();
                return RedirectToAction("Index", "Home");
            }

            List<Products> cart = new List<Products>();

            // 👤 Determine correct account id
            int accountId;
            if (Session["Roles"].ToString() == "Users")
            {
                accountId = Convert.ToInt32(Session["Account_id"]);
            }
            else // Assistant
            {
                accountId = Convert.ToInt32(Session["Parent_id"]);
            }

            string query = @"
        SELECT 
    c.Cart_id,
    c.ProductDetail_id,
    c.Qty,
    c.Status,
    p.DescriptionField1,
	p.DescriptionField2,
    adz.FactoryArticleNumber,
	
	adz.Document
FROM Cart c
INNER JOIN [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] p  OUTER APPLY (
    SELECT TOP 1 *
    FROM artikeldokumentenzuordnungen adz
    WHERE adz.FactoryArticleNumber = p.FactoryArticleNumber
    ORDER BY adz.DocumentSortOrder
) adz

    ON c.ProductDetail_id = p.FactoryArticleNumber
WHERE c.Status = 'Pending' AND c.Account_id = @accId";

            try
            {
                db.con.Open();

                using (SqlCommand cmd = new SqlCommand(query, db.con))
                {
                    cmd.Parameters.Add("@accId", SqlDbType.Int).Value = accountId;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cart.Add(new Products
                            {
                                Cart_id = Convert.ToInt32(reader["Cart_id"]),
                                ProductDetail_id = reader["ProductDetail_id"].ToString(),
                                Qty = reader["Qty"] != DBNull.Value ? Convert.ToInt32(reader["Qty"]) : 1,
                                Status = reader["Status"]?.ToString() ?? "Pending",
                                DescriptionField1 = reader["DescriptionField1"]?.ToString() ?? "",

                                FactoryArticleNumber = reader["FactoryArticleNumber"]?.ToString() ?? "",
                                DescriptionField2 = reader["DescriptionField2"]?.ToString() ?? "",
                                Document = reader["Document"] == DBNull.Value
                   ? null
                   : reader["Document"].ToString()
                            });
                        }
                    }
                }
            }
            finally
            {
                if (db.con.State == ConnectionState.Open)
                    db.con.Close();
            }

            return View(cart);
        }


        public ActionResult RemoveFromCart(int cartId)
        {
            // 🔐 Login check
            if (Session["Account_id"] == null)
            {
                return RedirectToAction("SignIn", "Accounts");
            }

            try
            {
                db.con.Open();

                string query = "DELETE FROM Cart WHERE Cart_id = @cartId";

                using (SqlCommand cmd = new SqlCommand(query, db.con))
                {
                    cmd.Parameters.Add("@cartId", SqlDbType.Int).Value = cartId;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                if (db.con.State == ConnectionState.Open)
                    db.con.Close();
            }

            // 🔁 Refresh cart page
            return RedirectToAction("ViewCart");
        }



    }
}