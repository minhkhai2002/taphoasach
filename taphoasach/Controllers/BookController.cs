using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using taphoasach.Models;

namespace taphoasach.Controllers
{
    public class BookController : Controller
    {
        // GET: Book
        public ActionResult Index(string search)
        {
            BookRepository repo = new BookRepository();

            if (!string.IsNullOrEmpty(search))
            {
                var result = repo.Search(search);
                return View(result);
            }

            return View(repo.GetAllBooks());
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(book b)
        {
            if (b.ImageFile != null)
            {
                string fileName = System.IO.Path.GetFileName(b.ImageFile.FileName);
                string path = Server.MapPath("~/Images/" + fileName);

                b.ImageFile.SaveAs(path);
                b.ImageUrl = "/Images/" + fileName;
            }

            BookRepository repo = new BookRepository();
            repo.Insert(b);

            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            BookRepository repo = new BookRepository();
            var book = repo.GetById(id);

            return View(book);
        }

        [HttpPost]
        public ActionResult Edit(book b)
        {
            BookRepository repo = new BookRepository();
            repo.Update(b);

            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            BookRepository repo = new BookRepository();
            var book = repo.GetById(id);

            return View(book);
        }
        [HttpPost]
        public ActionResult DeleteConfirmed(int id)
        {
            BookRepository repo = new BookRepository();
            repo.Delete(id);

            return RedirectToAction("Index");
        }
    }
}