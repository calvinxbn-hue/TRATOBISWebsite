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
    public class WishListController : Controller
    {

        Database db = new Database();

        // GET: WishList
        public ActionResult AddWishList(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Index", "Home");

            db.con.Open();

            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM WishList WHERE Account_id = @Account_id AND ProductDetail_id = @pid",
                db.con);

            checkCmd.Parameters.AddWithValue("@Account_id", Session["Account_id"]);
            checkCmd.Parameters.AddWithValue("@pid", id);

            int exists = (int)checkCmd.ExecuteScalar();

            if (exists == 0)
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO WishList (ProductDetail_id, Account_id) VALUES (@pid, @Account_id)",
                    db.con);

                cmd.Parameters.AddWithValue("@pid", id);
                cmd.Parameters.AddWithValue("@Account_id", Session["Account_id"]);
                cmd.ExecuteNonQuery();
            }

            db.con.Close();

            return RedirectToAction("ShowWishList", "WishList");
        }


        public ActionResult ShowWishList()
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
            return RedirectToAction("ShowWishList");
        }



    }
}