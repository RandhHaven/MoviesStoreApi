using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Queries.GetAll;
using StoreMovie.Api.WebUI.SharedController;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.CreateBank;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.UpdateBank;

namespace StoreMovie.Api.WebUI.Areas.Configuration.Controllers;

[Route("api/configuration/banks")]
public class BankUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<BankDto>>> GetBanks()
    {
        return await this.Mediator.Send(new GetBankAllQuery());
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateBank(CreateBankCommand command)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BankDto>> UpdateBank(Guid id, UpdateBankCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }
}
