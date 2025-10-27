using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using WebDemoHolmberg.Models;

namespace WebDemoHolmberg.Pages
{
    public class SupplierModel : PageModel
    {
        private readonly ILogger<SupplierModel> _logger;
        private readonly NorthwindContext _dbContext;

        public List<SupplierViewModel> Suppliers { get; set; }
        public class SupplierViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string City { get; set; }
        }

        public SupplierModel(ILogger<SupplierModel> logger, NorthwindContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }
        public void OnGet()
        {
            //Suppliers = _dbContext.Suppliers.Select(r => new SupplierViewModel
            //{
            //    Name = 
            //});

            //Suppliers = new List<SupplierViewModel>
            //{
            //    new SupplierViewModel {Id = 1, City = "Stockholm", Name = "Huddinge"},
            //    new SupplierViewModel {Id = 2, City = "Nyköping", Name = "Arnö"},
            //    new SupplierViewModel {Id = 3, City = "Älvsjö", Name = "Hejhopp"}
            //};
        }
    }
}
