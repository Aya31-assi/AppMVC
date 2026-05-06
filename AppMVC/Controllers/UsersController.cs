using AppMVC.Data;
using AppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AppMVC.Controllers
{
    public class UsersController : Controller
    {

        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var product = context.User.ToList();
            return View("Index", product);
        }

        public ViewResult Create()
        {
            return View("Create");
        }

        public ViewResult Store(User user )
        {
            context.User.Add(user);
            context.SaveChanges();
            return View("Create");
        }

    }
}
