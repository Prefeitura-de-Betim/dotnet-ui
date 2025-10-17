using Microsoft.AspNetCore.Components;

namespace DotnetUI.Services;

/// <summary>
/// Service for managing toast notifications (Sonner-style)
/// </summary>
public class ToastService
{
    private readonly List<ToastInstance> _toasts = new();
    public event Action? OnChange;

    public IReadOnlyList<ToastInstance> Toasts => _toasts.AsReadOnly();

    /// <summary>
    /// Show a default toast
    /// </summary>
    public string Show(string message, ToastOptions? options = null)
    {
        return AddToast(ToastType.Default, message, options);
    }

    /// <summary>
    /// Show a success toast
    /// </summary>
    public string Success(string message, ToastOptions? options = null)
    {
        return AddToast(ToastType.Success, message, options);
    }

    /// <summary>
    /// Show an info toast
    /// </summary>
    public string Info(string message, ToastOptions? options = null)
    {
        return AddToast(ToastType.Info, message, options);
    }

    /// <summary>
    /// Show a warning toast
    /// </summary>
    public string Warning(string message, ToastOptions? options = null)
    {
        return AddToast(ToastType.Warning, message, options);
    }

    /// <summary>
    /// Show an error toast
    /// </summary>
    public string Error(string message, ToastOptions? options = null)
    {
        return AddToast(ToastType.Error, message, options);
    }

    /// <summary>
    /// Show a loading toast
    /// </summary>
    public string Loading(string message, ToastOptions? options = null)
    {
        return AddToast(ToastType.Loading, message, options);
    }

    /// <summary>
    /// Show a promise toast that updates based on async operation
    /// </summary>
    public async Task<string> Promise<T>(
        Func<Task<T>> promise,
        string loadingMessage,
        string successMessage,
        string errorMessage,
        ToastOptions? options = null)
    {
        var toastId = Loading(loadingMessage, options);

        try
        {
            await promise();
            UpdateToast(toastId, successMessage, ToastType.Success, options);
            return toastId;
        }
        catch (Exception ex)
        {
            UpdateToast(toastId, errorMessage, ToastType.Error, options with { Description = ex.Message });
            return toastId;
        }
    }

    /// <summary>
    /// Update an existing toast
    /// </summary>
    public void UpdateToast(string id, string message, ToastType? type = null, ToastOptions? options = null)
    {
        var toast = _toasts.FirstOrDefault(t => t.Id == id);
        if (toast != null)
        {
            toast.Message = message;
            if (type.HasValue) toast.Type = type.Value;
            if (options != null)
            {
                toast.Options = options;
            }
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Remove a specific toast
    /// </summary>
    public void Remove(string id)
    {
        var toast = _toasts.FirstOrDefault(t => t.Id == id);
        if (toast != null)
        {
            _toasts.Remove(toast);
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Remove all toasts
    /// </summary>
    public void Clear()
    {
        _toasts.Clear();
        NotifyStateChanged();
    }

    private string AddToast(ToastType type, string message, ToastOptions? options = null)
    {
        var toast = new ToastInstance
        {
            Id = Guid.NewGuid().ToString(),
            Type = type,
            Message = message,
            Options = options ?? new ToastOptions(),
            CreatedAt = DateTime.UtcNow
        };

        _toasts.Add(toast);
        NotifyStateChanged();

        // Auto-remove after duration (if not persistent)
        if (!toast.Options.Important && toast.Options.Duration > 0)
        {
            _ = Task.Delay(toast.Options.Duration).ContinueWith(_ => Remove(toast.Id));
        }

        return toast.Id;
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}

public class ToastInstance
{
    public required string Id { get; set; }
    public required ToastType Type { get; set; }
    public required string Message { get; set; }
    public required ToastOptions Options { get; set; }
    public DateTime CreatedAt { get; set; }
}

public enum ToastType
{
    Default,
    Success,
    Info,
    Warning,
    Error,
    Loading
}

public record ToastOptions
{
    /// <summary>
    /// Optional description text
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Action button text
    /// </summary>
    public string? ActionText { get; init; }

    /// <summary>
    /// Action button callback
    /// </summary>
    public EventCallback? OnAction { get; init; }

    /// <summary>
    /// Cancel button text
    /// </summary>
    public string? CancelText { get; init; }

    /// <summary>
    /// Cancel button callback
    /// </summary>
    public EventCallback? OnCancel { get; init; }

    /// <summary>
    /// Duration in milliseconds (0 = infinite)
    /// </summary>
    public int Duration { get; init; } = 4000;

    /// <summary>
    /// Important toasts don't auto-dismiss
    /// </summary>
    public bool Important { get; init; }

    /// <summary>
    /// Close button visible
    /// </summary>
    public bool CloseButton { get; init; } = true;
}
