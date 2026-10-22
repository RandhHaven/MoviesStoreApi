using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeries;

public sealed class CreateSeriesCommandHandler : IRequestHandler<CreateSeriesCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateSeriesCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateSeriesCommand request, CancellationToken cancellationToken)
    {
        // Se crea sin publicar: se publica cuando tenga al menos un episodio.
        var entity = new Series
        {
            EndYear = request.EndYear,
            Ongoing = request.Ongoing,
            Published = false
        };
        request.ApplyTo(entity);

        _context.Series.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
