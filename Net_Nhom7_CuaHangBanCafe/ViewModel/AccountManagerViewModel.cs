using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Net_Nhom7_CuaHangBanCafe.Model;

namespace Net_Nhom7_CuaHangBanCafe.ViewModel
{
    public class AccountManagerViewModel : BaseViewModel
    {
        private ObservableCollection<Account> _listAccount;
        public ObservableCollection<Account> ListAccount { get => _listAccount; set { _listAccount = value; OnPropertyChanged(nameof(ListAccount)); } }

        // Danh sách nhân viên dùng cho ComboBox gán tài khoản
        private ObservableCollection<NhanVien> _listNhanVien;
        public ObservableCollection<NhanVien> ListNhanVien { get => _listNhanVien; set { _listNhanVien = value; OnPropertyChanged(nameof(ListNhanVien)); } }

        private Account _selectedItem;
        public Account SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
                if (SelectedItem != null)
                {
                    Username = SelectedItem.Username;
                    Password = SelectedItem.Password;
                    IdNhanVien = SelectedItem.IdNhanVien;
                    PhanQuyen = SelectedItem.PhanQuyen;
                    IsEditMode = true; // Khóa Username lại khi đang chọn dòng để sửa
                }
            }
        }

        private string _username;
        public string Username { get => _username; set { _username = value; OnPropertyChanged(nameof(Username)); } }

        private string _password;
        public string Password { get => _password; set { _password = value; OnPropertyChanged(nameof(Password)); } }

        private int? _idNhanVien;
        public int? IdNhanVien { get => _idNhanVien; set { _idNhanVien = value; OnPropertyChanged(nameof(IdNhanVien)); } }

        private string _phanQuyen;
        public string PhanQuyen { get => _phanQuyen; set { _phanQuyen = value; OnPropertyChanged(nameof(PhanQuyen)); } }

        private bool _isEditMode;
        public bool IsEditMode { get => _isEditMode; set { _isEditMode = value; OnPropertyChanged(nameof(IsEditMode)); } }

        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ClearCommand { get; set; }

        public AccountManagerViewModel()
        {
            LoadData();
            Clear();
            AddCommand = new RelayCommand(p => Add(), p => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password));
            EditCommand = new RelayCommand(p => Edit(), p => SelectedItem != null);
            DeleteCommand = new RelayCommand(p => Delete(), p => SelectedItem != null);
            ClearCommand = new RelayCommand(p => Clear());
        }

        private void LoadData()
        {
            using (var db = new QuanLyCafeDbContext())
            {
                ListAccount = new ObservableCollection<Account>(db.Accounts.ToList());
                ListNhanVien = new ObservableCollection<NhanVien>(db.NhanViens.ToList());
            }
        }

        private void Clear()
        {
            Username = string.Empty;
            Password = string.Empty;
            IdNhanVien = null;
            PhanQuyen = "Staff";
            SelectedItem = null;
            IsEditMode = false;
        }

        private void Add()
        {
            using (var db = new QuanLyCafeDbContext())
            {
                if (db.Accounts.Any(x => x.Username == Username))
                {
                    MessageBox.Show("Username đã tồn tại!");
                    return;
                }
                var acc = new Account
                {
                    Username = Username,
                    Password = Password,
                    IdNhanVien = IdNhanVien,
                    PhanQuyen = PhanQuyen
                };
                db.Accounts.Add(acc);
                db.SaveChanges();
            }
            LoadData();
            Clear();
            MessageBox.Show("Thêm thành công!");
        }

        private void Edit()
        {
            if (SelectedItem == null) return;
            using (var db = new QuanLyCafeDbContext())
            {
                var acc = db.Accounts.FirstOrDefault(x => x.Username == SelectedItem.Username);
                if (acc != null)
                {
                    acc.Password = Password;
                    acc.IdNhanVien = IdNhanVien;
                    acc.PhanQuyen = PhanQuyen;
                    db.SaveChanges();
                }
            }
            LoadData();
            MessageBox.Show("Cập nhật thành công!");
        }

        private void Delete()
        {
            if (SelectedItem == null) return;
            var result = MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                using (var db = new QuanLyCafeDbContext())
                {
                    var acc = db.Accounts.FirstOrDefault(x => x.Username == SelectedItem.Username);
                    if (acc != null)
                    {
                        db.Accounts.Remove(acc);
                        db.SaveChanges();
                    }
                }
                LoadData();
                Clear();
            }
        }
    }
}