using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Birza_Briana_lab2.Data;
using Birza_Briana_lab2.Models;

namespace Birza_Briana_lab2.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly Birza_Briana_lab2.Data.Birza_Briana_lab2Context _context;

        public EditModel(Birza_Briana_lab2.Data.Birza_Briana_lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;
        public SelectList AuthorIDSL { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book =  await _context.Book.FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            Book = book;
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID",
"PublisherName");

            var authors = await _context.Author
        .Select(a => new {
            ID = a.ID,
            FullName = a.LastName + " " + a.FirstName
        })
        .ToListAsync();

            // Asigură-te că folosești "AuthorID" (cheia străină) din clasa Book.
            AuthorIDSL = new SelectList(authors, "ID", "FullName", Book.AuthorID);

            
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(Book.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.ID == id);
        }
    }
}
