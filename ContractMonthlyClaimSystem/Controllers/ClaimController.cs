using ContractMonthlyClaimSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class ClaimController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new CreateClaimViewModel
            {
                Items = new() { new ClaimItemInput() } // start with one row
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateClaimViewModel model)
        {
            model.Items ??= new();

            // Basic server-side validation
            if (!ModelState.IsValid)
            {
                if (model.Items.Count == 0) model.Items.Add(new ClaimItemInput());
                return View(model);
            }

            // Example: compute totals server-side (optional)
            model.TotalHours = model.Items.Where(i => i.Hours.HasValue).Sum(i => i.Hours!.Value);
            // If you have a rate, compute model.TotalAmount = model.TotalHours * rate;

            // TODO: save claim, items, and handle file uploads from model.UploadedFiles

            return RedirectToAction("Index");
        }
    }
}