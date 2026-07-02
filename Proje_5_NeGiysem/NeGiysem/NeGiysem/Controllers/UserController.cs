using Microsoft.AspNetCore.Mvc;
using NeGiysem.Data;
using NeGiysem.Models;

namespace NeGiysem.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult UserList()
        {
            var users = _context.Users.ToList();

            return Json(users);
        }

        [HttpPost]
        public JsonResult AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return Json(true);
        }

        public JsonResult Edit(int id)
        {
            var user = _context.Users.Find(id);

            return Json(user);
        }

        [HttpPost]
        public JsonResult Update(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();

            return Json(true);
        }

        public JsonResult Delete(int id)
        {
            var user = _context.Users.Find(id);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }

            return Json(true);
        }
    }
}