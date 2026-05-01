using System.Diagnostics.CodeAnalysis;

namespace CallManager.Shared.Helpers;

public static class ObjectExtensions
{
    public static bool IsNull([NotNullWhen(false)] this object? source) => source is null;

    public static bool HasValue([NotNullWhen(true)] this object? source) => !source.IsNull();
}