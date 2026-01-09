using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Marcu_Nastasiu_Coworking.Data;
using Marcu_Nastasiu_Coworking.Models;


namespace Marcu_Nastasiu_Coworking.Pages.Members
{
    public class CreateModel : PageModel
    {
        private readonly Marcu_Nastasiu_Coworking.Data.ApplicationDbContext _context;

        public CreateModel(Marcu_Nastasiu_Coworking.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Member Member { get; set; } = default!;

        [BindProperty]
        public string[] DeptSelections { get; set; } = Array.Empty<string>();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Department dept = Department.None;

            foreach (var s in DeptSelections)
            {
                if (Enum.TryParse<Department>(s, out var val))
                    dept |= val;
            }

            Member.Department = dept;

            _context.Members.Add(Member);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

    }
}
