using KT_Lai.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KT_Lai.Models;

namespace KT_Lai
{
    public partial class Form1 : Form
    {
        private Model1 context = new Model1();
        private bool isEditing = false;
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadLoaiSP();
            LoadSanPham();
            UpdateButtonState();
        }
        private void LoadLoaiSP()
        {
            var list = context.LoaiSPs.ToList();
            cboLoaiSP.DataSource = list;
            cboLoaiSP.DisplayMember = "TenLoai";
            cboLoaiSP.ValueMember = "MaLoai";
        }

        private void LoadSanPham()
        {
            
            lvSanpham.Items.Clear();
                var list = context.Sanphams.ToList();
            MessageBox.Show("Số loại SP: " + list.Count);
            foreach (var sp in list)
                {
                    var item = new ListViewItem(sp.MaSP);
                    item.SubItems.Add(sp.TenSP);
                    item.SubItems.Add(sp.Ngaynhap.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(sp.LoaiSP.TenLoai);
                    item.Tag = sp;
                    lvSanpham.Items.Add(item);
                }
            
        }

        private void UpdateButtonState()
        {
            btnLuu.Enabled = isEditing;
            btnKLu.Enabled = isEditing;
            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing && lvSanpham.SelectedItems.Count > 0;
            btnXoa.Enabled = !isEditing && lvSanpham.SelectedItems.Count > 0;
            btnThoat.Enabled = !isEditing;

            txtMaSP.Enabled = isEditing;
            txtTenSP.Enabled = isEditing;
            dtNgaynhap.Enabled = isEditing;
            cboLoaiSP.Enabled = isEditing;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            isEditing = true;
            UpdateButtonState();
            txtMaSP.Clear();
            txtTenSP.Clear();
            dtNgaynhap.Value = DateTime.Now;
            if (cboLoaiSP.Items.Count > 0)
                cboLoaiSP.SelectedIndex = 0;
            txtMaSP.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (lvSanpham.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isEditing = true;
            UpdateButtonState();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (lvSanpham.SelectedItems.Count == 0) return;

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var sp = (Sanpham)lvSanpham.SelectedItems[0].Tag;
                context.Sanphams.Remove(sp);
                context.SaveChanges();
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSanPham();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text) ||
                string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSP = txtMaSP.Text.Trim().ToUpper();
            if (maSP.Length > 6)
            {
                MessageBox.Show("Mã SP tối đa 6 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = context.Sanphams.FirstOrDefault(sp => sp.MaSP == maSP);

            if (!isEditing)
            {
                // Không xảy ra vì đã kiểm soát trạng thái
                return;
            }

            if (existing != null && !lvSanpham.SelectedItems.Cast<ListViewItem>().Any(item => ((Sanpham)item.Tag).MaSP == maSP))
            {
                MessageBox.Show("Mã sản phẩm đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing == null)
            {
                // Thêm mới
                var sp = new Sanpham
                {
                    MaSP = maSP,
                    TenSP = txtTenSP.Text.Trim(),
                    Ngaynhap = dtNgaynhap.Value,
                    MaLoai = cboLoaiSP.SelectedValue.ToString()
                };
                context.Sanphams.Add(sp);
                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Cập nhật
                existing.TenSP = txtTenSP.Text.Trim();
                existing.Ngaynhap = dtNgaynhap.Value;
                existing.MaLoai = cboLoaiSP.SelectedValue.ToString();
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            context.SaveChanges();
            LoadSanPham();
            isEditing = false;
            UpdateButtonState();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            isEditing = false;
            if (lvSanpham.SelectedItems.Count > 0)
            {
                lvSanpham_SelectedIndexChanged(null, null);
            }
            else
            {
                txtMaSP.Clear();
                txtTenSP.Clear();
            }
            UpdateButtonState();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (isEditing)
            {
                var result = MessageBox.Show("Dữ liệu chưa lưu. Bạn có muốn thoát?", "Cảnh báo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No) return;
            }
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tenTim = txtTimKiem.Text.Trim().ToLower();
            lvSanpham.Items.Clear();
            var list = context.Sanphams.ToList();

            foreach (var sp in list)
            {
                if (string.IsNullOrEmpty(tenTim) || sp.TenSP.ToLower().Contains(tenTim))
                {
                    var item = new ListViewItem(sp.MaSP);
                    item.SubItems.Add(sp.TenSP);
                    item.SubItems.Add(sp.Ngaynhap.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(sp.LoaiSP.TenLoai);
                    item.Tag = sp;
                    lvSanpham.Items.Add(item);
                }
            }
        }

        private void lvSanpham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSanpham.SelectedItems.Count > 0)
            {
                var item = lvSanpham.SelectedItems[0];
                var sp = (Sanpham)item.Tag;

                txtMaSP.Text = sp.MaSP;
                txtTenSP.Text = sp.TenSP;
                dtNgaynhap.Value = sp.Ngaynhap;
                cboLoaiSP.SelectedValue = sp.MaLoai;
            }
            UpdateButtonState();
        }
    }
    }

