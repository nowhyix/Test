using FluentAssertions;
using LabirintTests.Utils;
using NUnit.Framework;

namespace LabirintTests.Tests;

[TestFixture]
[Order(1)]
public class FavoritesTests : BaseTest
{
    private const string SearchQuery = "война и мир";
    private const string ExpectedEmptyStateText = 
        "Отложите интересные вам товары, чтобы принять решение о покупке позднее или найти их быстрее.";
    
    [Test]
    [Order(1)]
    [Category("smoke")]
    [Description("TC-01: Добавление товара в отложенные из поиска")]
    public async Task AddToFavoritesFromSearch()
    {
        var initialCount = await BasePage.GetFavoriteCount();
        
        await SearchPage.Open();
        await SearchPage.Search(SearchQuery);
        await SearchPage.AddFirstToFavorites();
        
        var newCount = await BasePage.GetFavoriteCount();
        Assert.That(newCount, Is.EqualTo(initialCount + 1), 
            "счетчик отложенных должен увеличиться на 1");
    }
    
    [Test]
    [Order(2)]
    [Category("smoke")]
    [Description("TC-02: Добавление товара в отложенные из карточки товара")]
    public async Task AddToFavoritesFromProductPage()
    {
        var initialCount = await BasePage.GetFavoriteCount();
        
        await SearchPage.Open();
        await SearchPage.Search(SearchQuery);
        await SearchPage.ClickOnFirstProduct();
        await ProductPage.AddToFavorites(); 
        
        var newCount = await BasePage.GetFavoriteCount();
        Assert.That(newCount, Is.EqualTo(initialCount + 1), 
            "счетчик отложенных должен увеличиться на 1");
    }
    
    [Test]
    [Order(3)]
    [Category("smoke")]
    [Description("TC-03: Добавление товара в отложенные из списка каталога")]
    public async Task AddToFavoritesFromCatalog()
    {
        var initialCount = await BasePage.GetFavoriteCount();
        
        await SearchPage.Open();
    
        // Раздел "Книги"
        await CatalogPage.OpenBooksSection();
    
        // Добавляем 1 товар 
        await CatalogPage.AddFirstProductToFavorites();

        await Task.Delay(2000);
    
        var newCount = await BasePage.GetFavoriteCount();
        Assert.That(newCount, Is.EqualTo(initialCount + 1), 
            "счетчик отложенных должен увеличиться на 1");
    }
    
    [Test]
    [Order(4)]
    [Category("smoke")]
    [Description("TC-04: Удаление товара со страницы отложенных товаров")]
    public async Task RemoveFromFavorites()
    {
        //Подготовка
        await SearchPage.Open();
        await SearchPage.Search(SearchQuery);
        await SearchPage.AddFirstToFavorites();
        
        await Task.Delay(2000);
    
        var beforeCount = await BasePage.GetFavoriteCount();
        beforeCount.Should().BeGreaterThan(0, "перед удалением должен быть хотя бы 1 товар");
    
        // Открываем страницу отложенных и удаляем 
        await FavoritesPage.Open();
        await FavoritesPage.RemoveFirstItem();
        
        await Task.Delay(3000);
    
        var afterCount = await BasePage.GetFavoriteCount();
        Assert.That(afterCount, Is.EqualTo(beforeCount - 1), 
            "счетчик отложенных должен уменьшиться на 1");
    }
    
    [Test]
    [Order(5)]
    [Description("TC-05: Проверка пустого состояния страницы отложенных")]
    public async Task VerifyEmptyState()
    {
        await FavoritesPage.Open();
    
        // Проверяем, что страница пуста
        var isEmpty = await FavoritesPage.IsEmpty();
        Assert.That(isEmpty, Is.True, "страница отложенных должна быть пуста");
    
        // Получаем текст заглушки
        var emptyText = await FavoritesPage.GetEmptyStateText();
        Assert.That(emptyText, Does.Contain("Отложите интересные вам товары"), 
            "должен отображаться корректный текст заглушки");
    }
    
    [Test]
    [Order(6)]
    [Category("smoke")]
    [Description("TC-06: Добавление товара в корзину со страницы отложенных")]
    public async Task AddToCartFromFavorites()
    {
        var initialCartCount = await BasePage.GetCartCount();
        
        await SearchPage.Open();
        await SearchPage.Search(SearchQuery);
        await SearchPage.AddFirstToFavorites();
        
        await FavoritesPage.Open();
        await FavoritesPage.AddFirstToCart();
        
        await Task.Delay(5000);
        
        var newCartCount = await BasePage.GetCartCount();
        Assert.That(newCartCount, Is.EqualTo(initialCartCount + 1), 
            "счетчик корзины должен увеличиться на 1");
        
        var favoritesCount = await FavoritesPage.GetFavoritesCount();
        Assert.That(favoritesCount, Is.GreaterThan(0), 
            "товар должен остаться в отложенных");
    }
}