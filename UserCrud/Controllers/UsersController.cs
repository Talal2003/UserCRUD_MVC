using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserCrud.Data;
using UserCrud.Models;

namespace UserCrud.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var users = context.Users.ToList();
            return View("Index", users);
        }
        public IActionResult Create()
        {
            return View("Create");
        }
        public IActionResult Store(User request)
        {
            if(ModelState.IsValid)
            {
                context.Users.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create");
        }
        public IActionResult Edit(int id)
        {
            var user = context.Users.Find(id);
            return View("Edit", user);
        }
        public IActionResult Update(User request)
        {
            if (ModelState.IsValid)
            {
                context.Users.Update(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit");
        }
        public IActionResult Details (int id)
        {
            var user = context.Users.Find(id);
            return View("Details", user);
        }
        public IActionResult Delete(int id)
        {
            var user = context.Users.Find(id);
            context.Users.Remove(user);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
