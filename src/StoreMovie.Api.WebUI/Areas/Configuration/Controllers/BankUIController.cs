using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.ApplicationConfiguration.BankConfiguration.Queries.GetAll;
using StoreMovie.Api.WebUI.SharedController;
using StoreMovie.Api.Application.Areas.ApplicationConfiguration.BankConfiguration.Commands.CreateBank;

namespace StoreMovie.Api.WebUI.Areas.Configuration.Controllers;

public class BankUIController : ApiControllerBase
{
    [HttpGet]
    [Route("~/get/getbanks")]
    public async Task<ActionResult<GenericObjectDto<BankDto>>> GetBanks()
    {
        return await this.Mediator.Send(new GetBankAllQuery());
    }

    [HttpPost]
    [Route("~/post/createbank")]
    public async Task<ActionResult<Guid>> CreateBank(CreateBankCommand command)
    {
        try
        {
            return await Mediator.Send(command);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }
}