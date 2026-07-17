using Microsoft.Playwright;

namespace ParaBank.Playwright.Tests.Framework;

public abstract class BasePage
{
    protected BasePage(IPage page)
    {
        Page = page ?? throw new ArgumentNullException(nameof(page));
    }

    protected IPage Page { get; }

    public string CurrentUrl => Page.Url;

    public async Task<string> GetPageTitleAsync()
    {
        return await Page.TitleAsync();
    }
}