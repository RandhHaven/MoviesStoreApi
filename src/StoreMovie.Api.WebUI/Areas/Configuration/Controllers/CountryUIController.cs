using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.CountryConfiguration.Commands.CreateCountry;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.CountryConfiguration.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

namespace StoreMovie.Api.WebUI.Areas.Configuration.Controllers;

[Route("api/configuration/countries")]
public class CountryUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<CountryDto>>> Get()
    {
        return await this.Mediator.Send(new GetCountryAllQuery());
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateCountry(CreateCountryCommand command)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }
}
