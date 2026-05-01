using System.Linq;
using System.Windows;
using System.Windows.Input;
using Net_Nhom7_CuaHangBanCafe.Model;

namespace Net_Nhom7_CuaHangBanCafe.ViewModel
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }

        public ICommand LoginCommand { get; set; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(p => Login(), p => !string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password));
        }

        private void Login()
        {
            using (var db = new QuanLyCafeDbContext())
            {
                var acc = db.Accounts.FirstOrDefault(x => x.Username == Username && x.Password == Password);
                if (acc != null)
                {
                    ErrorMessage = string.Empty;
                    MessageBox.Show($"Đăng nhập thành công! Quyền: {acc.PhanQuyen}", "Thông báo");
                    // Tạm thời hiển thị MessageBox. Logic ẩn hiện Sidebar theo quyền sẽ xử lý sau.
                }
                else
                {
                    ErrorMessage = "Sai tài khoản hoặc mật khẩu!";
                }
            }
        }
    }
}