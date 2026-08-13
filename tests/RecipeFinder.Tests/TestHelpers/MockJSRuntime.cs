using Microsoft.JSInterop;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace RecipeFinder.Tests.TestHelpers;

/// <summary>In-memory localStorage substitute for FavoritesService unit tests.</summary>
public sealed class MockJSRuntime : IJSRuntime
{
    private readonly Dictionary<string, string> _storage = new();

    // InvokeVoidAsync is an extension that calls InvokeAsync<IJSVoidResult>, so all
    // localStorage operations arrive here — including setItem and removeItem.
    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
    {
        switch (identifier)
        {
            case "localStorage.getItem" when args?.Length >= 1 && args[0] is string getKey:
            {
                _storage.TryGetValue(getKey, out var value);
                // TValue is string? for getItem calls
                return ValueTask.FromResult((TValue)(object)(value!));
            }
            case "localStorage.setItem" when args?.Length >= 2:
            {
                var key = args[0]?.ToString() ?? string.Empty;
                var val = args[1]?.ToString() ?? string.Empty;
                _storage[key] = val;
                return ValueTask.FromResult(default(TValue)!);
            }
            case "localStorage.removeItem" when args?.Length >= 1:
            {
                _storage.Remove(args[0]?.ToString() ?? string.Empty);
                return ValueTask.FromResult(default(TValue)!);
            }
            default:
                return ValueTask.FromResult(default(TValue)!);
        }
    }

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        => InvokeAsync<TValue>(identifier, args);

    // Returns a substitute that throws InvalidOperationException on all calls (SSR simulation)
    public static IJSRuntime CreateSsrSimulator()
    {
        var sub = Substitute.For<IJSRuntime>();
        sub.InvokeAsync<string?>(Arg.Any<string>(), Arg.Any<object?[]?>())
           .Throws(new InvalidOperationException("JavaScript interop not available during static rendering."));
        sub.InvokeAsync<string?>(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<object?[]?>())
           .Throws(new InvalidOperationException("JavaScript interop not available during static rendering."));
        return sub;
    }
}
