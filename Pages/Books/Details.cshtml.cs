using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Birza_Briana_lab2.Data;
using Birza_Briana_lab2.Models;

namespace Birza_Briana_lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Birza_Briana_lab2.Data.Birza_Briana_lab2Context _context;

        public DetailsModel(Birza_Briana_lab2.Data.Birza_Briana_lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var book = await _context.Book.FirstOrDefaultAsync(m => m.ID == id);

            var book = await _context.Book
        // Include Author (conform structurii tale, deși nu e strict necesar pentru categorii)
        .Include(b => b.Author)
        // Include Publisher (dacă vrei să-l afișezi)
        .Include(b => b.Publisher)

        // 1. Include colecția de legături BookCategory (tabela de mijloc)
        .Include(b => b.BookCategories)

        // 2. Apoi Include Categoria reală pe colecția BookCategories
        .ThenInclude(bc => bc.Category)

        .AsNoTracking() // AsNoTracking este OK pentru pagini de tip Details
        .FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
