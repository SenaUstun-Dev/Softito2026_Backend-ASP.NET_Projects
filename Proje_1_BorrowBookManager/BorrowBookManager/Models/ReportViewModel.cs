using System;
using System.Collections.Generic;

namespace BorrowBookManager.Models
{
    // Basit isim-sayı ikilileri için (Top Yazarlar, Ülkeler vb.)
    public class StatPair
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    // Detaylı geciken kitaplar listesi için
    public class OverdueLoanItem
    {
        public string BorrowerName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public int DaysElapsed { get; set; }
    }

    // Son hareketler için
    public class RecentActivityItem
    {
        public string BorrowerName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
    }

    public class ReportViewModel
    {
        // --- TEKİL DEĞERLER (SCALAR STATS) ---
        public int TotalBooks { get; set; }                  // 1. Toplam Kitap
        public int TotalAuthors { get; set; }                // 2. Toplam Yazar
        public int TotalActiveLoans { get; set; }            // 3. Toplam Ödünç Verilen
        public double AverageBooksPerAuthor { get; set; }    // 4. Yazar Başına Düşen Ort. Kitap

        // --- LİSTELER VE ANALİZLER (COMPLEX STATS) ---
        public List<StatPair> TopAuthors { get; set; } = new();             // 5. En Çok Kitabı Olan İlk 3 Yazar
        public List<OverdueLoanItem> OverdueLoans { get; set; } = new();    // 6. 10 Günden Uzun Süredir Getirilmeyenler
        public List<StatPair> TopBorrowedBooks { get; set; } = new();       // 7. En Çok Ödünç Alınan Kitaplar
        public List<StatPair> CountryDistribution { get; set; } = new();    // 8. Yazarların Ülke Dağılımı
        public List<RecentActivityItem> RecentLoans { get; set; } = new();  // 9. Son Ödünç Alınan 5 Kitap
        public string MostActiveBorrower { get; set; } = "None";            // 10. En Çok Kitap Ödünç Alan Kişi
    }
}