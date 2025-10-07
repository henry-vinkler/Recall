using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace RecallApi.Utils;

public static class SlugHelper
{
  public static string GenerateSlug(string title)
  {
    if (string.IsNullOrWhiteSpace(title))
      return string.Empty;

    string slug = title.ToLowerInvariant();

    slug = RemoveDiacritics(slug);

    slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
    slug = Regex.Replace(slug, @"\s+", "-");
    slug = Regex.Replace(slug, @"-+", "-");

    slug = slug.Trim('-');

    if (slug.Length > 80)
      slug = slug.Substring(0, 80).Trim('-');

    return slug;
  }

  private static string RemoveDiacritics(string text)
  {
    var normalizedString = text.Normalize(NormalizationForm.FormD);
    var stringBuilder = new StringBuilder();

    foreach (var c in normalizedString)
    {
      var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
      if (unicodeCategory != UnicodeCategory.NonSpacingMark)
      {
        stringBuilder.Append(c);
      }
    }

    return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
  }

  public static string GenerateUniqueSlug(string baseSlug, Func<string, bool> slugExistsCheck)
  {
    var slug = baseSlug;
    var counter = 1;

    while (slugExistsCheck(slug))
    {
      slug = $"{baseSlug}-{counter}";
      counter++;
    }

    return slug;
  }
}