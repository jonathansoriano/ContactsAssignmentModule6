namespace ContactsAssignmentModule6
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // MainPage is set to a new instance of NavigationPage, which is a page that provides navigation capabilities.
            // but the first page that is displayed within the NavigationPage is ContactDisplay, which is the main page of the application where the list of contacts is shown.
            MainPage = new NavigationPage(new ContactDisplay());
        }
    }
}
