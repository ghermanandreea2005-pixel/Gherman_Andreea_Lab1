using Gherman_Andreea_Lab7.Data;
using Gherman_Andreea_Lab7.Models;

namespace Gherman_Andreea_Lab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;
    string searchText = string.Empty;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Se execută de fiecare dată când pagina devine vizibilă,
    // deci și la revenirea din pagina ListPage.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListsAsync();
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        searchText = e.NewTextValue ?? string.Empty;
        await LoadListsAsync();
    }

    async Task LoadListsAsync()
    {
        collectionView.ItemsSource = string.IsNullOrWhiteSpace(searchText)
            ? await database.GetShopListsAsync()
            : await database.SearchShopListsAsync(searchText);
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

        // deselectăm elementul, ca aceeași listă să poată fi aleasă din nou
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}
