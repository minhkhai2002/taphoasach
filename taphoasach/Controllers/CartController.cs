using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using taphoasach.Models;

namespace taphoasach.Controllers
{
    public class CartController : Controller
    {
        public List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }
        // GET: Cart
        public ActionResult Index()
        {
            return View(GetCart());
        }
        public ActionResult Add(int id)
        {
            BookRepository repo = new BookRepository();
            var book = repo.GetById(id);

            var cart = GetCart();
            var item = cart.Find(x => x.Book.Id == id);

            if (item == null)
            {
                cart.Add(new CartItem { Book = book, Quantity = 1 });
            }
            else
            {
                item.Quantity++;
            }

            return RedirectToAction("Index");
        }

        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.Book.Id == id);

            return RedirectToAction("Index");
        }
    }
}