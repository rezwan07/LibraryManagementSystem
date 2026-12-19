using LibraryManagementSystem.Core.Exceptions;
using LibraryManagementSystem.Services.DTOs;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryManagementSystem.Web.Controllers
{
    [Authorize]
    public class BorrowController : Controller
    {
        private readonly IBorrowService _borrowService;
        public BorrowController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> MyBooks()
        {
            var records = await _borrowService.GetUserBorrowsAsync(CurrentUserId);
            return View(records);
        }

        [HttpPost]
        public async Task<IActionResult> Request(BorrowRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid request";
                return RedirectToAction("Details", "Books", new { id = request.BookId });
            }

            try
            {
                var record = await _borrowService.BorrowBookAsync(CurrentUserId, request);
                TempData["SuccessMessage"] = $"'{record.BookTitle}' borrowed. Due: {record.DueDate:dd MMM yyyy}";
            }
            catch(LibraryException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Details", "Books", new { id = request.BookId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            try
            {
                var record = await _borrowService.ReturnBookAsync(id, CurrentUserId);
                TempData["SuccessMessage"] = record.FineAmount > 0
                    ? $"Returned with fine: {record.FineAmount:C}"
                    : "Returned successfully";
            }
            catch (LibraryException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(MyBooks));
        }

        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> All()
        {
            var records = await _borrowService.GetAllActiveBorrowsAsync();
            return View(records);
        }
    }
}
