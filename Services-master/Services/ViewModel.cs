using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Services;
using WpfApp1.Model;

namespace WpfApp1
{
    public class ViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;

        private string _name = string.Empty;
        private string _phone = string.Empty;
        private Contact? _selectedContact;

        public ObservableCollection<Contact> Contacts { get; }

        public ICommand AddCommand { get; }

        public ICommand DeleteCommand { get; }

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public string Phone
        {
            get
            {
                return _phone;
            }
            set
            {
                _phone = value;
                OnPropertyChanged();
            }
        }

        public Contact? SelectedContact
        {
            get
            {
                return _selectedContact;
            }
            set
            {
                _selectedContact = value;
                OnPropertyChanged();
            }
        }

        // Constructor Injection:
        // IDialogService передаётся во ViewModel через конструктор.
        // Благодаря этому ViewModel не зависит напрямую от MessageBox.
        public ViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;

            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact);
            DeleteCommand = new RelayCommand(DeleteContact);
        }

        private void AddContact()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                _dialogService.ShowWarning("Введите имя контакта.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Phone))
            {
                _dialogService.ShowWarning("Введите номер телефона.");
                return;
            }

            bool isDuplicate = Contacts.Any(contact => contact.Phone == Phone);

            if (isDuplicate)
            {
                _dialogService.ShowWarning("Контакт с таким номером телефона уже существует!");
                return;
            }

            var contact = new Contact(Name, Phone);

            Contacts.Add(contact);

            _dialogService.ShowInfo("Контакт успешно добавлен!");

            Name = string.Empty;
            Phone = string.Empty;
        }

        private void DeleteContact()
        {
            if (SelectedContact is null)
            {
                _dialogService.ShowWarning("Выберите контакт для удаления.");
                return;
            }

            Contact contactToDelete = SelectedContact;

            bool confirmed = _dialogService.ShowConfirmation(
                "Вы действительно хотите удалить выбранный контакт?");

            if (!confirmed)
            {
                return;
            }

            Contacts.Remove(contactToDelete);
            SelectedContact = null;
        }
    }
}