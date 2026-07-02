namespace NeGiysem.Models.Dtos
{
    public class ClothingUploadDto
    {
        public int? ClothingId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }
        public string Length { get; set; }
        public int UserId { get; set; }
        public List<int> WardrobeIds { get; set; }
        public string ImagePath { get; set; }
        public IFormFile ImageFile { get; set; } // Bilgisayardan gelen dosyayı tutan asıl nesne
    }
}
