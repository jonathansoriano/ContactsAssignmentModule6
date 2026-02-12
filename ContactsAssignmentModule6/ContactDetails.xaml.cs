namespace ContactsAssignmentModule6;

public partial class ContactDetails : ContentPage
{
	
	public ContactDetails(Contact contact)
	{
		InitializeComponent();
		ContactImage.Source = contact.ImageName;
        LblName.Text = contact.Name;
		LblEmail.Text = contact.Email;
		LblPhoneNumber.Text = contact.PhoneNumber;
		LblDescription.Text = contact.Description;

    }
}