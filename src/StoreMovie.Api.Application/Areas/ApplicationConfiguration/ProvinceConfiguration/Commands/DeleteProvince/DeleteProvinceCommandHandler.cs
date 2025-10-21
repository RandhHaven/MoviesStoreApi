using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.ProvinceConfiguration.Commands.DeleteProvince;

public sealed class DeleteProvinceCommandHandler : IRequestHandler<DeleteProvinceCommand, Guid?>
{
    #region Properties
    private readonly IApplicationDbContext context;
    private readonly ILogger<DeleteProvinceCommandHandler> logger;
    #endregion

    #region Builds
    public DeleteProvinceCommandHandler(IApplicationDbContext _context, ILogger<DeleteProvinceCommandHandler> _logger)
    {
        this.context = _context ?? throw new ArgumentNullException(nameof(_context));
        this.logger = _logger ?? throw new ArgumentNullException(nameof(_logger));
    }
    #endregion

    #region Methods
    public async Task<Guid?> Handle(DeleteProvinceCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entityDelete = await context.Provinces
               .Where(x => x.Id == request.Id)
               .SingleOrDefaultAsync(cancellationToken);

            if (Equals(entityDelete, null))
            {
                throw new NotFoundException($"Error Delete Promotion {nameof(Province)} - {request.Id}");
            }

            context.Provinces.Remove(entityDelete);

            await context.SaveChangesAsync(cancellationToken);

            return entityDelete.Id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message, ex);
        }
        return Guid.Empty;
    }
    #endregion
}