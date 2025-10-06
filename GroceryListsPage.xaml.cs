namespace Parcial_2;

public partial class GroceryListsPage : ContentPage
{
    private List<GroceryListEntity> _lists = new();

    public GroceryListsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListsAsync();
    }

    private async Task LoadListsAsync()
    {
        _lists = await DatabaseService.GetListsAsync();
        ListsCollection.ItemsSource = _lists;
    }

    private async void OnAddListClicked(object sender, EventArgs e)
    {
        string title = await DisplayPromptAsync("Nueva lista", "Poné un título (opcional):");
        await DatabaseService.AddListAsync(title);
        await LoadListsAsync();
    }

    private async void OnOpenListClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is GroceryListEntity list)
        {
            await Navigation.PushAsync(new GroceryListDetailPage(list));
        }
    }

    private async void OnDeleteListClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is GroceryListEntity list)
        {
            bool confirm = await DisplayAlert("Eliminar lista",
                $"¿Seguro que querés borrar la lista '{list.Title}'?",
                "Sí", "No");

            if (confirm)
            {
                await DatabaseService.DeleteListAsync(list.Id);
                await LoadListsAsync();
            }
        }
    }
}
