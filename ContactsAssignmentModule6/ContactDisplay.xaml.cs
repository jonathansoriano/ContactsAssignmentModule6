namespace ContactsAssignmentModule6;

public partial class ContactDisplay : ContentPage
{
    // Instantiate the list of contact groups
    public List<ContactGroup> contacts = new List<ContactGroup>();
	public ContactDisplay()
	{
		InitializeComponent();

        // Populate the list of contact groups with sample data
        contacts.Add(
			new ContactGroup("A", new List<Contact>
			{
				new Contact() { Name = "Adam Smith", ImageName = "bowlheadman.png",Email = "adamsmith@email.com", PhoneNumber = "111-111-1111", Description = "Electrician at Electro Co." },
				new Contact() { Name = "Alice Johnson", ImageName = "longhairlady.png",Email = "alicesmith@email.com", PhoneNumber = "222-222-2222", Description = "Graphic Designer at Design Studio." },
				new Contact() { Name = "Andrew Brown", ImageName = "shorthairman.png",Email = "andrewbrown@email.com", PhoneNumber = "333-333-3333", Description = "Software Engineer at Tech Solutions." },
				new Contact() { Name = "Amanda Davis", ImageName = "longhairlady.png",Email = "amandadavis@email.com", PhoneNumber = "444-444-4444", Description = "Marketing Manager at MarketPro." },
				new Contact() { Name = "Anthony Wilson", ImageName = "shorthairman.png",Email = "anthonywilson@email.com", PhoneNumber = "555-555-5555", Description = "Financial Analyst at FinanceCorp." }
            }));
        contacts.Add(
            new ContactGroup("B", new List<Contact>
            {
                new Contact() { Name = "Bill Smith", ImageName = "bowlheadman.png",Email = "billsmith@email.com", PhoneNumber = "111-111-1111", Description = "Electrician at Electro Co." },
                new Contact() { Name = "Brad Johnson", ImageName = "shorthairman.png",Email = "bradsmith@email.com", PhoneNumber = "222-222-2222", Description = "Graphic Designer at Design Studio." },
                new Contact() { Name = "Brody Brown", ImageName = "bowlheadman.png",Email = "brodybrown@email.com", PhoneNumber = "333-333-3333", Description = "Software Engineer at Tech Solutions." },
                new Contact() { Name = "Bri Davis", ImageName = "shorthairlady.png",Email = "bridavis@email.com", PhoneNumber = "444-444-4444", Description = "Marketing Manager at MarketPro." },
                new Contact() { Name = "Brandon Wilson", ImageName = "bowlheadman.png",Email = "brandonwilson@email.com", PhoneNumber = "555-555-5555", Description = "Financial Analyst at FinanceCorp." }
            }));
        contacts.Add(
            new ContactGroup("C", new List<Contact>
            {
                new Contact() { Name = "Cam Smith", ImageName = "bowlheadman.png",Email = "camsmith@email.com", PhoneNumber = "111-111-1111", Description = "Electrician at Electro Co." },
                new Contact() { Name = "Casey Johnson",ImageName = "shorthairlady.png", Email = "caseysmith@email.com", PhoneNumber = "222-222-2222", Description = "Graphic Designer at Design Studio." },
                new Contact() { Name = "Cathy Brown", ImageName = "longhairlady.png",Email = "cathybrown@email.com", PhoneNumber = "333-333-3333", Description = "Software Engineer at Tech Solutions." },
                new Contact() { Name = "Caitlin Davis",ImageName = "shorthairlady.png", Email = "Catlindavis@email.com", PhoneNumber = "444-444-4444", Description = "Marketing Manager at MarketPro." },
                new Contact() { Name = "Carl Wilson", ImageName = "shorthairman.png",Email = "carlwilson@email.com", PhoneNumber = "555-555-5555", Description = "Financial Analyst at FinanceCorp." }
            }));

        // Use CollectionView's ItemsSource property to bind the list of contact groups to the CollectionView
        CvContacts.ItemsSource = contacts;
    }

    private void CvContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Get the selected contact from the CollectionView and Cast it to a Contact object. and pass the selected contact as a parameter. Finally, set the SelectedItem property of the CollectionView to null to deselect the item.
        var selectedContact = e.CurrentSelection.FirstOrDefault() as Contact;
        // If the cast is unsuccessful, exit the method without performing any action.
        if (selectedContact == null) return;
        // Otherwise, navigate to the ContactDetails page, passing the selected contact as a parameter.
        Navigation.PushAsync(new ContactDetails(selectedContact));
        // Deselect the item in the CollectionView by setting the SelectedItem property to null.
        ((CollectionView)sender).SelectedItem = null;
    }
}