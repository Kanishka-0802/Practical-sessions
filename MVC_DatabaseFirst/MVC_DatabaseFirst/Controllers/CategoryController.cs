using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_DatabaseFirst.Models;

namespace MVC_DatabaseFirst.Controllers
{
    public class CategoryController : Controller
    {
        // Database context
        NorthwindEntities db = new NorthwindEntities();

        // 1. Index - List all categories
        public ActionResult Index()
        {
            List<Category> catlist = db.Categories.ToList();
            return View(catlist); // View expects @model List<Category>
        }

        // 2. GetCategoryDetails - another way to list categories
        public ActionResult GetCategoryDetails()
        {
            List<Category> catlist = db.Categories.ToList();
            return View(catlist); // View expects @model List<Category>
        }

        // 3. Create - Add new category
        [HttpGet]
        public ActionResult Create()
        {
            return View(); // View expects @model Category
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }

        // 4. Delete - Confirm delete
        [HttpGet]
        public ActionResult Delete(int id)
        {
            Category c = db.Categories.Find(id);
            if (c == null)
            {
                return HttpNotFound();
            }
            return View(c); // View expects @model Category
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Category cat = db.Categories.Find(id);
            if (cat != null)
            {
                db.Categories.Remove(cat);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // 5. Details - Show category details
        public ActionResult Details(int id)
        {
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category); // View expects @model Category
        }

        // 6. Edit - Update category
        [HttpGet]
        public ActionResult Edit(int id)
        {
            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category); // View expects @model Category
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Category cat)
        {
            if (ModelState.IsValid)
            {
                Category c = db.Categories.Find(cat.CategoryID);
                if (c != null)
                {
                    c.CategoryName = cat.CategoryName;
                    c.Description = cat.Description;
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            return View(cat);
        }

        // 7. GetCategoryByName - Sort categories by name
        public ActionResult GetCategoryByName()
        {
            List<Category> sortedcatlist = db.Categories
                                             .OrderBy(c => c.CategoryName)
                                             .ToList();
            return View(sortedcatlist); // View expects @model List<Category>
        }
    }
}
