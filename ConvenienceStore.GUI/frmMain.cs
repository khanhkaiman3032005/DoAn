using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConvenienceStore.DAL.Models;

namespace ConvenienceStore.GUI
{
    public partial class frmMain : Form
    {
        private Employee emp; // hoặc kiểu tương ứng của bạn

        Button currentButton = null;

        private void ActivateButton(Button btn)
        {
            if (currentButton != null)
            {
                currentButton.BackColor = Color.FromArgb(66, 78, 99);
            }
            btn.BackColor = Color.FromArgb(0, 120, 215); // xanh dương sáng
            currentButton = btn;
        }


        public frmMain(Employee emp)
        {
            InitializeComponent();
            this.emp = emp;
            lblWelcome.Text = $"Nhân viên: {emp.FullName}";
        }

        private bool IsFormOpen(Type formType)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child.GetType() == formType)
                {
                    child.Activate(); // Nếu đang mở thì focus lại
                    return true;
                }
            }
            return false;
        }

        private void OpenChildForm(Form childForm)
        {
            // Đóng form con hiện tại nếu có
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            childForm.MdiParent = this;
            childForm.WindowState = FormWindowState.Maximized;
            childForm.Show();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            if (!IsFormOpen(typeof(frmProduct)))
                OpenChildForm(new frmProduct());
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
           ActivateButton((Button)sender);
            if (!IsFormOpen(typeof(frmCategory)))
                OpenChildForm(new frmCategory());
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            if (Program.LoggedInEmployee != null)
            {
                lblWelcome.Text = $"Xin chào, {Program.LoggedInEmployee.FullName}";
            }
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
           ActivateButton((Button)sender);
            if (!IsFormOpen(typeof(frmCustomer)))
                OpenChildForm(new frmCustomer());
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
           ActivateButton((Button)sender);
            if (!IsFormOpen(typeof(frmSale)))
                OpenChildForm(new frmSale());

        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            if (!IsFormOpen(typeof(frmInvoice)))
                OpenChildForm(new frmInvoice());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ActivateButton((Button)sender);
            if (!IsFormOpen(typeof(frmReport)))
                OpenChildForm(new frmReport());
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin login = new frmLogin();
            login.ShowDialog();
            this.Close();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
           ActivateButton((Button)sender);
            if (!IsFormOpen(typeof(frmEmployee)))
                OpenChildForm(new frmEmployee());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pnlButtons_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
