using Finalproject.Context;
using Finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Finalproject.Controllers
{
    public class CategoryController:Controller

    {
        MyContext db = new MyContext();
        [HttpGet]
        public IActionResult Index()
        {
            var Category = db.Categories.ToList();
            return View(Category);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var category = db.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return RedirectToAction("Index");
            }
            return View(category);
        }

        [HttpGet]
        public IActionResult Create()
        {
           
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]  
        public IActionResult Create(Category category)
        {
            ModelState.Remove("Products");

            if (category != null && ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(category);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
          
            var category = db.Categories.FirstOrDefault(c => c.CategoryId == id);

            if (category == null)
            {
                
                return RedirectToAction("Index");
            }

            return View(category);
        }

    
        [HttpPost]
       [ ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            
            ModelState.Remove("Products");

            if (category != null && ModelState.IsValid)
            {
                
                db.Categories.Update(category);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

           
            return View(category);
        }
    

        public IActionResult Delete(int id)
        {
            var CategoryToDelete = db.Categories.Find(id);
            if (CategoryToDelete == null)
            {
                return RedirectToAction("Index");
            }

            db.Categories.Remove(CategoryToDelete);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

