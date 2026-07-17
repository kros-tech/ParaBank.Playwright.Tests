using Microsoft.Playwright;
using ParaBank.Playwright.Tests.Configuration;
using ParaBank.Playwright.Tests.Framework;

namespace ParaBank.Playwright.Tests.Pages;

public class HomePage : BasePage
{
    public HomePage(IPage page) : base(page)
    {
    }

    private ILocator CustomerLoginHeading =>
        Page.GetByText("Customer Login", new()
        {
            Exact = true
        });

    private ILocator UsernameTextBox =>
        Page.Locator("input[name='username']");

    private ILocator PasswordTextBox =>
        Page.Locator("input[name='password']");

    private ILocator LoginButton =>
        Page.Locator("input[value='Log In']");

    private ILocator RegisterLink =>
        Page.GetByRole(AriaRole.Link, new()
        {
            Name = "Register"
        });

    private ILocator ForgotLoginInfoLink =>
        Page.GetByRole(AriaRole.Link, new()
        {
            Name = "Forgot login info?"
        });

    private ILocator ErrorMessage =>
        Page.Locator(".error");

    public async Task NavigateAsync()
    {
        await Page.GotoAsync(TestConfiguration.BaseUrl);
    }

    public async Task LoginAsync(string username, string password)
    {
        await UsernameTextBox.FillAsync(username);
        await PasswordTextBox.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task ClickRegisterAsync()
    {
        await RegisterLink.ClickAsync();
    }

    public async Task ClickForgotLoginInfoAsync()
    {
        await ForgotLoginInfoLink.ClickAsync();
    }

    public async Task<bool> IsCustomerLoginHeadingVisibleAsync()
    {
        return await CustomerLoginHeading.IsVisibleAsync();
    }

    public async Task<bool> IsUsernameFieldVisibleAsync()
    {
        return await UsernameTextBox.IsVisibleAsync();
    }

    public async Task<bool> IsPasswordFieldVisibleAsync()
    {
        return await PasswordTextBox.IsVisibleAsync();
    }

    public async Task<bool> IsLoginButtonVisibleAsync()
    {
        return await LoginButton.IsVisibleAsync();
    }

    public async Task<string> GetErrorMessageAsync()
    {
        return (await ErrorMessage.TextContentAsync())?.Trim() ?? string.Empty;
    }

    public ILocator CustomerLoginHeadingLocator =>
        CustomerLoginHeading;

    public ILocator UsernameTextBoxLocator =>
        UsernameTextBox;

    public ILocator PasswordTextBoxLocator =>
        PasswordTextBox;

    public ILocator LoginButtonLocator =>
        LoginButton;

    public ILocator ErrorMessageLocator =>
        ErrorMessage;
}