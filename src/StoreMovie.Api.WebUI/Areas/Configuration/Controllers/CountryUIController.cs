using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ApplicationConfiguration.CountryConfiguration.Commands.CreateCountry;
using StoreMovie.Api.Application.Areas.ApplicationConfiguration.CountryConfiguration.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

namespace StoreMovie.Api.WebUI.Areas.Configuration.Controllers;

public class CountryUIController : ApiControllerBase
{
    [HttpGet]
    [Route("~/get/getcountries")]
    public async Task<ActionResult<GenericObjectDto<CountryDto>>> Get()
    {
        return await this.Mediator.Send(new GetCountryAllQuery());
    }

    [HttpPost]
    [Route("~/post/createcountry")]
    public async Task<ActionResult<Guid>> CreateCountry(CreateCountryCommand command)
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
