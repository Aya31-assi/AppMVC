using AppMVC.Data;
using AppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AppMVC.Controllers
{
    public class UsersController : Controller
    {

        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var product = context.User.ToList();
            return View("Index", product);
        }

        public IActionResult Create()
        {
            return View("Create", new User());
        }

        public IActionResult Store(User user )
        {

            if (ModelState.IsValid)
            {
                context.User.Add(user);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create",user);
        }

        public IActionResult Details(int id)
        {
            var user=context.User.Find(id);
            return View("Details", user);
        }

        public IActionResult Delete(int id)
        {
            context.User.Remove(context.User.Find(id));
            context.SaveChanges();
            return RedirectToAction ("Index");
        }

        public IActionResult Edit(int id)
        {
            var user = context.User.Find(id);
            return View("Edit",user);
        }

        public IActionResult Update(User user)
        {
            context.User.Update(user);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
