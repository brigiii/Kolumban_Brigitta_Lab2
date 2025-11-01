using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Kolumban_Brigitta_Lab2.Data;
using Kolumban_Brigitta_Lab2.Models;

namespace Kolumban_Brigitta_Lab2.Pages.Author
{
    public class CreateModel : PageModel
    {
        private readonly Kolumban_Brigitta_Lab2.Data.Kolumban_Brigitta_Lab2Context _context;

        public CreateModel(Kolumban_Brigitta_Lab2.Data.Kolumban_Brigitta_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["AuthorsID"] = new SelectList(
            _context.Authors
            .Select(a => new
                 {
                    a.ID,
                    FullName = a.FirstName + " " + a.LastName
                 }), "ID", "FullName");
            return Page();
        }

        [BindProperty]
        public Kolumban_Brigitta_Lab2.Models.Author Authors { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Authors.Add(Authors);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
