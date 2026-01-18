using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TRATOBIS.Models;

namespace TRATOBIS.Controllers
{
    public class HomeController : Controller
    {


        Database db = new Database();


        public ActionResult Index()
        {
            List<ArtikelViewModel> products = new List<ArtikelViewModel>();

            string query = @"SELECT TOP 10
    a.FactoryArticleNumber,
    a.DescriptionField1,
    a.DescriptionField2,

    a.[RecommendedRetailPriceexcl.Tax(Value)]            AS RecommendedRetailPrice,
    a.[RecommendedRetailPriceexcl.Tax(Currency)]         AS RecommendedRetailPriceCurrency,
    a.[RecommendedRetailPriceexcl.Tax (Basis)]            AS RecommendedRetailPriceBasis,
    a.[Recommended RetailPrice excl. Tax (Quantity Unit)]    AS RecommendedRetailPriceQuantityUnit,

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

ORDER BY a.FactoryArticleNumber";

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
                    Document = reader["Document"] == DBNull.Value
                   ? null
                   : reader["Document"].ToString()
                });
            }

            db.con.Close();

            return View(products);
        }

        public ActionResult AboutUs()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult Shop(string search)
        {
            List<ArtikelViewModel> products = new List<ArtikelViewModel>();

            string query = @"
        SELECT
            a.FactoryArticleNumber,
            a.DescriptionField1,
            a.DescriptionField2,
            a.[RecommendedRetailPriceexcl.Tax(Value)] AS RecommendedRetailPrice,
            adz.Document
        FROM [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] a
        OUTER APPLY (
            SELECT TOP 1 *
            FROM artikeldokumentenzuordnungen adz
            WHERE adz.FactoryArticleNumber = a.FactoryArticleNumber
            ORDER BY adz.DocumentSortOrder
        ) adz
        WHERE (@search IS NULL OR 
               a.DescriptionField1 LIKE '%' + @search + '%' OR
               a.DescriptionField2 LIKE '%' + @search + '%' OR
               a.FactoryArticleNumber LIKE '%' + @search + '%')
        ORDER BY a.FactoryArticleNumber;
    ";

            db.con.Open();
            SqlCommand cmd = new SqlCommand(query, db.con);
            cmd.Parameters.AddWithValue("@search", (object)search ?? DBNull.Value);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new ArtikelViewModel
                {
                    FactoryArticleNumber = reader["FactoryArticleNumber"].ToString(),
                    DescriptionField1 = reader["DescriptionField1"].ToString(),
                    DescriptionField2 = reader["DescriptionField2"].ToString(),
                    Document = reader["Document"]?.ToString()
                });
            }

            db.con.Close();

            return View(products);
        }


        public ActionResult ProductDetailPage(string id)
        {

            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("Index", "Home");
            }

            else
            {

                ArtikelViewModel product = null;

                string query = @"SELECT TOP 10 
    a.FactoryArticleNumber,
    a.GTIN,
    a.DescriptionField1,
    a.DescriptionField2,
    a.MinOrderQuantity,
    a.MinOrderQuantityUnit,
    a.AlternativeItem,
    a.SparePartsListNumber,
    a.Series,
    a.ModelNumber,
    a.Length,
    a.Height,
    a.Weight,
    a.WeightUnit,
    a.ValueAddedTax,
    a.StandardDeliveryTime,

    a.[RecommendedRetailPriceexcl.Tax(Value)]            AS RecommendedRetailPrice,
    a.[RecommendedRetailPriceexcl.Tax(Currency)]         AS RecommendedRetailPriceCurrency,
    a.[RecommendedRetailPriceexcl.Tax (Basis)]            AS RecommendedRetailPriceBasis,
    a.[Recommended RetailPrice excl. Tax (Quantity Unit)]    AS RecommendedRetailPriceQuantityUnit,

    a.[PackagingUnit1–Type]      AS PackagingUnit1Type,
    a.[PackagingUnit1–Quantity]  AS PackagingUnit1Quantity,
    a.[PackagingUnit1–GTIN]      AS PackagingUnit1GTIN,
    a.[PackagingUnit1–Length]    AS PackagingUnit1Length,
    a.[PackagingUnit1–LengthUnit] AS PackagingUnit1LengthUnit,
    a.[PackagingUnit1–Width]     AS PackagingUnit1Width,
    a.[PackagingUnit1–WidthUnit] AS PackagingUnit1WidthUnit,
    a.[PackagingUnit1–Height]    AS PackagingUnit1Height,
    a.[PackagingUnit1–HeightUnit] AS PackagingUnit1HeightUnit,
    a.[PackagingUnit1–Weight]    AS PackagingUnit1Weight,
    a.[PackagingUnit1–WeightUnit] AS PackagingUnit1WeightUnit,

    a.ContentQuantity,
    a.ContentUnit,

    adz.Document,
    adz.DocumentType,
    adz.ImageUsage,
    adz.SubstituteIndicator,
    adz.DocumentDescription,
    adz.DocumentSortOrder,
    adz.Language,

    dimst.DimensionTextLine,

    zca.ArticleShortDescription,
    zca.ArticleDescription,
    zca.MarketingText,

    az.AccessoryItem,
    az.Quantity,

    arts.Associated_Article AS AssociatedArticle,
    arts.Crowd,

    etz.ArticleReferenceType,
    etz.LineNumber,
    etz.LineType,
    etz.ListNumber,
    etz.PositionNumber,
    etz.PriceGroup,
    etz.Text

FROM [Untitled spreadsheet - Manufacturer Grohe  - Test_data_mapping] a

OUTER APPLY (
    SELECT TOP 1 *
    FROM artikeldokumentenzuordnungen adz
    WHERE adz.FactoryArticleNumber = a.FactoryArticleNumber
    ORDER BY adz.DocumentSortOrder
) adz

OUTER APPLY (
    SELECT TOP 1 *
    FROM dimensionstexte dimst
    WHERE dimst.FactoryArticleNumber = a.FactoryArticleNumber
    ORDER BY dimst.DimensionTextLine
) dimst

OUTER APPLY (
    SELECT TOP 1 *
    FROM zusaetzliche_artikeltexte zca
    WHERE zca.FactoryArticleNumber = a.FactoryArticleNumber
    ORDER BY zca.ArticleShortDescription
) zca

OUTER APPLY (
    SELECT TOP 1 *
    FROM artikelzubehoer az
    WHERE az.FactoryArticleNumber = a.FactoryArticleNumber
    ORDER BY az.AccessoryItem
) az

OUTER APPLY (
    SELECT TOP 1 *
    FROM artikelsets arts
    WHERE arts.FactoryArticleNumber = a.FactoryArticleNumber
    ORDER BY arts.Associated_Article
) arts

OUTER APPLY (
    SELECT TOP 1 *
    FROM ersatzteillisten etz
    WHERE etz.SparePart = a.FactoryArticleNumber
    ORDER BY etz.LineNumber
) etz

WHERE a.FactoryArticleNumber = @FactoryArticleNumber ORDER BY a.FactoryArticleNumber";

                db.con.Open();
                SqlCommand cmd = new SqlCommand(query, db.con);
                cmd.Parameters.AddWithValue("@FactoryArticleNumber", id);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    product = new ArtikelViewModel
                    {
                        FactoryArticleNumber = reader["FactoryArticleNumber"].ToString(),
                        GTIN = reader["GTIN"].ToString(),
                        DescriptionField1 = reader["DescriptionField1"].ToString(),
                        DescriptionField2 = reader["DescriptionField2"].ToString(),
                        MinOrderQuantity = reader["MinOrderQuantity"].ToString(),
                        MinOrderQuantityUnit = reader["MinOrderQuantityUnit"].ToString(),
                        AlternativeItem = reader["AlternativeItem"].ToString(),
                        SparePartsListNumber = reader["SparePartsListNumber"].ToString(),
                        Series = reader["Series"].ToString(),
                        ModelNumber = reader["ModelNumber"].ToString(),
                        Length = reader["Length"].ToString(),
                        Height = reader["Height"].ToString(),
                        Weight = reader["Weight"].ToString(),
                        WeightUnit = reader["WeightUnit"].ToString(),
                        ValueAddedTax = reader["ValueAddedTax"].ToString(),
                        StandardDeliveryTime = reader["StandardDeliveryTime"].ToString(),
                        RecommendedRetailPrice = reader["RecommendedRetailPrice"].ToString(),
                        RecommendedRetailPriceCurrency = reader["RecommendedRetailPriceCurrency"].ToString(),
                        RecommendedRetailPriceBasis = reader["RecommendedRetailPriceBasis"].ToString(),
                        RecommendedRetailPriceQuantityUnit = reader["RecommendedRetailPriceQuantityUnit"].ToString(),
                        PackagingUnit1Type = reader["PackagingUnit1Type"].ToString(),
                        PackagingUnit1Quantity = reader["PackagingUnit1Quantity"].ToString(),
                        PackagingUnit1GTIN = reader["PackagingUnit1GTIN"].ToString(),
                        PackagingUnit1Length = reader["PackagingUnit1Length"].ToString(),
                        PackagingUnit1LengthUnit = reader["PackagingUnit1LengthUnit"].ToString(),
                        PackagingUnit1Width = reader["PackagingUnit1Width"].ToString(),
                        PackagingUnit1WidthUnit = reader["PackagingUnit1WidthUnit"].ToString(),
                        PackagingUnit1Height = reader["PackagingUnit1Height"].ToString(),
                        PackagingUnit1HeightUnit = reader["PackagingUnit1HeightUnit"].ToString(),
                        PackagingUnit1Weight = reader["PackagingUnit1Weight"].ToString(),
                        PackagingUnit1WeightUnit = reader["PackagingUnit1WeightUnit"].ToString(),
                        ContentQuantity = reader["ContentQuantity"].ToString(),
                        ContentUnit = reader["ContentUnit"].ToString(),
                        Document = reader["Document"].ToString(),
                        DocumentType = reader["DocumentType"].ToString(),
                        ImageUsage = reader["ImageUsage"].ToString(),
                        SubstituteIndicator = reader["SubstituteIndicator"].ToString(),
                        DocumentDescription = reader["DocumentDescription"].ToString(),
                        DocumentSortOrder = reader["DocumentSortOrder"].ToString(),
                        Language = reader["Language"].ToString(),
                        DimensionTextLine = reader["DimensionTextLine"].ToString(),
                        ArticleShortDescription = reader["ArticleShortDescription"].ToString(),
                        ArticleDescription = reader["ArticleDescription"].ToString(),
                        MarketingText = reader["MarketingText"].ToString(),
                        AccessoryItem = reader["AccessoryItem"].ToString(),
                        Quantity = reader["Quantity"].ToString(),
                        AssociatedArticle = reader["AssociatedArticle"].ToString(),
                        Crowd = reader["Crowd"].ToString(),
                        ArticleReferenceType = reader["ArticleReferenceType"].ToString(),
                        LineNumber = reader["LineNumber"].ToString(),
                        LineType = reader["LineType"].ToString(),
                        ListNumber = reader["ListNumber"].ToString(),
                        PositionNumber = reader["PositionNumber"].ToString(),
                        PriceGroup = reader["PriceGroup"].ToString(),
                        Text = reader["Text"].ToString()
                    };
                }

                db.con.Close();

                return View(product);
            }
        }


    }
}