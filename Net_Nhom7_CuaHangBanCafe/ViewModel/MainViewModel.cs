using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Net_Nhom7_CuaHangBanCafe.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        private object _currentChildView;
        public object CurrentChildView
        {
            get => _currentChildView;
            set
            {
                _currentChildView = value;
                OnPropertyChanged(nameof(CurrentChildView)); 
            }
        }

        public ICommand ShowAdminDashboardCommand { get; set; }
        public ICommand ShowEmployeeCommand { get; set; }
        public ICommand ShowAccountManagerCommand { get; set; }
        public ICommand ShowLoginCommand { get; set; }

        public MainViewModel()
        {
            // Viết ngắn gọn đúng chuẩn
            ShowAdminDashboardCommand = new RelayCommand(p => CurrentChildView = new AdminDashboardViewModel());
            ShowEmployeeCommand = new RelayCommand(p => CurrentChildView = new EmployeeViewModel());
            ShowAccountManagerCommand = new RelayCommand(p => CurrentChildView = new AccountManagerViewModel());
            ShowLoginCommand = new RelayCommand(p => CurrentChildView = new LoginViewModel());

            // Mặc định khởi chạy
            CurrentChildView = new LoginViewModel();
        }
    }
}