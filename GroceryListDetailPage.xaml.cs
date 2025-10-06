namespace Parcial_2;

public partial class GroceryListDetailPage : ContentPage
{
    private readonly GroceryListEntity _list;
    private List<GroceryItemEntity> _items = new();

    public GroceryListDetailPage(GroceryListEntity selectedList)
    {
        InitializeComponent();
        _list = selectedList;
        TitleLabel.Text = _list.Title;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadItemsAsync();
    }

    private async Task LoadItemsAsync()
    {
        _items = await DatabaseService.GetItemsAsync(_list.Id);
        ItemsCollection.ItemsSource = _items;
    }

    private async void OnAddItemClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Nuevo ítem", "¿Qué vas a comprar?");
        if (string.IsNullOrWhiteSpace(name)) return;

        string qty = await DisplayPromptAsync("Cantidad", "¿Cuánto? (ej: 2 kg, 3 u, 1 lt)");
        if (qty is null) qty = "";

        await DatabaseService.AddItemAsync(_list.Id, name, qty);
        await LoadItemsAsync();
    }

    private async void OnDeleteCheckedClicked(object sender, EventArgs e)
    {
        int removed = await DatabaseService.DeleteCheckedItemsAsync(_list.Id);
        if (removed > 0)
            await DisplayAlert("Listo", $"Eliminados {removed} ítems tachados.", "OK");
        await LoadItemsAsync();
    }

    private async void OnCheckChanged(object sender, CheckedChangedEventArgs e)
    {
        // Solo guardamos el cambio; el tachado lo hace el DataTrigger del XAML
        if (sender is CheckBox chk && chk.BindingContext is GroceryItemEntity item)
        {
            item.IsChecked = e.Value;
            await DatabaseService.UpdateItemAsync(item);
            // No recargamos ni reordenamos -> estable, sin tironeos
        }
    }

    private async void OnEditItemClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is GroceryItemEntity item)
        {
            string newName = await DisplayPromptAsync("Editar ítem", "Nombre:", initialValue: item.Name);
            if (newName == null) return; // canceló

            string newQty = await DisplayPromptAsync("Editar ítem", "Cantidad:", initialValue: item.Quantity);
            if (newQty == null) newQty = "";

            item.Name = newName;
            item.Quantity = newQty;

            await DatabaseService.UpdateItemAsync(item);
            await LoadItemsAsync();
        }
    }
}
