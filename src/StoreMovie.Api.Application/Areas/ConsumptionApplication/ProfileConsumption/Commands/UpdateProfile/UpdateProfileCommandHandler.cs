using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Dto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.UpdateProfile;

public sealed class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, ProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateProfileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ProfileDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.GetOwnProfileAsync(_currentUserService, request.Id, cancellationToken);

        request.ApplyTo(entity);

        await ProfileNameRules.SaveChangesAsync(_context, entity.AccountId, entity.Name, entity.Id, cancellationToken);

        return _mapper.Map<ProfileDto>(entity);
    }
}
