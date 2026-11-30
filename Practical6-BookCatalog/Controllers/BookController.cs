using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Practical6_BookCatalog.Models;

namespace Practical6_BookCatalog.Controllers
{
    public class BookController : Controller
    {
        private static readonly List<Book> Books = new List<Book>
        {
            new Book { BookId = 1, Title = "Wings of Fire",       Author = "A.P.J. Abdul Kalam", Genre = "Autobiography", Price = 350m, Stock = 12 },
            new Book { BookId = 2, Title = "The Guide",           Author = "R.K. Narayan",       Genre = "Fiction",       Price = 275m, Stock = 8  },
            new Book { BookId = 3, Title = "Godan",               Author = "Munshi Premchand",   Genre = "Fiction",       Price = 199m, Stock = 15 },
            new Book { BookId = 4, Title = "Discovery of India",  Author = "Jawaharlal Nehru",   Genre = "History",       Price = 450m, Stock = 5  }
        };

        // GET: /Book  or  /Book/Index
        public ActionResult Index()
        {
            return View(Books);
        }

        // GET: /Book/Details/2  (uses the default {controller}/{action}/{id} route)
        public ActionResult Details(int id)
        {
            var book = Books.FirstOrDefault(b => b.BookId == id);
            if (book == null) return HttpNotFound();
            return View(book);
        }
    }
}
