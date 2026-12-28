namespace StoreMovie.Api.WebUI.Areas.Commerce.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Dto;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetMyPaymentsPagination;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Historial de pagos de la cuenta autenticada (consumidores) y consulta de todos los pagos (administradores).
/// </summary>
[ApiController]
[Area("Commerce")]
[Route("api/commerce/payments")]
public class PaymentUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<PaymentDto>>> GetPayments([FromQuery] GetPaymentWithPagination query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("me")]
    public async Task<ActionResult<PaginatedList<PaymentDto>>> GetMyPayments([FromQuery] GetMyPaymentWithPagination query)
    {
        return await Mediator.Send(query);
    }
}
