using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Portable.MSTest
{
    /// <summary>
    /// Keeps the handwritten suite's existing whitespace comparison portable.
    /// </summary>
    internal static class SnapshotExtensions
    {
        // Copied from IVSoftware.WinOS.MSTest.Extensions.NormalizeResult; no clipboard or UI dependencies.
        internal static string NormalizeResult(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Split by any newline or whitespace character, trim each part, and filter out empty entries.
            return string.Join(" ", input
                .Split(new[] { '\r', '\n', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Trim())
                .Where(part => !string.IsNullOrEmpty(part)))
                .Trim();
        }
    }
}
