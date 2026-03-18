using Microsoft.Playwright;
using LabirintTests.Config;
using LabirintTests.Utils;

namespace LabirintTests.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;
    
    // Локаторы для отложенных товаров
    //Локатор счетчика на главной/поиске/странице товара разный
    protected ILocator FavoriteCounter => Page.Locator(@"
    .b-header-b-personal-e-icon-count-m-putorder.basket-in-dreambox-a,
    a[href='/cabinet/putorder/'] span,
    span._count_1a3wc_66").First;
    protected ILocator FavoritesLink => Page.Locator("a[href='/cabinet/putorder/']");
    
    // Локаторы для корзины в шапке
    protected ILocator CartCounter => Page.Locator(".b-header-b-personal-e-icon-count-m-cart.basket-in-cart-a.j-cart-count");
    protected ILocator CartLink => Page.Locator("a.cart-icon-js[href='/cart/']");
    //protected ILocator CartText => Page.Locator(".b-header-b-personal-e-text:has-text('Корзина')");
    
    // Доп локатор для проверки пустой корзины через попап
    protected ILocator EmptyCartPopupText => Page.Locator(".b-basket-popinfo-e-text:has-text('Ваша корзина невероятно пуста')");
    
    protected BasePage(IPage page)
    {
        Page = page;
    }
    
    // Навигация в отложенные
    public async Task GoToFavorites()
    {
        Logger.Info("Переход в отложенные товары");
        await FavoritesLink.ClickAsync();
        await WaitForPageLoad();
    }
    
    // Навигация в корзину
    /*public async Task GoToCart()
    {
        Logger.Info("Переход в корзину");
        await CartLink.ClickAsync();
        await WaitForPageLoad();
    }*/
    
    // Получение значений счетчиков
    public async Task<int> GetFavoriteCount()
    {
        try
        {
            // Ждем появления любого из возможных счетчиков
            await FavoriteCounter.WaitForAsync(new() { Timeout = 2000 });
            var countText = await FavoriteCounter.TextContentAsync();
            Logger.Debug($"Счетчик отложенных: '{countText}'");
            return ParseCount(countText);
        }
        catch (TimeoutException)
        {
            Logger.Debug("Счетчик отложенных не найден (пустой)");
            return 0;
        }
        //Лог
        catch (Exception ex)
        {
            Logger.Debug($"Не удалось получить счетчик: {ex.Message}");
            return 0;
        }
    }
    
    public async Task<int> GetCartCount()
    {
        try
        {
            var countText = await CartCounter.TextContentAsync();
            Logger.Debug($"Счетчик корзины: '{countText}'");
            return ParseCount(countText);
        }
        catch (Exception ex)
        {
            Logger.Debug($"Не удалось получить счетчик корзины: {ex.Message}");
            return 0;
        }
    }
    
    // Проверка пустой корзины через попап
    public async Task<bool> IsCartEmptyViaPopup()
    {
        try
        {
            await CartLink.HoverAsync();
            await Task.Delay(500);
            
            return await EmptyCartPopupText.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }
    
    
    private int ParseCount(string? countText)
    {
        if (string.IsNullOrWhiteSpace(countText))
            return 0;
            
        // Очистка от пробелов
        var cleaned = countText
            .Replace("&nbsp;", "")
            .Replace("\n", "")
            .Replace("\r", "")
            .Replace(" ", "")
            .Trim();
            
        return int.TryParse(cleaned, out var count) ? count : 0;
    }
    
    // Ожидания
    protected async Task WaitForElement(ILocator locator, string description)
    {
        Logger.Debug($"Ожидание элемента: {description}");
        await locator.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
    }
    
    protected async Task WaitForPageLoad()
    {
        await Page.WaitForLoadStateAsync();
    }
    
    // Скрины
    public async Task TakeScreenshot(string name)
    {
        var directory = "screenshots";
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);
            
        var path = Path.Combine(directory, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        await Page.ScreenshotAsync(new()
        {
            Path = path,
            FullPage = true
        });
        Logger.Info($"Скриншот сохранен: {path}");
    }
    
    // Проверка наличия элементов
    public async Task<bool> IsElementVisible(ILocator locator)
    {
        try
        {
            return await locator.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }
}