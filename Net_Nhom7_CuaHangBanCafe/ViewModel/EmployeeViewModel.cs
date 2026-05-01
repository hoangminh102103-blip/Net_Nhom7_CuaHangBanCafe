using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Net_Nhom7_CuaHangBanCafe.Model;

namespace Net_Nhom7_CuaHangBanCafe.ViewModel
{
    public class EmployeeViewModel : BaseViewModel
    {
        private ObservableCollection<NhanVien> _listEmployee;
        public ObservableCollection<NhanVien> ListEmployee
        {
            get => _listEmployee;
            set { _listEmployee = value; OnPropertyChanged(nameof(ListEmployee)); }
        }

        // Lấy nhân viên đang được chọn trên DataGrid
        private NhanVien _selectedItem;
        public NhanVien SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
                if (SelectedItem != null)
                {
                    // Khi click vào 1 dòng, đổ dữ liệu lên các ô TextBox
                    TenNhanVien = SelectedItem.TenNhanVien;
                    Sdt = SelectedItem.Sdt;
                    ChucVu = SelectedItem.ChucVu;
                    NgaySinh = SelectedItem.NgaySinh.HasValue
                       ? SelectedItem.NgaySinh.Value.ToDateTime(TimeOnly.MinValue)
                       : (DateTime?)null;
                    TrangThai = SelectedItem.TrangThai;
                }
            }
        }

        // Các thuộc tính Binding với các ô nhập liệu
        private string _tenNhanVien;
        public string TenNhanVien
        {
            get => _tenNhanVien;
            set { _tenNhanVien = value; OnPropertyChanged(nameof(TenNhanVien)); }
        }

        private string _sdt;
        public string Sdt
        {
            get => _sdt;
            set { _sdt = value; OnPropertyChanged(nameof(Sdt)); }
        }

        private string _chucVu;
        public string ChucVu
        {
            get => _chucVu;
            set { _chucVu = value; OnPropertyChanged(nameof(ChucVu)); }
        }

        private DateTime? _ngaySinh;
        public DateTime? NgaySinh
        {
            get => _ngaySinh;
            set { _ngaySinh = value; OnPropertyChanged(nameof(NgaySinh)); }
        }

        private string _trangThai;
        public string TrangThai
        {
            get => _trangThai;
            set { _trangThai = value; OnPropertyChanged(nameof(TrangThai)); }
        }

        // Các Command chức năng
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ClearCommand { get; set; }

        public EmployeeViewModel()
        {
            LoadData();

            AddCommand = new RelayCommand(p => Add(), p => CanAdd());
            EditCommand = new RelayCommand(p => Edit(), p => SelectedItem != null);
            DeleteCommand = new RelayCommand(p => Delete(), p => SelectedItem != null);
            ClearCommand = new RelayCommand(p => Clear());
        }

        private void LoadData()
        {
            using (var db = new QuanLyCafeDbContext())
            {
                ListEmployee = new ObservableCollection<NhanVien>(db.NhanViens.ToList());
            }
        }

        private void Clear()
        {
            TenNhanVien = string.Empty;
            Sdt = string.Empty;
            ChucVu = string.Empty;
            NgaySinh = null;
            TrangThai = string.Empty;
            SelectedItem = null;
        }

        private bool CanAdd()
        {
            return !string.IsNullOrWhiteSpace(TenNhanVien) && !string.IsNullOrWhiteSpace(ChucVu);
        }

        private void Add()
        {
            using (var db = new QuanLyCafeDbContext())
            {
                var newEmp = new NhanVien
                {
                    TenNhanVien = TenNhanVien,
                    Sdt = Sdt,
                    ChucVu = ChucVu,
                    NgaySinh = NgaySinh.HasValue
                           ? DateOnly.FromDateTime(NgaySinh.Value)
                           : (DateOnly?)null,
                    TrangThai = string.IsNullOrWhiteSpace(TrangThai) ? "Đang làm việc" : TrangThai
                };
                db.NhanViens.Add(newEmp);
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
                var emp = db.NhanViens.Find(SelectedItem.Id);
                if (emp != null)
                {
                    emp.TenNhanVien = TenNhanVien;
                    emp.Sdt = Sdt;
                    emp.ChucVu = ChucVu;
                    emp.NgaySinh = NgaySinh.HasValue
                   ? DateOnly.FromDateTime(NgaySinh.Value)
                   : (DateOnly?)null;
                    emp.TrangThai = TrangThai;
                    db.SaveChanges();
                }
            }
            LoadData();
            MessageBox.Show("Cập nhật thành công!");
        }

        private void Delete()
        {
            if (SelectedItem == null) return;
            var result = MessageBox.Show($"Bạn có chắc muốn xóa nhân viên {SelectedItem.TenNhanVien}?", "Xác nhận", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                using (var db = new QuanLyCafeDbContext())
                {
                    var emp = db.NhanViens.Find(SelectedItem.Id);
                    if (emp != null)
                    {
                        db.NhanViens.Remove(emp);
                        db.SaveChanges();
                    }
                }
                LoadData();
                Clear();
                MessageBox.Show("Xóa thành công!");
            }
        }
    }
}