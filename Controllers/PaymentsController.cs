using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Api.Interfaces;
using AgriConnect.Api.ViewModels;
using AgriConnect.Api.Enums;
using AgriConnect.Api.DTOs.Payments;

namespace AgriConnect.Api.Controllers;

[Authorize(Roles = "Consumer")]
public class PaymentsController(IPaymentService paymentService) : AppController
{
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Pay(int orderId, PaymentStatus simulatedResult) =>
        Run(() => paymentService.ProcessDummyPaymentAsync(orderId, User.GetUserId(),
                new DummyPaymentRequestDto { SimulatedResult = simulatedResult }),
            $"Simulated payment recorded: {simulatedResult}.", RedirectToAction("Details", "Orders", new { id = orderId }));
}
