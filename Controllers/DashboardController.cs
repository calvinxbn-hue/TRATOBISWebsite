using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TRATOBIS.Models;
using System.Data.SqlClient;
using System.Data;
namespace TRATOBIS.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Dashboard

        Database db = new Database();



        //User Dashboard all the functionlity here
        public ActionResult UserDashboard()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Users")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult ShoppingCart()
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
            return RedirectToAction("ShoppingCart");
        }

        public ActionResult Checkout()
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

            // 🔹 Update cart status
            SqlCommand cmd = new SqlCommand(
                @"UPDATE Cart 
          SET Status = @status 
          WHERE Account_id = @accId AND Status = 'Pending'",
                db.con
            );

            cmd.Parameters.AddWithValue("@status", "Order Placed");
            cmd.Parameters.AddWithValue("@accId", accountId);
            cmd.ExecuteNonQuery();

            db.con.Close();

            // ✅ Success message
            TempData["OrderSuccess"] = "Order has been placed successfully!";

            // ✅ Redirect to ShoppingCart
            return RedirectToAction("ShoppingCart", "Dashboard");
        }



        public ActionResult WishList()
        {
            if (Session["Roles"] == null || Session["Roles"].ToString() != "Users")
            {
                Session.RemoveAll(); // Expire the session
                return RedirectToAction("Index", "Home");
            }

            List<Products> wishList = new List<Products>();

            string query = @"
        SELECT w.WishList_id, w.ProductDetail_id, p.DescriptionField1, p.DescriptionField2, adz.Document ,adz.FactoryArticleNumber
FROM WishList w
INNER JOIN [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] p  OUTER APPLY (
    SELECT TOP 1 *
    FROM artikeldokumentenzuordnungen adz
    WHERE adz.FactoryArticleNumber = p.FactoryArticleNumber
    ORDER BY adz.DocumentSortOrder
) adz

    ON w.ProductDetail_id = p.FactoryArticleNumber WHERE w.Account_id = @accId";

            db.con.Open();
            SqlCommand cmd = new SqlCommand(query, db.con);
            cmd.Parameters.AddWithValue("@accId", Session["Account_id"]);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                wishList.Add(new Products
                {
                    WishList_id = Convert.ToInt32(reader["WishList_id"]),
                    FactoryArticleNumber = reader["FactoryArticleNumber"].ToString(),
                    ProductDetail_id = reader["ProductDetail_id"].ToString(),
                    DescriptionField1 = reader["DescriptionField1"]?.ToString() ?? "",
                    DescriptionField2 = reader["DescriptionField2"]?.ToString() ?? "",
                    Document = reader["Document"] == DBNull.Value
                   ? null
                   : reader["Document"].ToString()

                });
            }

            db.con.Close();

            return View(wishList);
        }

        public ActionResult RemoveFromWishList(int wishid)
        {
            // 🔐 Login check
            if (Session["Account_id"] == null)
            {
                return RedirectToAction("SignIn", "Accounts");
            }

            try
            {
                db.con.Open();

                string query = "DELETE FROM WishList WHERE WishList_id = @wishid";

                using (SqlCommand cmd = new SqlCommand(query, db.con))
                {
                    cmd.Parameters.Add("@wishid", SqlDbType.Int).Value = wishid;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                if (db.con.State == ConnectionState.Open)
                    db.con.Close();
            }

            // 🔁 Refresh cart page
            return RedirectToAction("WishList");
        }



        public ActionResult ProductSearch()
        {
            List<ArtikelViewModel> products = new List<ArtikelViewModel>();

            string query = $@"
        SELECT TOP 6
            a.FactoryArticleNumber,
            a.DescriptionField1,
            a.DescriptionField2,
            a.[RecommendedRetailPriceexcl.Tax(Value)]            AS RecommendedRetailPrice,
            a.[RecommendedRetailPriceexcl.Tax(Currency)]         AS RecommendedRetailPriceCurrency,
            a.[RecommendedRetailPriceexcl.Tax (Basis)]           AS RecommendedRetailPriceBasis,
            a.[Recommended RetailPrice excl. Tax (Quantity Unit)] AS RecommendedRetailPriceQuantityUnit,
            adz.Document,
            adz.DocumentType,
            adz.ImageUsage,
            adz.SubstituteIndicator,
            adz.DocumentDescription,
            adz.DocumentSortOrder,
            adz.Language
        FROM [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] a
        OUTER APPLY (
            SELECT TOP 1 *
            FROM artikeldokumentenzuordnungen adz
            WHERE adz.FactoryArticleNumber = a.FactoryArticleNumber
            ORDER BY adz.DocumentSortOrder
        ) adz
        ORDER BY a.FactoryArticleNumber;
    ";

            db.con.Open();
            SqlCommand cmd = new SqlCommand(query, db.con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new ArtikelViewModel
                {
                    FactoryArticleNumber = reader["FactoryArticleNumber"].ToString(),
                    DescriptionField1 = reader["DescriptionField1"].ToString(),
                    DescriptionField2 = reader["DescriptionField2"].ToString(),
                    Document = reader["Document"].ToString(),
                });
            }

            db.con.Close();




            return View(products);
        }

        public ActionResult SpecialOffers()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Users")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }


        public ActionResult CustomOrders()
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
            a.FirstName,
            a.LastName,
            adz.Document
        FROM Cart c
        INNER JOIN AccountsTable a ON c.Account_id = a.Account_id
        INNER JOIN [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] p
            ON c.ProductDetail_id = p.FactoryArticleNumber
        OUTER APPLY (
            SELECT TOP 1 *
            FROM artikeldokumentenzuordnungen adz
            WHERE adz.FactoryArticleNumber = p.FactoryArticleNumber
            ORDER BY adz.DocumentSortOrder
        ) adz
        WHERE c.Status = 'Order Placed' AND c.Account_id = @accId";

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
                                FirstName = reader["FirstName"]?.ToString() ?? "",
                                LastName = reader["LastName"]?.ToString() ?? "",
                                DescriptionField1 = reader["DescriptionField1"]?.ToString() ?? "",
                                DescriptionField2 = reader["DescriptionField2"]?.ToString() ?? "",
                                Document = reader["Document"] == DBNull.Value ? null : reader["Document"].ToString()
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

            // ✅ Pass the cart to the view
            return View(cart);
        }





        //Admin Dashboard all the functionlity here
        public ActionResult AdminDashboard()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult product()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            List<ArtikelViewModel> products = new List<ArtikelViewModel>();

            string query = $@"
        SELECT TOP 6
            a.FactoryArticleNumber,
            a.DescriptionField1,
            a.DescriptionField2,
            a.[RecommendedRetailPriceexcl.Tax(Value)]            AS RecommendedRetailPrice,
            a.[RecommendedRetailPriceexcl.Tax(Currency)]         AS RecommendedRetailPriceCurrency,
            a.[RecommendedRetailPriceexcl.Tax (Basis)]           AS RecommendedRetailPriceBasis,
            a.[Recommended RetailPrice excl. Tax (Quantity Unit)] AS RecommendedRetailPriceQuantityUnit,
            adz.Document,
            adz.DocumentType,
            adz.ImageUsage,
            adz.SubstituteIndicator,
            adz.DocumentDescription,
            adz.DocumentSortOrder,
            adz.Language
        FROM [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] a
        OUTER APPLY (
            SELECT TOP 1 *
            FROM artikeldokumentenzuordnungen adz
            WHERE adz.FactoryArticleNumber = a.FactoryArticleNumber
            ORDER BY adz.DocumentSortOrder
        ) adz
        ORDER BY a.FactoryArticleNumber;
    ";

            db.con.Open();
            SqlCommand cmd = new SqlCommand(query, db.con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new ArtikelViewModel
                {
                    FactoryArticleNumber = reader["FactoryArticleNumber"].ToString(),
                    DescriptionField1 = reader["DescriptionField1"].ToString(),
                    DescriptionField2 = reader["DescriptionField2"].ToString(),
                    Document = reader["Document"].ToString(),
                });
            }

            db.con.Close();




            return View(products);

        }

        public ActionResult Category()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult Atributes()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult Availablity()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }
            List<ArtikelViewModel> products = new List<ArtikelViewModel>();

            string query = $@"
        SELECT TOP 6
            a.FactoryArticleNumber,
            a.DescriptionField1,
            a.DescriptionField2,
            a.[RecommendedRetailPriceexcl.Tax(Value)]            AS RecommendedRetailPrice,
            a.[RecommendedRetailPriceexcl.Tax(Currency)]         AS RecommendedRetailPriceCurrency,
            a.[RecommendedRetailPriceexcl.Tax (Basis)]           AS RecommendedRetailPriceBasis,
            a.[Recommended RetailPrice excl. Tax (Quantity Unit)] AS RecommendedRetailPriceQuantityUnit,
            adz.Document,
            adz.DocumentType,
            adz.ImageUsage,
            adz.SubstituteIndicator,
            adz.DocumentDescription,
            adz.DocumentSortOrder,
            adz.Language
        FROM [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] a
        OUTER APPLY (
            SELECT TOP 1 *
            FROM artikeldokumentenzuordnungen adz
            WHERE adz.FactoryArticleNumber = a.FactoryArticleNumber
            ORDER BY adz.DocumentSortOrder
        ) adz
        ORDER BY a.FactoryArticleNumber;
    ";

            db.con.Open();
            SqlCommand cmd = new SqlCommand(query, db.con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new ArtikelViewModel
                {
                    FactoryArticleNumber = reader["FactoryArticleNumber"].ToString(),
                    DescriptionField1 = reader["DescriptionField1"].ToString(),
                    DescriptionField2 = reader["DescriptionField2"].ToString(),
                    Document = reader["Document"].ToString(),
                });
            }

            db.con.Close();




            return View(products);
        }

        public ActionResult ProductReviews()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult ProductOption()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult ProductLists()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult ProductBarcode()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public ActionResult Users()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }
            List<Users> products = new List<Users>();

            string query = $@"
        SELECT *
FROM AccountsTable
WHERE Email <> 'admin@gmail.com';
";

            db.con.Open();
            SqlCommand cmd = new SqlCommand(query, db.con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new Users
                {
                    FirstName = reader["FirstName"].ToString(),
                    LastName = reader["LastName"].ToString(),
                    ContactNumber = reader["ContactNumber"].ToString(),
                    Email = reader["Email"].ToString(),
                    Roles = reader["Roles"].ToString(),
                });
            }

            db.con.Close();




            return View(products);
        }

        public ActionResult Adminsteration()
        {
            if (Session["Roles"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (Session["Roles"].ToString() != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }




    }
}