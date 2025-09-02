using Microsoft.AspNetCore.Mvc;
using SadiWeb.Data;
using SadiWeb.Models;

namespace SadiWeb.Controllers
{
    public class CategoryController : Controller
    {
        //declares a private field to hold the database context.
        private readonly ApplicationDbContext _db;

        //The constructor takes an ApplicationDbContext db as a parameter. and we are assign that to local var
        public CategoryController(ApplicationDbContext db) 
        {
            _db = db; 
        } //constructor  //add using model
        public IActionResult Index()
        {
            //retrieve list of category using entity framework core, we can access all db sets like: categories

            List<Category> objCategoryList = _db.Categories.ToList();

            //passing obj to the view
            return View(objCategoryList);
        }
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(Category obj)
        {
            //custom validation
            if(obj.Name == obj.DisplayOrder.ToString())
            {
                ModelState.AddModelError("name", "The Display Order can not exactly match the name.");
            }
            //check model state "Category obj" is it valid? that means it will go to category model and examine all the validation

            if (ModelState.IsValid)
            {
                //keeps track of changes that have to add in db
                _db.Categories.Add(obj);

                //go to db and add category obj to the category table
                _db.SaveChanges();

                //add temData for notification 
                TempData["success"] = "Category created successfully";

                //redirect to list of categories 
                return RedirectToAction("Index");
            }
            //if not valid then stay in the same page 
            return View();

        }
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            //retrieve category obj from db by it's id in 3 ways:
            Category? categoryFromDb = _db.Categories.Find(id);
            //Category? categoryFromDb1 = _db.Categories.FirstOrDefault(u => u.Id == id);
            //Category? categoryFromDb2 = _db.Categories.Where(u=>u.Id==id).FirstOrDefault();

            if(categoryFromDb == null)
            {
                return NotFound();
            }

            return View(categoryFromDb);
        }
        [HttpPost]
        public IActionResult Edit(Category obj)
        {

            //check model state "Category obj" is it valid? that means it will go to category model and examine all the validation

            if (ModelState.IsValid)
            {
                //keeps track of changes that have to update in db
                _db.Categories.Update(obj);

                //go to db and edit category obj in the category table
                _db.SaveChanges();

                //add temData for notification 
                TempData["success"] = "Category update successfully";

                //redirect to list of categories 
                return RedirectToAction("Index");
            }
            //if not valid then stay in the same page 
            return View();

        }
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            //retrieve category obj from db by it's id in 3 ways:
            Category? categoryFromDb = _db.Categories.Find(id);
            //Category? categoryFromDb1 = _db.Categories.FirstOrDefault(u => u.Id == id);
            //Category? categoryFromDb2 = _db.Categories.Where(u=>u.Id==id).FirstOrDefault();

            if (categoryFromDb == null)
            {
                return NotFound();
            }

            return View(categoryFromDb);
        }
        //We can't use same name as parameters are also same.
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            //retrieve category obj from db
            Category? obj = _db.Categories.Find(id);

            
            if(obj == null)
            {
                return NotFound();
            }

            //keeps track of changes that have to delete in db
            _db.Categories.Remove(obj);

            //got to db and delete category obj from the category table
            _db.SaveChanges();

            //add temData for notification 
            TempData["success"] = "Category deleted successfully";

            //Redirect to the list page.
            return RedirectToAction("Index");

        }
    }
}
