using Birza_Briana_lab2.Data;
using Birza_Briana_lab2.Models;
using Birza_Briana_lab2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Birza_Briana_lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Birza_Briana_lab2.Data.Birza_Briana_lab2Context _context;

        public IndexModel(Birza_Briana_lab2.Data.Birza_Briana_lab2Context context)
        {
            _context = context;
        }

        public CategoryIndexData CategoryData { get; set; }
        public IList<Category> Category { get;set; } = default!;

        public int CategoryID 
            { get; set; }

        public async Task OnGetAsync(int? id)
        {
            /* if (_context.Category != null)
             {
                 Category = await _context.Category.ToListAsync();
             }*/
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;

                // aici filtrăm lista Category după ID
                Category = CategoryData.Categories
                    .Where(c => c.ID == id.Value)
                    .ToList();

                // apoi obținem cărțile din categoria selectată
                var category = Category.FirstOrDefault();

                if (category != null)
                {
                    CategoryData.Books = category.BookCategories
                        .Select(bc => bc.Book);
                }
            }
            else
            {
                // dacă nu s-a selectat nicio categorie, afișăm toate
                Category = CategoryData.Categories.ToList();
            }
        
        }
    }
}
