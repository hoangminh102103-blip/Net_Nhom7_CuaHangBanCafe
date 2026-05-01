using System.Linq;
using Net_Nhom7_CuaHangBanCafe.Model;

namespace Net_Nhom7_CuaHangBanCafe.ViewModel
{
    public class AdminDashboardViewModel : BaseViewModel
    {
        private int _tongNhanVien;
        public int TongNhanVien { get => _tongNhanVien; set { _tongNhanVien = value; OnPropertyChanged(nameof(TongNhanVien)); } }

        private int _tongSanPham;
        public int TongSanPham { get => _tongSanPham; set { _tongSanPham = value; OnPropertyChanged(nameof(TongSanPham)); } }

        private int _soBanCoKhach;
        public int SoBanCoKhach { get => _soBanCoKhach; set { _soBanCoKhach = value; OnPropertyChanged(nameof(SoBanCoKhach)); } }

        public AdminDashboardViewModel()
        {
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            using (var db = new QuanLyCafeDbContext())
            {
                TongNhanVien = db.NhanViens.Count();
                TongSanPham = db.SanPhams.Count();
                SoBanCoKhach = db.TableFoods.Count(x => x.TrangThai == "Có khách");
            }
        }
    }
}