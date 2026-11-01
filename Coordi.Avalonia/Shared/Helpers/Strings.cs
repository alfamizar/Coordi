using System.Globalization;
using JustCompute.Resources.Strings;

namespace Coordi.Shared.Helpers;

public static class Strings
{
    public static string Get(string key) =>
        AppStringsRes.ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
