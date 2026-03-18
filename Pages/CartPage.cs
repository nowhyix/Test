using Microsoft.Playwright;
using LabirintTests.Utils;
using LabirintTests.Config;

namespace LabirintTests.Pages;

public class CartPage : BasePage
{
    // Локаторы для страницы корзины
    private ILocator CartItemsContainer => Page.Locator(".b-bask-tab");
    private ILocator CartItems => Page.Locator(".cart-items .product, .b-bask-tab .product");
    
    // Кнопка "Перенести в отложенные" 
    private ILocator MoveToFavoritesButton => Page.Locator(".js-move-to-liked, .svg-move[data-title='Перенести в отложенные']").First;
    
    // Текст пустой корзины на странице
    private ILocator EmptyCartPageText => Page.Locator(".g-alttext-small.g-alttext-grey.g-alttext-head:has-text('Ваша корзина пуста')");
    
    public CartPage(IPage page) : base(page) { }
    
    public async Task<CartPage> Open()
    {
        Logger.Info("Открытие страницы корзины");
        await Page.GotoAsync($"{BrowserConfig.BaseUrl}/cart/");
        await WaitForPageLoad();
        return this;
    }
    
    public async Task<bool> IsEmpty()
    {
        // Проверяем пустую корзину по тексту на странице
        return await EmptyCartPageText.IsVisibleAsync();
    }
    /*
    public async Task<string?> GetEmptyCartMessage()
    {
        return await EmptyCartPageText.TextContentAsync();
    }*/
    
    public async Task<int> GetItemsCount()
    {
        // Если корзина пуста - возвращаем 0
        if (await IsEmpty())
            return 0;
            
        // Иначе считаем товары
        return await CartItems.CountAsync();
    }
    
}