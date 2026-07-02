using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StreamGamePlatform.Data.Repository.IRepository;
using StreamGamePlatform.Model;
using StreamGamePlatform.Model.ViewModels;

namespace StreamGamePlatform.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class GameController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hostEnvironment;

        public GameController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index(string? searchTerm)
        {
            var gameList = _unitOfWork.Game.GetAll(includeProperties: "Category");

            if (!string.IsNullOrEmpty(searchTerm))
            {
                gameList = gameList.Where(g => g.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                ViewBag.SearchTerm = searchTerm;
            }

            return View(gameList);
        }

        public IActionResult Crup(int? id = 0)
        {
            GameVM gameVM = new()
            {
                Game = new(),
                CategoryList = _unitOfWork.Category.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
            };

            if (id == null || id <= 0)
            {
                return View(gameVM);
            }

            gameVM.Game = _unitOfWork.Game.GetFirstOrDefault(x => x.Id == id);
            if (gameVM.Game == null)
            {
                return NotFound();
            }
            return View(gameVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crup(GameVM gameVM, IFormFile? file)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;

            if (file != null)
            {
                string fileName = Guid.NewGuid().ToString();
                var uploadRoot = Path.Combine(wwwRootPath, @"img/games");
                var extension = Path.GetExtension(file.FileName);

                // Klasör yoksa oluştur
                if (!Directory.Exists(uploadRoot))
                {
                    Directory.CreateDirectory(uploadRoot);
                }

                // Güncelleme sırasında eski dosyayı sil
                if (gameVM.Game.HeaderImage != null)
                {
                    var oldPicPath = Path.Combine(wwwRootPath, gameVM.Game.HeaderImage.TrimStart('/'));

                    if (System.IO.File.Exists(oldPicPath))
                    {
                        System.IO.File.Delete(oldPicPath);
                    }
                }

                using (var fileStream = new FileStream(Path.Combine(uploadRoot, fileName + extension), FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                gameVM.Game.HeaderImage = @"/img/games/" + fileName + extension;
            }

            if (gameVM.Game.Id <= 0)
            {
                _unitOfWork.Game.Add(gameVM.Game);
                TempData["success"] = "Oyun başarıyla eklendi.";
            }
            else
            {
                _unitOfWork.Game.Update(gameVM.Game);
                TempData["success"] = "Oyun başarıyla güncellendi.";
            }
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var game = _unitOfWork.Game.GetFirstOrDefault(x => x.Id == id);
            if (game == null)
            {
                return NotFound();
            }

            // Resmi diskten sil
            if (game.HeaderImage != null)
            {
                var picPath = Path.Combine(_hostEnvironment.WebRootPath, game.HeaderImage.TrimStart('/'));
                if (System.IO.File.Exists(picPath))
                {
                    System.IO.File.Delete(picPath);
                }
            }

            _unitOfWork.Game.Remove(game);
            _unitOfWork.Save();
            TempData["success"] = "Oyun başarıyla silindi.";
            return RedirectToAction("Index");
        }
    }
}
