using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.ApplicationConfiguration.BankConfiguration.Queries.GetAll;
using StoreMovie.Api.WebUI.SharedController;

namespace StoreMovie.Api.WebUI.Areas.Configuration.Controllers;

public class BankUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<BankDto>>> Get()
    {
        return await this.Mediator.Send(new GetBankAllQuery());
    }
}