using LogisticsApp.Data;
using LogisticsApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogisticsApp.Controllers
{
    public class ListingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ListingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? fromCountry, string? toCountry, decimal? minPrice, string? trailerType, string? sortBy, int page = 1)
        {
            int pageSize = 9;
            var listings = _context.Listings.AsQueryable();

            if (!string.IsNullOrEmpty(fromCountry))
                listings = listings.Where(l => l.FromCountry.Contains(fromCountry) || l.FromCity.Contains(fromCountry));
            if (!string.IsNullOrEmpty(toCountry))
                listings = listings.Where(l => l.ToCountry.Contains(toCountry) || l.ToCity.Contains(toCountry));
            if (minPrice.HasValue)
                listings = listings.Where(l => l.Price >= minPrice.Value);
            if (!string.IsNullOrEmpty(trailerType))
                listings = listings.Where(l => l.TrailerType == trailerType);

            listings = sortBy switch
            {
                "price_asc" => listings.OrderBy(l => l.Price),
                "price_desc" => listings.OrderByDescending(l => l.Price),
                "date_asc" => listings.OrderBy(l => l.CreatedAt),
                _ => listings.OrderByDescending(l => l.CreatedAt)
            };

            int total = await listings.CountAsync();
            var items = await listings
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.FromCountry = fromCountry;
            ViewBag.ToCountry = toCountry;
            ViewBag.MinPrice = minPrice;
            ViewBag.TrailerType = trailerType;
            ViewBag.SortBy = sortBy;

            return View(items);
        }

        // კომპანიის განცხადებები
        public async Task<IActionResult> ByDispatcher(string dispatcherId, int page = 1)
        {
            int pageSize = 9;
            var listings = _context.Listings.Where(l => l.DispatcherId == dispatcherId);

            int total = await listings.CountAsync();
            var items = await listings.OrderByDescending(l => l.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.DispatcherId = dispatcherId;
            ViewBag.CompanyName = items.FirstOrDefault()?.DispatcherCompany ?? "კომპანია";
            ViewBag.IsOwner = false;

            return View("ByDispatcher", items);
        }

        // დისპეჩერის კაბინეტი
        [Authorize(Roles = "Dispatcher")]
        public async Task<IActionResult> Cabinet(int page = 1)
        {
            var userId = _userManager.GetUserId(User);
            int pageSize = 9;
            var listings = _context.Listings.Where(l => l.DispatcherId == userId);

            int total = await listings.CountAsync();
            var items = await listings.OrderByDescending(l => l.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

            return View(items);
        }

        [Authorize(Roles = "Dispatcher")]
        [HttpPost]
        public async Task<IActionResult> Create(Listing listing)
        {
            var user = await _userManager.GetUserAsync(User);
            listing.DispatcherId = user!.Id;
            listing.DispatcherCompany = user.CompanyName;
            listing.CreatedAt = DateTime.Now;
            _context.Add(listing);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // წაშლა მხოლოდ კაბინეტიდან და მხოლოდ საკუთარი
        [Authorize(Roles = "Dispatcher")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var listing = await _context.Listings.FindAsync(id);

            if (listing == null) return NotFound();
            if (listing.DispatcherId != userId) return Forbid();

            _context.Listings.Remove(listing);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Cabinet));
        }
    }
}