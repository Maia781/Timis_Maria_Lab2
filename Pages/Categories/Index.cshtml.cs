using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Timis_Maria_Lab2.Data;
using Timis_Maria_Lab2.Models;
using Timis_Maria_Lab2.Models.ViewModels;

namespace Timis_Maria_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Timis_Maria_Lab2.Data.Timis_Maria_Lab2Context _context;

        public IndexModel(Timis_Maria_Lab2.Data.Timis_Maria_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }

        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                .ThenInclude(bc => bc.Book)
                .ThenInclude(c => c.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                var selectedCategory = CategoryData.Categories
                    .Where(c => c.ID == id.Value).Single();

                CategoryData.Books = selectedCategory.BookCategories
                    .Select(bc => bc.Book).ToList();
            }


            //Category = await _context.Category.ToListAsync();
        }
    }
}
