using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Api.Interfaces;
using AgriConnect.Api.ViewModels;
using AgriConnect.Api.Enums;
using AgriConnect.Api.DTOs.Shipments;

namespace AgriConnect.Api.Controllers;

[Authorize(Roles = "Admin")]
public class ShipmentsController(IShipmentService shipmentService) : AppController
{
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Create(int orderId, string? carrierName) =>
        Run(() => shipmentService.CreateAsync(orderId, new CreateShipmentRequestDto { CarrierName = carrierName }),
            "Shipment created.", ToAdminDashboard());

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Update(int shipmentId, UpdateShipmentRequestDto dto) =>
        Run(() => shipmentService.UpdateAsync(shipmentId, dto), "Shipment updated.", ToAdminDashboard());
}
