namespace StoreMovie.Api.WebUI.Areas.Consumption.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.CreateProfile;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.DeleteProfile;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.UpdateProfile;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Dto;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Perfiles de la cuenta del usuario autenticado. Solo consumidores.
/// </summary>
[ApiController]
[Area("Consumption")]
[Route("api/profiles")]
public class ProfileUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<ProfileDto>>> GetProfiles()
    {
        return await Mediator.Send(new GetProfileAllQuery());
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateProfileCommand command)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProfileDto>> Update(Guid id, UpdateProfileCommand command)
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
        await Mediator.Send(new DeleteProfileCommand { Id = id });
        return NoContent();
    }
}
