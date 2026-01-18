using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace TRATOBIS.Models
{
    public class Products
    {
        public string ProductDetail_id { get; set; }
        public string Manufacturer { get; set; }             // Hersteller
        public string FactoryArticleNumber { get; set; }     // Werksartikelnummer
        public string ProductPrice { get; set; }     // Werksartikelnummer
        public string Document { get; set; }                 // Dokument
        public string ImageUsage { get; set; }               // Bild_Verwendung
        public string DocumentDescription { get; set; }      // Dokument_Bezeichnung
        public string PrimaryChange { get; set; }            // Primäre Änderung
        public string ShortDescription { get; set; }         // Kurzbeschreibung
        public string CurrentArticleDeleted { get; set; }    // Aktueller Artikel gelöscht
        public string ProductName { get; set; }    // Aktueller Artikel gelöscht

        public string DescriptionField1 { get; set; }

        public string DescriptionField2 { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DiscontinuationDate { get; set; }   // Auslaufdatum des aktuellen Artikels
        public HttpPostedFileBase ImageFile { get; set; }
        public string ProductImgpath { get; set; }

        public int Cart_id { get; set; }
        public int WishList_id { get; set; }

        public int Qty { get; set; }
        public string Status { get; set; }

        public string ArticleEndDate { get; set; }
        public string Date { get; set; }

        [DisplayName("Hersteller")]
        public string Hersteller { get; set; }

        [DisplayName("Werksartikelnummer")]
        public string Werksartikelnummer { get; set; }

        [DisplayName("Dokument")]
        public string Dokument { get; set; }

        [DisplayName("Bild_Verwendung")]
        public string Bild_Verwendung { get; set; }

        [DisplayName("Dokument_Bezeichnung")]
        public string Dokument_Bezeichnung { get; set; }

        [DisplayName("Artikelnummer")]
        public string Artikelnummer { get; set; }

        [DisplayName("Kurzbeschreibung")]
        public string Kurzbeschreibung { get; set; }

        // "Auslaufdatum des aktuellen Artikels"
        [DisplayName("Auslaufdatum des aktuellen Artikels")]
        public string Auslaufdatum_des_aktuellen_Artikels { get; set; }

        // "Primäre Änderung"
        [DisplayName("Primäre Änderung")]
        public string Primaere_Aenderung { get; set; }

        // "Aktueller Artikel läuft aus"
        [DisplayName("Aktueller Artikel läuft aus")]
        public string Aktueller_Artikel_laeuft_aus { get; set; }

        [DisplayName(" Vorheriger_Artikel_gelÃ¶scht")]
        public string Vorheriger_Artikel_gela { get; set; }


    }
}