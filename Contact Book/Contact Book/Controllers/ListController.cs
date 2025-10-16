using Contact_Book.Models;
using System.Linq;
using System.Web.Mvc;

namespace Contact_Book.Controllers
{
    public class ListController : Controller
    {
        PersonsContext db = new PersonsContext();
        // GET: List
        public ActionResult Index()
        {
            return View(db.Persons.ToList());
        }
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Persons persons = db.Persons.Find(id);
            if (persons == null)
                return HttpNotFound();
            return View(persons);
        }
        [HttpPost]
        public ActionResult Edit(int? id, Persons persons)
        {
            if (ModelState.IsValid)
            {
                db.Entry(persons).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(persons);
        }
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Persons persons = db.Persons.Find(id);
            if (persons == null)
                return HttpNotFound();
            return View(persons);
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Persons persons = db.Persons.Find(id);
            if (persons == null)
                return HttpNotFound();
            db.Entry(persons).State = System.Data.Entity.EntityState.Deleted;
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}