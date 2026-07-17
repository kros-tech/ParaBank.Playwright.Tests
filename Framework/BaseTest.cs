using Microsoft.Playwright.NUnit;
using ParaBank.Playwright.Tests.Pages;

namespace ParaBank.Playwright.Tests.Framework;

public abstract class BaseTest : PageTest
{
    protected HomePage HomePage = null!;

    [SetUp]
    public void SetUpPages()
    {
        HomePage = new HomePage(Page);
    }

    [OneTimeSetUp]
    public void ConfigurePlaywright()
    {
        SetDefaultExpectTimeout(10_000);
    }
}