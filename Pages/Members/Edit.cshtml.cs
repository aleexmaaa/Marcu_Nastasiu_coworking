using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Marcu_Nastasiu_Coworking.Data;
using Marcu_Nastasiu_Coworking.Models;

namespace Marcu_Nastasiu_Coworking.Pages.Members
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Member Member { get; set; } = default!;

        // checkbox selections
        [BindProperty]
        public string[] DeptSelections { get; set; } = Array.Empty<string>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _context.Members.FirstOrDefaultAsync(m => m.MemberId == id);
            if (member == null)
                return NotFound();

            Member = member;

            // pre-check based on existing flags
            DeptSelections = Enum.GetValues<Department>()
                .Where(d => d != Department.None && Member.Department.HasFlag(d))
                .Select(d => d.ToString())
                .ToArray();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // rebuild flags from checkboxes
            Department dept = Department.None;
            foreach (var s in DeptSelections)
            {
                if (Enum.TryParse<Department>(s, out var val))
                    dept |= val;
            }
            Member.Department = dept;

            _context.Attach(Member).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MemberExists(Member.MemberId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("./Index");
        }

        private bool MemberExists(int id)
        {
            return _context.Members.Any(e => e.MemberId == id);
        }
    }
}
