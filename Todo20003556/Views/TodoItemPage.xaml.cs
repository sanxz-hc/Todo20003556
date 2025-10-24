using Todo20003556.Data;
using Todo20003556.Models;

namespace Todo20003556.Views;

[QueryProperty("Item", "Item")]
public partial class TodoItemPage : ContentPage
{
	TodoItem item;
	public TodoItem Item
	{
		get => BindingContext as TodoItem;
		set => BindingContext = value;
	}
	TodoItemDatabase database;
	public TodoItemPage(TodoItemDatabase todoItemDatabase)
	{
		InitializeComponent();
		database = todoItemDatabase;
	}

	public async void Button_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(Item.Name))
		{
			await DisplayAlert("Name Required", "Please enter a name for the todo item", "ok");
			return;
		}
		await database.SaveItemAsync(Item);
		await Shell.Current.GoToAsync("..");
	}

	public async void Button_Clicked_1(object sender, EventArgs e)
	{
		if (Item.ID == 0)
			return;
		await database.DeleteItemAsync(Item);
		await Shell.Current.GoToAsync("..");

	}

	public async void Button_Clicked_2(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
}
