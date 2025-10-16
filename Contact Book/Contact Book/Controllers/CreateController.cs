using Contact_Book.Models;
using System.Web.Mvc;

namespace Contact_Book.Controllers
{
    public class CreateController : Controller
    {
        PersonsContext db = new PersonsContext();
        // GET: Create
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(Persons persons)
        {
            if (ModelState.IsValid)
            {
                db.Persons.Add(persons);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}