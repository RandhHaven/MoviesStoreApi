namespace StoreMovie.Api.Domain.Enums;

public enum ContentType
{
    Movie = 1,
    Series = 2
}

public enum AgeRating
{
    AllAges = 0,
    Plus7 = 7,
    Plus13 = 13,
    Plus16 = 16,
    Plus18 = 18
}

public enum CreditRole
{
    Actor = 1,
    Director = 2,
    Writer = 3,
    Producer = 4
}

public enum MediaAssetType
{
    Video = 1,
    Trailer = 2,
    Subtitle = 3,
    Audio = 4
}

public enum MediaQuality
{
    SD = 1,
    HD = 2,
    FullHD = 3,
    UHD4K = 4
}
