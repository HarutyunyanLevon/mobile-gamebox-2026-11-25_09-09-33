using System.IO;

namespace Gamebox.HiddenObject
{
    internal static class ConfigValidation
    {
        public static void RequireText(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw Fail(field, "is missing or empty");
            }
        }

        public static InvalidDataException Fail(string field, string problem) =>
            new InvalidDataException($"{field} {problem}.");
    }
}
