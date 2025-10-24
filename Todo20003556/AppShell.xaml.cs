using Todo20003556.Views;

namespace Todo20003556
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
			Routing.RegisterRoute(nameof(TodoItemPage), typeof(TodoItemPage));
		}
    }
}
