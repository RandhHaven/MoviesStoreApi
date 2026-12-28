using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.MethodPaymentConfiguration.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

namespace StoreMovie.Api.WebUI.Areas.Configuration.Controllers;

[Route("api/configuration/payment-methods")]
public class PaymentMethodUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<MethodPaymentDto>>> GetPaymentMethods()
    {
        return await Mediator.Send(new GetMethodPaymentAllQuery());
    }
}
