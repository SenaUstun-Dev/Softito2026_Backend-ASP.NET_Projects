using System.Collections.Generic;

namespace Dapper_MagicShop.Models
{
    public class Teacher : Witch
    {
        public Teacher()
        {
            Role = "Teacher";
        }

        // Öğretmenin sorumlu olduğu stüdyo (Eğer usta ise)
        public Atelier ManagedAtelier { get; set; }

        // Öğretmenin keşfettiği büyüler
        public List<Spell> DiscoveredSpells { get; set; } = new List<Spell>();
    }
}