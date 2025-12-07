using Kolumban_Brigitta_Lab2.Data;
using Kolumban_Brigitta_Lab2.Models;
using Kolumban_Brigitta_Lab2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Nume_Pren_Lab2.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kolumban_Brigitta_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Kolumban_Brigitta_Lab2.Data.Kolumban_Brigitta_Lab2Context _context;

        public IndexModel(Kolumban_Brigitta_Lab2.Data.Kolumban_Brigitta_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;

        public CategoriesIndexData CategoriesData { get; set; }
        public int CategoryID { get; set; }
        public int PublisherID { get; set; }
        public int BookID { get; set; }
        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoriesData = new CategoriesIndexData();

            CategoriesData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Authors)
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Publisher)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;

                var category = CategoriesData.Categories
                    .Where(c => c.ID == id.Value)
                    .Single();

                CategoriesData.Books = category.BookCategories
                    .Select(bc => bc.Book)
                    .ToList();
            }
        }

    }
}
