using Microsoft.Playwright;
using LabirintTests.Utils;
using LabirintTests.Config;  

namespace LabirintTests.Pages;

public class FavoritesPage : BasePage
{
    // Для кнопок удаления
    private ILocator RemoveButtons => Page.Locator(@"
        a.icon-fave.active[data-tooltip_title='Убрать'],
        a.js-deferred-remove,
        a[data-tooltip_title='Убрать']");
    
    // Для товаров в списке
    private ILocator FavoriteItems => Page.Locator(".product, .products-row .product");
    
    // Для пустой страницы избранного
    private ILocator EmptyStateMessage => Page.Locator(".content-default.read-area span");
    
    public FavoritesPage(IPage page) : base(page) { }
    
    public async Task<FavoritesPage> Open()
    {
        Logger.Info("Открытие страницы отложенных товаров");
        await Page.GotoAsync($"{BrowserConfig.BaseUrl}/cabinet/putorder/");
        await WaitForPageLoad();
        return this;
    }
    
    public async Task<bool> IsEmpty()
    {
        // Есть ли товары
        var itemsCount = await FavoriteItems.CountAsync();
        
        // Если нет - проверяем наличие текста пустой страницы
        if (itemsCount == 0)
        {
            var emptyMessageVisible = await EmptyStateMessage.IsVisibleAsync();
            return emptyMessageVisible; // Если виден текст - значит страница пуста
        }
        
        return false; // Есть товары - не пусто
    }
    
    public async Task<string?> GetEmptyStateText()
    {
        try
        {
            // Ждем появления элемента
            await EmptyStateMessage.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
            var text = await EmptyStateMessage.TextContentAsync();
            Logger.Debug($"Текст пустой страницы: '{text}'");
            return text?.Trim();
        }
        catch (Exception ex)
        {
            Logger.Debug($"Не удалось получить текст пустой страницы: {ex.Message}");
            return null;
        }
    }
    
    public async Task<int> GetFavoritesCount()
    {
        return await FavoriteItems.CountAsync();
    }
    
    public async Task<FavoritesPage> RemoveFirstItem()
    {
        Logger.Info("Удаление первого товара из отложенных");
        
        await Page.WaitForSelectorAsync(".product-icons", new() { Timeout = BrowserConfig.ElementTimeout });
        
        if (await GetFavoritesCount() > 0)
        {
            await RemoveButtons.First.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
            
            var bookId = await RemoveButtons.First.GetAttributeAsync("data-id_book");
            Logger.Debug($"Удаляем книгу с ID: {bookId}");
            
            await RemoveButtons.First.ClickAsync();
            
            await WaitForPageLoad();
            
            await Task.Delay(1000);
        }
        return this;
    }
    
    public async Task<FavoritesPage> RemoveItem(int index)
    {
        Logger.Info($"Удаление товара #{index} из отложенных");
        
        if (await GetFavoritesCount() > index)
        {
            var removeButton = RemoveButtons.Nth(index);
            await removeButton.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
            await removeButton.ClickAsync();
            await WaitForPageLoad();
            await Task.Delay(1000);
        }
        return this;
    }
    
    public async Task<FavoritesPage> AddFirstToCart()
    {
        Logger.Info("Добавление первого товара из отложенных в корзину");
        
        await Page.WaitForSelectorAsync(".product-icons", new() { Timeout = BrowserConfig.ElementTimeout });
        
        if (await GetFavoritesCount() > 0)
        {
            // Ищем кнопку "в корзину" 
            var addToCartButton = Page.Locator("a.btn.buy-link.btn-primary").First;
            await addToCartButton.WaitForAsync(new() { Timeout = BrowserConfig.ElementTimeout });
            await addToCartButton.ClickAsync();
            
            await WaitForPageLoad();
            await Task.Delay(2000);
        }
        return this;
    }
    
    public async Task<List<string>> GetProductTitles()
    {
        var titles = new List<string>();
        var products = FavoriteItems;
        var count = await products.CountAsync();
        
        for (int i = 0; i < count; i++)
        {
            var title = await products.Nth(i).Locator(".product-title-link, .product-card__name").TextContentAsync();
            if (title != null)
                titles.Add(title.Trim());
        }
        
        return titles;
    }
}