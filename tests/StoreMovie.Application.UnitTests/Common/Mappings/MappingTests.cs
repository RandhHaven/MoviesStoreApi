using System.Runtime.Serialization;
using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using NUnit.Framework;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Entities;

namespace StoreMovie.Api.Application.UnitTests.Common.Mappings;

public class MappingTests
{
    private readonly IConfigurationProvider _configuration;
    private readonly IMapper _mapper;

    public MappingTests()
    {
        _configuration = new MapperConfiguration(config => 
            config.AddProfile<MappingProfile>());

        _mapper = _configuration.CreateMapper();
    }

    [Test]
    public void ShouldHaveValidConfiguration()
    {
        _configuration.AssertConfigurationIsValid();
    }

    [Test]
    [TestCase(typeof(Promotion), typeof(PromotionDto))]
    [TestCase(typeof(PromotionConfigure), typeof(PromotionConfigureDto))]
    [TestCase(typeof(PromotionConfigure), typeof(PromotionSaleDto))]
    [TestCase(typeof(Genre), typeof(GenreDto))]
    [TestCase(typeof(Person), typeof(PersonDto))]
    [TestCase(typeof(Movie), typeof(MovieDto))]
    [TestCase(typeof(Series), typeof(SeriesDto))]
    [TestCase(typeof(Season), typeof(SeasonDto))]
    [TestCase(typeof(Episode), typeof(EpisodeDto))]
    [TestCase(typeof(ContentCredit), typeof(ContentCreditDto))]
    [TestCase(typeof(MediaAsset), typeof(MediaAssetDto))]
    public void ShouldSupportMappingFromSourceToDestination(Type source, Type destination)
    {
        var instance = GetInstanceOf(source);

        _mapper.Map(instance, source, destination);
    }

    private object GetInstanceOf(Type type)
    {
        if (type.GetConstructor(Type.EmptyTypes) != null)
            return Activator.CreateInstance(type)!;

        // Type without parameterless constructor
        return FormatterServices.GetUninitializedObject(type);
    }
}