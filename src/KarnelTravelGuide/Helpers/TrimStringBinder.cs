using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace KarnelTravelGuide.Helpers;

/// <summary>
/// Removes spaces at the start and end of every text a form sends, before validation runs.
/// Without it "   A   " passed the 2-character minimum for a name and "   ok      " passed the
/// 10-character minimum for a feedback message. Passwords are left exactly as typed.
/// </summary>
public class TrimStringBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var m = context.Metadata;
        if (m.ModelType != typeof(string)) return null;
        if (string.Equals(m.Name, "Password", StringComparison.OrdinalIgnoreCase) || m.DataTypeName == "Password") return null;
        return new TrimStringBinder();
    }
}

public class TrimStringBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        if (value == ValueProviderResult.None) return Task.CompletedTask;

        context.ModelState.SetModelValue(context.ModelName, value);
        string? text = value.FirstValue?.Trim();
        if (string.IsNullOrEmpty(text) && context.ModelMetadata.ConvertEmptyStringToNull) text = null;
        context.Result = ModelBindingResult.Success(text);
        return Task.CompletedTask;
    }
}
