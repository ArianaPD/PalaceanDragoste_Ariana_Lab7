using PalaceanDragoste_Ariana_Lab7.Data;
using PalaceanDragoste_Ariana_Lab7.Models;

namespace PalaceanDragoste_Ariana_Lab7;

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
        collectionView.ItemsSource = await database.SearchShopListsAsync(searchBar.Text ?? string.Empty);
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        collectionView.ItemsSource = await database.SearchShopListsAsync(e.NewTextValue ?? string.Empty);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}