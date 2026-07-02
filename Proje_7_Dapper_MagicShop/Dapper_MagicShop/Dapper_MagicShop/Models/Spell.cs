using Dapper_MagicShop.Models;
using System;

namespace Dapper_MagicShop.Models
{
    public class Spell
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BaseElement { get; set; } // Water, Fire, Wind vb.
        public string Description { get; set; }
        public int? DiscovererId { get; set; }
        public DateTime CreatedAt { get; set; }

        // --- BÜYÜ MODİFİKATÖRLERİ (Edit Menüsünden Değiştirilecek Alanlar) ---

        public InkIntensity Intensity { get; set; } = InkIntensity.Standard; // Enum modifier
        public DrawingStyle Style { get; set; } = DrawingStyle.StrictCircle;   // Enum modifier

        public bool IsForbidden { get; set; } // True ise yasaklı büyü (Giriş kısıtlaması vb. için kullanılabilir)
        public bool DoubleRuned { get; set; }   // True ise büyü menzili ve hasarı katlanır
        public bool RequiresChanting { get; set; } // True ise kullanımı daha yavaş/zor olur

        // --- İlişkiler ---
        public string? DiscovererName { get; set; }
        public Teacher? Discoverer { get; set; }
    }
}