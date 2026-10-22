namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.CreatePerson;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.DeletePerson;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.UpdatePerson;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

[ApiController]
[Area("Catalog")]
[Route("api/catalog/people")]
public class PersonUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<PersonDto>>> GetPeople([FromQuery] GetPersonWithPagination query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PersonDto>> GetPersonById(Guid id)
    {
        return await Mediator.Send(new GetPersonByIdQuery { Id = id });
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreatePersonCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetPersonById), new { id }, id);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PersonDto>> Update(Guid id, UpdatePersonCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeletePersonCommand { Id = id });
        return NoContent();
    }
}
