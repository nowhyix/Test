using Microsoft.Playwright;
using LabirintTests.Utils;
using LabirintTests.Config;

namespace LabirintTests.Pages;

public class SearchPage : BasePage
{
    // Локаторы для поиска
    private ILocator SearchInput => Page.Locator("#search-field");
    private ILocator SearchButton => Page.Locator(".b-header-b-search-e-btn");
    private ILocator SearchResultsContainer => Page.Locator(".search-result");
    
    // Локаторы для продуктов в результатах
    private ILocator ProductCards => Page.Locator(".product-card");
    private ILocator FirstProductCard => ProductCards.First;
    private ILocator FirstProductTitle => Page.Locator(".product-card__name").First;
    
    // Для кнопки "Отложить" 
    private ILocator FavoriteButton => Page.Locator("a._btn.btn-like.js-open-deferred-block[data-tooltip_title='Отложить']").First;
    
    // Для активной кнопки (когда товар уже отложен)
    private ILocator ActiveFavoriteButton(int index) => 
        Page.Locator("a._btn.btn-like[data-deferred='1']").Nth(index);
    
    public SearchPage(IPage page) : base(page) { }
    
    public async Task<SearchPage> Open()
    {
        Logger.Info("Открытие главной страницы");
        await Page.GotoAsync(BrowserConfig.BaseUrl);
        await WaitForPageLoad();
        return this;
    }
    
    public async Task<SearchPage> Search(string query)
    {
        Logger.Info($"Поиск товара: {query}");
        await SearchInput.FillAsync(query);
        await SearchButton.ClickAsync();

        await SearchResultsContainer.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout});
        Logger.Info($"Найдено продуктов: {await ProductCards.CountAsync()}");
        
        return this;
    }
    
    public async Task<ProductPage> ClickOnFirstProduct()
    {
        Logger.Info("Клик по первому товару в результатах поиска");
        await FirstProductTitle.ClickAsync();
        await WaitForPageLoad();
        return new ProductPage(Page);
    }
    
    public async Task<SearchPage> AddFirstToFavorites()
    {
        Logger.Info("Добавление первого товара в отложенные из поиска");
        
        await SearchResultsContainer.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
        
        // Появления кнопки "отложить" у 1 товара
        var firstProductFavoriteButton = ProductCards.First.Locator("a._btn.btn-like.js-open-deferred-block").First;
        await firstProductFavoriteButton.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout});
        
        await firstProductFavoriteButton.ClickAsync();
        
        await Task.Delay(1000);
        
        return this;
    }
    
}