namespace NeGiysem.Models
{
    //M-to-M olduğu için
    public class ClothingWardrobe
    {
        public int ClothingId { get; set; }

        public Clothing? Clothing { get; set; }

        public int WardrobeId { get; set; }

        public Wardrobe? Wardrobe { get; set; }
    }
}