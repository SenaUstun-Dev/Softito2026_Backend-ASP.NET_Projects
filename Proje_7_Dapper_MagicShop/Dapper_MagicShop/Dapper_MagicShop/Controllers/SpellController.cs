using Dapper;
using Dapper_MagicShop.Context;
using Dapper_MagicShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Dapper_MagicShop.Controllers
{
    [Authorize] // Sadece giriş yapmış olan cadılar büyü menüsüne erişebilir
    public class SpellController : Controller
    {
        private readonly MagicShopDbContext _context;

        public SpellController(MagicShopDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. BÜYÜLERİ LİSTELEME (Index)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // sp_GetAllSpells prosedürünü çağırarak tüm büyüleri öğretmen adlarıyla çeker
            var spells = await _context.ListelemeAsync<Spell>("sp_GetAllSpells");
            return View(spells);
        }

        // ==========================================
        // 2. YENİ BÜYÜ KEŞFETME (Create)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View(new Spell());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Spell model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
                return View(model);
            }

            var currentWitchId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int discovererId = model.DiscovererId ?? Convert.ToInt32(currentWitchId);

            var parameters = new DynamicParameters();
            parameters.Add("@Id", 0); // Yeni kayıt olduğu için 0 veriyoruz
            parameters.Add("@Name", model.Name);
            parameters.Add("@BaseElement", model.BaseElement);
            parameters.Add("@Description", model.Description);
            parameters.Add("@DiscovererId", discovererId);
            parameters.Add("@Intensity", (int)model.Intensity);
            parameters.Add("@Style", (int)model.Style);
            parameters.Add("@IsForbidden", model.IsForbidden);
            parameters.Add("@DoubleRuned", model.DoubleRuned);
            parameters.Add("@RequiresChanting", model.RequiresChanting);

            await _context.ExecuteReturnAsync("sp_AddOrUpdateSpell", parameters);
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 3. BÜYÜ MODİFİKASYON MENÜSÜ (Edit)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            var spellList = await _context.ListelemeAsync<Spell>("sp_GetSpellById", parameters);
            var spell = spellList.FirstOrDefault();

            if (spell == null)
            {
                return NotFound();
            }

            ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
            return View(spell);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Spell model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teachers = await _context.ListelemeAsync<Teacher>("sp_GetAllTeachers");
                return View(model);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@Id", model.Id);
            parameters.Add("@Name", model.Name);
            parameters.Add("@BaseElement", model.BaseElement);
            parameters.Add("@Description", model.Description);
            parameters.Add("@DiscovererId", model.DiscovererId); // Formdan gelen yeni veya mevcut kaşif ID'si
            parameters.Add("@Intensity", (int)model.Intensity);
            parameters.Add("@Style", (int)model.Style);
            parameters.Add("@IsForbidden", model.IsForbidden);
            parameters.Add("@DoubleRuned", model.DoubleRuned);
            parameters.Add("@RequiresChanting", model.RequiresChanting);

            // sp_AddOrUpdateSpell içindeki UPDATE bloğunu tetikler
            await _context.ExecuteReturnAsync("sp_AddOrUpdateSpell", parameters);
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. BÜYÜ SİLME (Delete)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            await _context.ExecuteReturnAsync("sp_DeleteSpell", parameters);
            return RedirectToAction(nameof(Index));
        }
    }
}