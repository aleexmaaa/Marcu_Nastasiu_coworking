using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Marcu_Nastasiu_Coworking.Data;
using Marcu_Nastasiu_Coworking.Models;

namespace Marcu_Nastasiu_Coworking.Pages.Spaces
{
    public class DeleteModel : PageModel
    {
        private readonly Marcu_Nastasiu_Coworking.Data.ApplicationDbContext _context;

        public DeleteModel(Marcu_Nastasiu_Coworking.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Space Space { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var space = await _context.Spaces.FirstOrDefaultAsync(m => m.SpaceId == id);

            if (space == null)
            {
                return NotFound();
            }
            else
            {
                Space = space;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var space = await _context.Spaces.FindAsync(id);
            if (space != null)
            {
                Space = space;
                _context.Spaces.Remove(Space);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
