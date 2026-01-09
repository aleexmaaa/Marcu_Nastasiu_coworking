using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Marcu_Nastasiu_Coworking.Data;
using Marcu_Nastasiu_Coworking.Models;

namespace Marcu_Nastasiu_Coworking.Pages.Equipmeent
{
    public class IndexModel : PageModel
    {
        private readonly Marcu_Nastasiu_Coworking.Data.ApplicationDbContext _context;

        public IndexModel(Marcu_Nastasiu_Coworking.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Equipment> Equipment { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Equipment = await _context.Equipment.ToListAsync();
        }
    }
}
