using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ApplicationConfiguration.CountryConfiguration.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

namespace StoreMovie.Api.WebUI.Areas.Configuration.Controllers;

public class CountryController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<CountryDto>>> Get()
    {
        return await this.Mediator.Send(new GetCountryAllQuery());
    }
}
