using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.GUI
{
    public partial class frmEmployee : Form
    {

        private string connectionString = @"YourConnectionString";
        public frmEmployee()
        {
            InitializeComponent();
        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            LoadEmployeeData();
        }

        private void LoadEmployeeData()
        {
            using (var db = new ConvenienceStoreDBEntities2())
            {
                var employees = db.Employee
                    .Select(e => new
                    {
                        e.EmployeeID,
                        e.Username,
                        e.FullName,
                        e.Phone,
                        e.Address,
                        e.Role
                    })
                    .ToList();

                dgvEmployee.DataSource = employees;
            }
            dgvEmployee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void grpEmployeeInfo_Enter(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ảnh (*.jpg; *.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picAvatar.Image = Image.FromFile(ofd.FileName);
                picAvatar.Tag = ofd.FileName; // Lưu đường dẫn tạm
            }
        }

        private byte[] ImageToByteArray(Image img)
        {
            if (img == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, img.RawFormat);
                return ms.ToArray();
            }
        }

        private Image ByteArrayToImage(byte[] bytes)
        {
            if (bytes == null) return null;
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddEmployee addForm = new frmAddEmployee();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployeeData(); // cập nhật danh sách
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            int id = Convert.ToInt32(dgvEmployee.CurrentRow.Cells["EmployeeID"].Value);

            using (var db = new ConvenienceStoreDBEntities2())
            {
                var emp = db.Employee.FirstOrDefault(x => x.EmployeeID == id);
                if (emp != null)
                {
                    emp.FullName = txtEmployeeName.Text;
                    emp.Phone = txtPhone.Text;
                    emp.Address = txtAddress.Text;
                    emp.Role = txtPosition.Text;

                    db.SaveChanges();

                    MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thông báo");
                    LoadEmployeeData();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên!", "Lỗi");
                }
            }
        }

        private void dgvEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dgvEmployee.Rows[e.RowIndex].Cells["EmployeeID"].Value);
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    var emp = db.Employee.FirstOrDefault(x => x.EmployeeID == id);
                    if (emp != null)
                    {
                        txtEmployeeName.Text = emp.FullName;
                        txtPhone.Text = emp.Phone;
                        txtAddress.Text = emp.Address;
                        txtPosition.Text = emp.Role;

                        if (emp.Avatar != null)
                        {
                            using (var ms = new MemoryStream(emp.Avatar))
                            {
                                picAvatar.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picAvatar.Image = null;
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            int id = Convert.ToInt32(dgvEmployee.SelectedRows[0].Cells["EmployeeID"].Value);

            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                using (var db = new ConvenienceStoreDBEntities2())
                {
                    var emp = db.Employee.FirstOrDefault(x => x.EmployeeID == id);
                    if (emp != null)
                    {
                        db.Employee.Remove(emp);
                        db.SaveChanges();
                    }
                }

                MessageBox.Show("Xóa nhân viên thành công!");
                LoadEmployeeData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployeeData();
            txtEmployeeName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtPosition.Clear();
            picAvatar.Image = null;
        }

        private void txtEmployeeName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void lblPosition_Click(object sender, EventArgs e)
        {

        }

        private void txtPosition_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
