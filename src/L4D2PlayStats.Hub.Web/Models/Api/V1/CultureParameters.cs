using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// The language of the texts of the answer.
/// </summary>
public class CultureParameters : IValidatableObject
{
    /// <summary>Language of the texts: <c>en</c> for English (the default), <c>pt-BR</c> for Brazilian Portuguese or <c>es</c> for Spanish, in any letter case. A text missing in the language comes in English.</summary>
    /// <example>en</example>
    [FromQuery(Name = AppConsts.PublicApiCultureParameter)]
    public string? Culture { get; init; }

    public CultureInfo ToCulture()
    {
        return CultureInfo.GetCultureInfo(AppConsts.PublicApiCultures[Culture ?? AppConsts.PublicApiEnglish]);
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Culture != null && !AppConsts.PublicApiCultures.ContainsKey(Culture))
            yield return new ValidationResult(AppConsts.PublicApiCultureMessage, [AppConsts.PublicApiCultureParameter]);
    }
}
