namespace WpfApp1.Model
{
    public class Contact
    {
        public string Name { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public Contact()
        {
        }

        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
    }
}