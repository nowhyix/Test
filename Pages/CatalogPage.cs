using Microsoft.Playwright;
using LabirintTests.Utils;
using LabirintTests.Config;

namespace LabirintTests.Pages;

public class CatalogPage : BasePage
{
    private ILocator BooksLink => Page.Locator(@"
        a.b-header-b-menu-e-text:has-text('Книги'),
        a[href='/books/']").First;
    
    // Локатор для кнопки "отложить"
    private ILocator FavoriteButton => Page.Locator("button:has-text('Отложить'), " +
                                                    ".btn-favorite, .js-open-deferred-block").First;
    
    public CatalogPage(IPage page) : base(page) { }
    
    public async Task<CatalogPage> OpenBooksSection()
    {
        Logger.Info("Открытие раздела 'Книги'");
        
        //Мы на главной странице?
        if (!Page.Url.Contains("labirint.ru") || Page.Url == "about:blank")
        {
            await Page.GotoAsync(BrowserConfig.BaseUrl);
            await WaitForPageLoad();
        }
        
        // Появления меню
        await Page.WaitForSelectorAsync(".b-header-b-menu-e-list", 
            new() { Timeout = BrowserConfig.ElementTimeout });
        
        // Ссылки на книги
        await BooksLink.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
        
        // Лог
        var linkText = await BooksLink.TextContentAsync();
        var linkHref = await BooksLink.GetAttributeAsync("href");
        Logger.Debug($"Найдена ссылка: текст='{linkText}', href='{linkHref}'");
        
        await BooksLink.ClickAsync();
        
        await WaitForPageLoad();

        await Page.WaitForSelectorAsync(".product-card, .products-row", 
            new() { Timeout = BrowserConfig.ElementTimeout });
        
        //Logger.Info("Раздел 'Книги' открыт");
        return this;
    }
    
    public async Task<CatalogPage> AddFirstProductToFavorites()
    {
        Logger.Info("Добавление первого товара из каталога в отложенные");
        
        // Появления товаров
        await Page.WaitForSelectorAsync(".product-card, .products-row", 
            new() { Timeout = BrowserConfig.ElementTimeout });
        
        // Берем 1
        var firstProduct = Page.Locator(".product-card, .products-row .product").First;
        await firstProduct.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
        
        // Ищем кнопку внутри 1 товара
        var favoriteButton = firstProduct.Locator("button:has-text('Отложить'), .btn-favorite, .js-open-deferred-block").First;
        await favoriteButton.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
        
        // Получаем ID товара 
        var bookId = await favoriteButton.GetAttributeAsync("data-id_book");
        Logger.Debug($"Добавляем книгу с ID: {bookId}");
        
        await favoriteButton.ClickAsync();

        await Task.Delay(1000);
        
        return this;
    }
    
    public async Task<CatalogPage> AddProductToFavorites(int index)
    {
        Logger.Info($"Добавление товара #{index} из каталога в отложенные");
        
        var products = Page.Locator(".product-card, .products-row .product");
        await products.First.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
        
        var favoriteButton = products.Nth(index).Locator("button:has-text('Отложить'), .btn-favorite, .js-open-deferred-block").First;
        await favoriteButton.ClickAsync();
        
        await Task.Delay(1000);
        return this;
    }
    
    public async Task<bool> IsProductInFavorites(int index)
    {
        var products = Page.Locator(".product-card, .products-row .product");
        var favoriteButton = products.Nth(index).Locator("button:has-text('Отложить'), .btn-favorite, .js-open-deferred-block").First;
        
        // Проверяем по атрибуту или классу
        var classAttr = await favoriteButton.GetAttributeAsync("class");
        var deferredAttr = await favoriteButton.GetAttributeAsync("data-deferred");
        
        return classAttr?.Contains("active") == true || 
               classAttr?.Contains("selected") == true ||
               deferredAttr == "1";
    }
    
    public async Task<string?> GetProductTitle(int index)
    {
        var products = Page.Locator(".product-card, .products-row .product");
        var titleLink = products.Nth(index).Locator(".product-card__name, .product-title-link").First;
        return await titleLink.TextContentAsync();
    }
}