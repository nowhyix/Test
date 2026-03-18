using Microsoft.Playwright;
using LabirintTests.Pages;
using LabirintTests.Utils;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using LabirintTests.Config;

namespace LabirintTests.Tests;

[TestFixture]
public abstract class BaseTest
{
    protected IPlaywright Playwright { get; private set; } = null!;
    protected IBrowser Browser { get; private set; } = null!;
    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;
    
    protected SearchPage SearchPage { get; private set; } = null!;
    protected ProductPage ProductPage { get; private set; } = null!;
    protected CatalogPage CatalogPage { get; private set; } = null!;
    protected FavoritesPage FavoritesPage { get; private set; } = null!;
    protected CartPage CartPage { get; private set; } = null!;
    protected BasePage BasePage { get; private set; } = null!;
    
    [SetUp]
    public async Task Setup()
    {
        Logger.Info($"=== ЗАПУСК ТЕСТА: {TestContext.CurrentContext.Test.Name} ===");
    
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(new() { Headless = BrowserConfig.Headless });
        Context = await Browser.NewContextAsync();
        Page = await Context.NewPageAsync();
        
        Page.SetDefaultNavigationTimeout(BrowserConfig.NavigationTimeout); // 30 сек загрузка страниц
        Page.SetDefaultTimeout(BrowserConfig.ElementTimeout); // 5 сек поиск элементов
    
        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    
        InitPages();
    }
    
    private void InitPages()
    {
        SearchPage = new SearchPage(Page);
        ProductPage = new ProductPage(Page);
        CatalogPage = new CatalogPage(Page);
        FavoritesPage = new FavoritesPage(Page);
        CartPage = new CartPage(Page);
        BasePage = new SearchPage(Page);
    }
    
    [TearDown]
    public async Task TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            var traceName = $"traces/{TestContext.CurrentContext.Test.Name}.zip";
            Directory.CreateDirectory("traces");
            
            await Context.Tracing.StopAsync(new() { Path = traceName });
            await BasePage.TakeScreenshot($"failure_{TestContext.CurrentContext.Test.Name}");
        }
        else
        {
            await Context.Tracing.StopAsync();
        }
        
        await Browser.CloseAsync();
        Playwright.Dispose();
        
        Logger.Info($"=== ТЕСТ ЗАВЕРШЕН: {TestContext.CurrentContext.Test.Name} ===\n");
    }
}