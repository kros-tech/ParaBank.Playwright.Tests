using ParaBank.Playwright.Tests.Framework;
using ParaBank.Playwright.Tests.Pages;
using System.Text.RegularExpressions;

namespace ParaBank.Playwright.Tests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class HomePageTests : BaseTest
{
    [SetUp]
    public async Task NavigateToHomePage()
    {
        await HomePage.NavigateAsync();
    }

    [Test]
    public async Task HomePage_DefaultDisplay_ShowsCustomerLoginPanel()
    {
        await Expect(
                HomePage.CustomerLoginHeadingLocator,
                "The Customer Login heading should be visible.")
            .ToBeVisibleAsync();

        await Expect(
                HomePage.UsernameTextBoxLocator,
                "The username field should be visible.")
            .ToBeVisibleAsync();

        await Expect(
                HomePage.PasswordTextBoxLocator,
                "The password field should be visible.")
            .ToBeVisibleAsync();

        await Expect(
                HomePage.LoginButtonLocator,
                "The Log In button should be visible.")
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task HomePage_LoadsExpectedPage()
    {
        await Expect(Page).ToHaveTitleAsync(
            new Regex("ParaBank", RegexOptions.IgnoreCase));

        Assert.That(
            HomePage.CurrentUrl,
            Does.Contain("parabank"),
            "The browser should be on the ParaBank website.");
    }

    [Test]
    public async Task Login_WithInvalidCredentials_DisplaysError()
    {
        await HomePage.LoginAsync(
            "invalid-user",
            "invalid-password");

        await Expect(HomePage.ErrorMessageLocator)
            .ToContainTextAsync("error.");

        await Expect(
                HomePage.ErrorMessageLocator,
                "An error should appear after an invalid login.")
            .ToBeVisibleAsync();

        //await Expect(HomePage.ErrorMessageLocator)
        //    .ToContainTextAsync("The username and password could not be verified.");
    }
}