# Authentication Form Block

A complete, reusable authentication form component with login/signup modes, email/password fields, and social login buttons.

## Usage

### Basic Usage

```razor
@using DotnetUI.Playground.Components.Blocks

<AuthFormBlock />
```

### With Event Handlers

```razor
@using DotnetUI.Playground.Components.Blocks
@inject NavigationManager Navigation
@inject IAuthenticationService AuthService

<AuthFormBlock
    OnLogin="HandleLogin"
    OnSignup="HandleSignup"
    OnSocialLogin="HandleSocialLogin"
    OnForgotPassword="HandleForgotPassword" />

@code {
    private async Task HandleLogin(AuthFormBlock.AuthSubmitEventArgs args)
    {
        var result = await AuthService.LoginAsync(args.Email, args.Password, args.RememberMe);
        if (result.IsSuccess)
        {
            Navigation.NavigateTo("/dashboard");
        }
    }

    private async Task HandleSignup(AuthFormBlock.AuthSubmitEventArgs args)
    {
        var result = await AuthService.RegisterAsync(args.Name, args.Email, args.Password);
        if (result.IsSuccess)
        {
            Navigation.NavigateTo("/dashboard");
        }
    }

    private async Task HandleSocialLogin(string provider)
    {
        // Redirect to OAuth provider
        Navigation.NavigateTo($"/auth/{provider}");
    }

    private Task HandleForgotPassword()
    {
        Navigation.NavigateTo("/forgot-password");
        return Task.CompletedTask;
    }
}
```

### Set Initial Mode

```razor
<!-- Start in signup mode -->
<AuthFormBlock InitialLoginMode="false" />

<!-- Start in login mode (default) -->
<AuthFormBlock InitialLoginMode="true" />
```

### Access Component Methods

```razor
<AuthFormBlock @ref="authFormRef" />

@code {
    private AuthFormBlock? authFormRef;

    private void ShowError(string message)
    {
        authFormRef?.SetStatusMessage(message, isError: true);
    }

    private void ShowSuccess(string message)
    {
        authFormRef?.SetStatusMessage(message, isError: false);
    }

    private void ClearMessage()
    {
        authFormRef?.ClearStatusMessage();
    }
}
```

## Features

- **Dual Mode**: Seamlessly switch between login and signup modes
- **Email/Password Authentication**: Standard form-based authentication
- **Social Login**: GitHub and Google OAuth integration (extensible)
- **Form Validation**: Built-in validation with data annotations
- **Loading States**: Automatic loading indicators during submission
- **Error Handling**: Display validation errors and API errors
- **Responsive Design**: Mobile-friendly layout
- **Accessibility**: Proper labels and ARIA attributes

## Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `OnLogin` | `EventCallback<AuthSubmitEventArgs>` | - | Callback when login form is submitted |
| `OnSignup` | `EventCallback<AuthSubmitEventArgs>` | - | Callback when signup form is submitted |
| `OnSocialLogin` | `EventCallback<string>` | - | Callback when social login button is clicked (provider name passed) |
| `OnForgotPassword` | `EventCallback` | - | Callback when "Forgot password?" link is clicked |
| `InitialLoginMode` | `bool` | `true` | Set initial mode (true for login, false for signup) |

## Public Methods

| Method | Parameters | Description |
|--------|------------|-------------|
| `SetStatusMessage` | `string message, bool isError` | Display a status message to the user |
| `ClearStatusMessage` | - | Clear the current status message |

## AuthSubmitEventArgs

The event args passed to `OnLogin` and `OnSignup` callbacks:

```csharp
public class AuthSubmitEventArgs
{
    public string? Name { get; set; }        // Only for signup
    public string Email { get; set; }
    public string Password { get; set; }
    public bool RememberMe { get; set; }     // Only for login
}
```

## Customization

The component is built with DotnetUI components and can be styled using Tailwind CSS classes. To customize:

1. Copy `AuthFormBlock.razor` to your project
2. Modify the markup and styling as needed
3. Add or remove form fields
4. Add additional social login providers
5. Customize validation rules in `AuthFormModel`

## Examples

See the [Authentication Form Block page](/blocks/authentication-form) for live examples and complete documentation.
