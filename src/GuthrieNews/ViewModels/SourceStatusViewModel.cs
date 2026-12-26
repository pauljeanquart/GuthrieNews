using GuthrieNews.Core.Models;
using GuthrieNews.Core.Time;

namespace GuthrieNews.ViewModels;

public sealed class SourceStatusViewModel
{
    public SourceStatusViewModel(SourceCheckResult result)
    {
        SourceName = result.SourceName;
        Succeeded = result.Succeeded;
        StatusLabel = result.Succeeded
            ? $"Checked · {result.ItemCount} item{(result.ItemCount == 1 ? "" : "s")}"
            : result.ErrorMessage ?? "Could not check this source";
        CheckedLabel = CentralTime.Format(result.CheckedAtUtc);
    }

    public string SourceName { get; }
    public bool Succeeded { get; }
    public string StatusLabel { get; }
    public string CheckedLabel { get; }
    public string Glyph => Succeeded ? "●" : "○";
}
