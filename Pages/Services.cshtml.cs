using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WellRoundedHost.Data;
using WellRoundedHost.Models;

namespace WellRoundedHost.Pages
{
    public class ServicesModel : PageModel
    {
        private readonly HostDbContext _context;

        public ServicesModel(HostDbContext context)
        {
            _context = context;
        }

        public List<HostPackage> Packages { get; set; } = new();

        public void OnGet()
        {
            _context.SeedInitialData();
            Packages = _context.Packages.ToList().OrderBy(p => p.Price).ToList();
        }
    }
}
