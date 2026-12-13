using SQLite;
using PalaceanDragoste_Ariana_Lab7.Data;
using PalaceanDragoste_Ariana_Lab7.Models;

namespace PalaceanDragoste_Ariana_Lab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlert("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        if (slist.Budget <= 0)
        {
            await DisplayAlert("Buget invalid",
                "Introduceți un buget pozitiv (mai mare decât 0).", "OK");
            return;
        }

        slist.Date = DateTime.Now;

        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            await DisplayAlert("Eroare",
                "Există deja o listă cu această descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlert("Confirmare",
                $"Ștergeți lista {slist.Description}?", "Da", "Nu");
            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}