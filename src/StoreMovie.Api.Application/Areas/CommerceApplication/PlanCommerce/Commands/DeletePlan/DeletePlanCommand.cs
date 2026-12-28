using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.DeletePlan;

[Authorize(Roles = Roles.Administrator)]
public sealed class DeletePlanCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
