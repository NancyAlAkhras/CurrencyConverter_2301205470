using System;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm() { InitializeComponent(); }
        private void LoginClick(object sender, EventArgs e)
        {
            if (userBox.Text == "Admin" && passBox.Text == "123")
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(this, "اسم المستخدم أو كلمة المرور غير صحيحة.", "تسجيل الدخول",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passBox.Clear();
                passBox.Focus();
            }
        }
    }
}
