using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PipePressureTest
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // 권한 필드
        string accessLevel = "";

        private void btnOperator_Click(object sender, EventArgs e)
        {
            accessLevel = "Operator";

            lblAccessLevelValue.Text = "Operator";
            lblPasswordValue.Text = "1234";

            btnOperator.BackColor = Color.FromArgb(66, 97, 147);
            btnOperator.ForeColor = Color.White;
            btnOperator.FlatAppearance.BorderColor = Color.FromArgb(224, 184, 79);
            btnOperator.FlatAppearance.BorderSize = 2;

            btnAdministrator.BackColor = Color.White;
            btnAdministrator.ForeColor = Color.Black;
            btnAdministrator.FlatAppearance.BorderColor = Color.LightGray;
            btnAdministrator.FlatAppearance.BorderSize = 1;
        }

        private void btnAdministrator_Click(object sender, EventArgs e)
        {
            accessLevel = "Administrator";

            lblAccessLevelValue.Text = "Administrator";
            lblPasswordValue.Text = "admin";

            btnAdministrator.BackColor = Color.FromArgb(66, 97, 147);
            btnAdministrator.ForeColor = Color.White;
            btnAdministrator.FlatAppearance.BorderColor = Color.FromArgb(224, 184, 79);
            btnAdministrator.FlatAppearance.BorderSize = 2;

            btnOperator.BackColor = Color.White;
            btnOperator.ForeColor = Color.Black;
            btnOperator.FlatAppearance.BorderColor = Color.LightGray;
            btnOperator.FlatAppearance.BorderSize = 1;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (accessLevel == "")
            {
                MessageBox.Show("로그인 모드를 선택하세요.");
                return;
            }

            if (accessLevel == "Operator" && tbPassword.Text != "1234")
            {
                MessageBox.Show("비밀번호가 올바르지 않습니다.");
                tbPassword.Clear();
                tbPassword.Focus();
                return;
            }

            if (accessLevel == "Administrator" && tbPassword.Text != "admin")
            {
                MessageBox.Show("비밀번호가 올바르지 않습니다.");
                tbPassword.Clear();
                tbPassword.Focus();
                return;
            }

            MainForm mainForm = new MainForm(accessLevel);
            Hide();
            mainForm.ShowDialog();

            if (!IsDisposed)
            {
                tbPassword.Clear();

                Show();
                tbPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
