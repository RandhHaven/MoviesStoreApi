using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.Common;

public static class UrlValidationExtensions
{
    public const string HttpUrlMessage = "The URL must be an absolute http or https URL.";

    /// <summary>
    /// Exige una URL http(s) absoluta. Uri.TryCreate por sí solo también acepta file://, ftp:// o javascript:,
    /// que al mostrarse como enlace en un cliente permitirían inyectar código.
    /// </summary>
    public static IRuleBuilderOptions<T, string?> MustBeHttpUrl<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Must(IsHttpUrl).WithMessage(HttpUrlMessage);
    }

    /// <summary>
    /// Uri ignora los espacios de los extremos al analizar, pero el valor se guardaría con ellos y llegaría
    /// así al src o href del cliente: se rechazan para que lo validado sea lo que se guarda.
    /// </summary>
    public static bool IsHttpUrl(string? url)
    {
        return url is not null
            && url.Length == url.Trim().Length
            && Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
