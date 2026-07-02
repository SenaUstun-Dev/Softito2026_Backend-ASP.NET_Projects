using Microsoft.AspNetCore.Mvc.Rendering;

namespace StreamGamePlatform.Model.ViewModels
{
    public class GameVM
    {
        public Game Game { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }
    }
}
