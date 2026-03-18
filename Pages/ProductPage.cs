using LabirintTests.Config;
using Microsoft.Playwright;
using LabirintTests.Utils;

namespace LabirintTests.Pages;

public class ProductPage : BasePage
{
    private ILocator FavoriteButton => Page.Locator("button:has-text('Отложить')").First;
    private ILocator ProductTitle => Page.Locator(".product-title");
    private ILocator AddToCartButton => Page.Locator(".btn-buy");
    
    public ProductPage(IPage page) : base(page) { }
    
    public async Task<ProductPage> AddToFavorites()
    {
        Logger.Info("Добавление товара в отложенные из карточки");
        await FavoriteButton.ClickAsync();
        
        //await Page.WaitForSelectorAsync("text='В отложенных'", 
         //   new() { Timeout = BrowserConfig.ElementTimeout });
        
        // Задержка для обновления счетчика
        await Task.Delay(1000);
        
        return this;
    }
    
    public async Task<bool> IsInFavorites()
    {
        var activeFavorite = Page.Locator(".btn-favorite.active");
        return await IsElementVisible(activeFavorite);
    }
    
    public async Task<string?> GetProductTitle()
    {
        return await ProductTitle.TextContentAsync();
    }
    
    public async Task<ProductPage> AddToCart()
    {
        Logger.Info("Добавление товара в корзину из карточки");
        await AddToCartButton.ClickAsync();
        await WaitForElement(Page.Locator(".btn-buy.active"), "Активная кнопка корзины");
        return this;
    }
}