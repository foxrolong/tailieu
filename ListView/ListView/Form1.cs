using BaiThucHanhCoSoDuLieu;
using System;
using System.Data;
using System.Windows.Forms;

namespace ListView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            bntThem.Click -= bntThem_Click;
            bntThem.Click += bntThem_Click;

            bntXoa.Click -= bntXoa_Click;
            bntXoa.Click += bntXoa_Click;

            bntSua.Click -= bntSua_Click;
            bntSua.Click += bntSua_Click;

            bntHuy.Click -= bntHuy_Click;
            bntHuy.Click += bntHuy_Click;

            bntThoat.Click -= bntThoat_Click;
            bntThoat.Click += bntThoat_Click;

            dgvNV.CellClick -= dgvNV_CellClick;
            dgvNV.CellClick += dgvNV_CellClick;
        }

        ketnoi kn = new ketnoi();

        public void load()
        {
            kn.open();
            dgvNV.DataSource = kn.LayDuLieu("select * from NhanVien");
            kn.close();
        }

        public void loadPhongBan()
        {
            kn.open();
            cbPhongBan.DisplayMember = "MaPB";
            cbPhongBan.ValueMember = "MaPB";
            cbPhongBan.DataSource = kn.LayDuLieu("select * from PhongBan");
            kn.close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rbNam.Checked = true;
            loadPhongBan();
            load();
        }

        private void bntThem_Click(object sender, EventArgs e)
        {
            string ngaysinh = dtpNgaySinh.Value.ToString("yyyy-MM-dd");
            string gt = rbNam.Checked ? "Nam" : "Nữ";
            string sql = "insert into NhanVien values ('"
                + txtMaNV.Text.Trim() + "', N'"
                + txtHoTen.Text.Trim() + "', '"
                + ngaysinh + "', N'"
                + gt + "', N'"
                + txtDiaChi.Text.Trim() + "', '"
                + cbPhongBan.Text.Trim() + "')";

            kn.open();
            kn.xuly(sql);
            kn.close();
            load();
        }

        private void bntXoa_Click(object sender, EventArgs e)
        {
            string sql = "delete from NhanVien where MaNV = '" + txtMaNV.Text.Trim() + "'";

            kn.open();
            kn.xuly(sql);
            kn.close();
            load();
        }

        private void bntSua_Click(object sender, EventArgs e)
        {
            string ngaysinh = dtpNgaySinh.Value.ToString("yyyy-MM-dd");
            string gt = rbNam.Checked ? "Nam" : "Nữ";
            string sql = "update NhanVien set HotenNV = N'"
                + txtHoTen.Text.Trim() + "', NgaySinh = '"
                + ngaysinh + "', GioiTinh = N'"
                + gt + "', DiaChi = N'"
                + txtDiaChi.Text.Trim() + "', MaPB = '"
                + cbPhongBan.Text.Trim() + "' where MaNV = '"
                + txtMaNV.Text.Trim() + "'";

            kn.open();
            kn.xuly(sql);
            kn.close();
            load();
        }

        private void bntHuy_Click(object sender, EventArgs e)
        {
            txtMaNV.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            txtDiaChi.Text = "";
            rbNam.Checked = true;
            cbPhongBan.SelectedIndex = -1;
        }

        private void bntThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaNV.Text = dgvNV.CurrentRow.Cells[0].Value.ToString().Trim();
            txtHoTen.Text = dgvNV.CurrentRow.Cells[1].Value.ToString().Trim();
            dtpNgaySinh.Value = Convert.ToDateTime(dgvNV.CurrentRow.Cells[2].Value);
            string gt = dgvNV.CurrentRow.Cells[3].Value.ToString().Trim();
            rbNam.Checked = (gt == "Nam");
            rbNu.Checked = (gt == "Nữ");
            txtDiaChi.Text = dgvNV.CurrentRow.Cells[4].Value.ToString().Trim();
            cbPhongBan.Text = dgvNV.CurrentRow.Cells[5].Value.ToString().Trim();
        }
    }
}