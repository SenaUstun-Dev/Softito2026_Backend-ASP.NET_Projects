using Dapper;
using Dapper_MagicShop.Context;
using Dapper_MagicShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Dapper_MagicShop.Controllers
{
    [Authorize]
    public class AtelierController : Controller
    {
        private readonly MagicShopDbContext _context;

        public AtelierController(MagicShopDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. ATÖLYELERİ LİSTELE (/Atelier/Index)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Atölyeleri ve usta öğreticilerini listeler
            // Atelier modeline 'public string MasterWitchName { get; set; }' ekleyerek ismi yakalayabilirsin
            var ateliers = await _context.ListelemeAsync<Atelier>("sp_GetAllAteliers");
            return View(ateliers);
        }

        // AtelierController.cs içine eklenecek yeni alanlar:

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Atölye oluştururken usta öğretici seçebilmek için öğretmenleri listeliyoruz
            ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Atelier model)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Name", model.Name);
            parameters.Add("@Location", model.Location);
            parameters.Add("@MasterWitchId", model.MasterWitchId);

            await _context.ExecuteReturnAsync("sp_AddAtelier", parameters);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> AssignMaster(int id)
        {
            // Atölye bilgilerini ve öğretmen listesini arayüze gönderir
            ViewBag.AtelierId = id;
            ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignMaster(int atelierId, int masterWitchId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@AtelierId", atelierId);
            parameters.Add("@MasterWitchId", masterWitchId);

            await _context.ExecuteReturnAsync("sp_AssignMasterWitch", parameters);
            return RedirectToAction(nameof(Index));
        }
    }
}