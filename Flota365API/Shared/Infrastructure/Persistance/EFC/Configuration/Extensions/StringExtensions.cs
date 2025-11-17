using System.Collections.Generic;
using System.Linq;
using Humanizer;

namespace FlotaAPI.Shared.Infrastructure.Persistance.EFC.Configuration.Extensions;

/// <summary>
///      String extensions for data persistence naming conventions.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    ///      Convert a string to snake case
    /// </summary>
    /// <param name="text">The string to convert</param>
    /// <returns>The string converted to snake case</returns>
    public static string ToSnakeCase(this string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        // Reimplementación del método Convert que proporcionaste
        return new string(Convert(text.GetEnumerator()).ToArray());

        static IEnumerable<char> Convert(CharEnumerator e)
        {
            if (!e.MoveNext()) yield break;

            yield return char.ToLower(e.Current);

            while (e.MoveNext())
                if (char.IsUpper(e.Current))
                {
                    yield return '_';
                    yield return char.ToLower(e.Current);
                }
                else
                {
                    yield return e.Current;
                }
        }
    }

    /// <summary>
    ///      Pluralize a string (using Humanizer)
    /// </summary>
    /// <param name="text">The string to convert</param>
    /// <returns>The string converted to plural</returns>
    public static string ToPlural(this string text)
    {
        return text.Pluralize(false);
    }
}