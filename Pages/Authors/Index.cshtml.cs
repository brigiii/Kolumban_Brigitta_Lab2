using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Kolumban_Brigitta_Lab2.Data;
using Kolumban_Brigitta_Lab2.Models;

namespace Kolumban_Brigitta_Lab2.Pages.Author
{
    public class IndexModel : PageModel
    {
        private readonly Kolumban_Brigitta_Lab2.Data.Kolumban_Brigitta_Lab2Context _context;

        public IndexModel(Kolumban_Brigitta_Lab2.Data.Kolumban_Brigitta_Lab2Context context)
        {
            _context = context;
        }

        public IList<Kolumban_Brigitta_Lab2.Models.Author> Authors { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Authors = await _context.Set<Kolumban_Brigitta_Lab2.Models.Author>().ToListAsync();
        }
    }
}
