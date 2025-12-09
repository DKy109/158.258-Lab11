using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using MVC2.Data;
using MVC2.Models;
using MVC2.ViewModels;
using PagedList;

namespace MVC2.Controllers
{
    public class StudentsController : Controller
    {
        private MVCContext db = new MVCContext();

        // GET: Students
        // GET: Students
        // GET: Students (ViewModel version)
        // GET: Students (ViewModel version with sorting and paging)
        public ActionResult Index(string campus, string search, string sortBy, int? page)
        {
            StudentIndexViewModel viewModel = new StudentIndexViewModel();

            var students = db.Students.Include(s => s.Campus);

            // 搜索功能
            if (!String.IsNullOrEmpty(search))
            {
                search = search.Trim();
                students = students.Where(s => s.Name.Contains(search) ||
                                               s.Address.Contains(search) ||
                                               (s.Campus != null && s.Campus.Name.Contains(search)));
                viewModel.Search = search;
            }

            // 校区分组统计
            viewModel.CampusesWithCount = from matchingStudents in students
                                          where matchingStudents.CampusID != null
                                          group matchingStudents by matchingStudents.Campus.Name into campusGroup
                                          select new CampusWithCount()
                                          {
                                              CampusName = campusGroup.Key,
                                              StudentCount = campusGroup.Count()
                                          };

            // 校区过滤
            if (!String.IsNullOrEmpty(campus) && campus != "All")
            {
                students = students.Where(s => s.Campus.Name == campus);
                viewModel.Campus = campus;
            }

            // 排序功能
            switch (sortBy)
            {
                case "name_desc":
                    students = students.OrderByDescending(s => s.Name);
                    break;
                case "address":
                    students = students.OrderBy(s => s.Address);
                    break;
                case "address_desc":
                    students = students.OrderByDescending(s => s.Address);
                    break;
                case "campus":
                    students = students.OrderBy(s => s.Campus.Name);
                    break;
                case "campus_desc":
                    students = students.OrderByDescending(s => s.Campus.Name);
                    break;
                default:
                    students = students.OrderBy(s => s.Name);
                    break;
            }

            viewModel.Sorts = new Dictionary<string, string>
    {
        {"Name A-Z", "name"},
        {"Name Z-A", "name_desc"},
        {"Address A-Z", "address"},
        {"Address Z-A", "address_desc"},
        {"Campus A-Z", "campus"},
        {"Campus Z-A", "campus_desc"}
    };

            viewModel.SortBy = sortBy;

            // 分页功能 - 每页显示5个学生
            const int PageItems = 5;
            int currentPage = (page ?? 1);
            viewModel.Students = students.ToPagedList(currentPage, PageItems);

            return View(viewModel);
        }

        // GET: Students with ViewBag filtering
        public ActionResult IndexWithViewBag(string campus, string search)
        {
            var students = db.Students.Include(s => s.Campus);

            // 搜索功能 - 增强版本
            if (!String.IsNullOrEmpty(search))
            {
                search = search.Trim();
                students = students.Where(s => s.Name.Contains(search) ||
                                               s.Address.Contains(search) ||
                                               (s.Campus != null && s.Campus.Name.Contains(search)));
                ViewBag.Search = search;
            }

            // 校园过滤
            if (!String.IsNullOrEmpty(campus) && campus != "All")
            {
                students = students.Where(s => s.Campus.Name == campus);
                ViewBag.CurrentCampus = campus;
            }

            // 使用 ViewBag 进行校园过滤
            var allCampuses = db.UniversityCampuses.OrderBy(c => c.Name).Select(c => c.Name).ToList();
            ViewBag.CampusList = new SelectList(allCampuses);

            return View(students.OrderBy(s => s.Name).ToList());
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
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