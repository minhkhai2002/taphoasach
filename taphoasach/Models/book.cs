using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace taphoasach.Models
{
    public class book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
    }
}