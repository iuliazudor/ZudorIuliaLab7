using ZudorIuliaLab7.Data;
using ZudorIuliaLab7.Models;
namespace ZudorIuliaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;
    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await database.GetShopListsAsync();
    }
    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,
       object>
        {
            ["ShopList"] = new ShopList()
        });
    }
    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;
        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,
       object>
        {
            ["ShopList"] = slist
        });
    }

    async void OnSearchBarTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            collectionView.ItemsSource = await database.GetShopListsAsync();
        }
        else
        {
            collectionView.ItemsSource = await database.SearchShopListsAsync(e.NewTextValue);
        }
    }
}