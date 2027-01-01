using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Api.Interfaces;
using AgriConnect.Api.ViewModels;
using AgriConnect.Api.Enums;
using AgriConnect.Api.DTOs.Reviews;

namespace AgriConnect.Api.Controllers;

[Authorize]
public class ReviewsController(IReviewService reviewService) : AppController
{
    private IActionResult Back(int orderId) =>
        User.IsAdmin() ? ToAdminDashboard() : RedirectToAction("Details", "Orders", new { id = orderId });

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Consumer")]
    public Task<IActionResult> Create(int orderId, CreateReviewRequestDto dto) =>
        Run(() => reviewService.CreateAsync(User.GetUserId(), dto), "Thank you! Your review has been published.", Back(orderId));

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Consumer")]
    public Task<IActionResult> Update(int orderId, int reviewId, UpdateReviewRequestDto dto) =>
        Run(() => reviewService.UpdateAsync(reviewId, User.GetUserId(), dto), "Review updated.", Back(orderId));

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Consumer,Admin")]
    public Task<IActionResult> Delete(int orderId, int reviewId) =>
        Run(() => reviewService.DeleteAsync(reviewId, User.GetUserId(), User.IsAdmin()), "Review deleted.", Back(orderId));

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public Task<IActionResult> Moderate(int reviewId, bool isVisible) =>
        Run(() => reviewService.ModerateVisibilityAsync(reviewId, isVisible), "Review visibility updated.", ToAdminDashboard());
}
