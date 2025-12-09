using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using MVC2.Data;
using MVC2.Models;

namespace MVC2.Controllers
{
    public class UniversityCampusesController : Controller
    {
        private MVCContext db = new MVCContext();

        // GET: UniversityCampuses
        // GET: UniversityCampuses
        public ActionResult Index()
        {
            // 包含学生数据以显示数量
            var campuses = db.UniversityCampuses.Include(c => c.Students).ToList();
            return View(campuses);
        }

        // GET: UniversityCampuses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            // 包含学生数据
            UniversityCampus universityCampus = db.UniversityCampuses
                .Include(c => c.Students)
                .FirstOrDefault(c => c.ID == id);
            if (universityCampus == null)
            {
                return HttpNotFound();
            }
            return View(universityCampus);
        }

        // GET: UniversityCampuses/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UniversityCampuses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name")] UniversityCampus universityCampus)
        {
            if (ModelState.IsValid)
            {
                db.UniversityCampuses.Add(universityCampus);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(universityCampus);
        }

        // GET: UniversityCampuses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UniversityCampus universityCampus = db.UniversityCampuses.Find(id);
            if (universityCampus == null)
            {
                return HttpNotFound();
            }
            return View(universityCampus);
        }

        // POST: UniversityCampuses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name")] UniversityCampus universityCampus)
        {
            if (ModelState.IsValid)
            {
                db.Entry(universityCampus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(universityCampus);
        }

        // GET: UniversityCampuses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UniversityCampus universityCampus = db.UniversityCampuses.Find(id);
            if (universityCampus == null)
            {
                return HttpNotFound();
            }
            return View(universityCampus);
        }

        // POST: UniversityCampuses/Delete/5
        // POST: UniversityCampuses/Delete/5
        // POST: UniversityCampuses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            UniversityCampus universityCampus = db.UniversityCampuses.Find(id);

            // 安全地处理外键关系
            if (universityCampus != null && universityCampus.Students != null)
            {
                // 使用 ToList() 来避免在迭代时修改集合的问题
                var students = universityCampus.Students.ToList();
                foreach (var student in students)
                {
                    student.CampusID = null;
                }
            }

            if (universityCampus != null)
            {
                db.UniversityCampuses.Remove(universityCampus);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}