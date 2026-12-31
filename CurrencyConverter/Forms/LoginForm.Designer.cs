using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter.Forms
{
    public partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel card;
        private Label heading;
        private Label userLabel;
        private TextBox userBox;
        private Label passLabel;
        private TextBox passBox;
        private Button loginButton;
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            SuspendLayout();
            card = new Panel();
            card.Name = "card";
            card.Location = new Point(85, 52);
            card.Size = new Size(420, 278);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            heading = new Label();
            heading.Name = "heading";
            heading.Location = new Point(28, 20);
            heading.Size = new Size(355, 46);
            heading.Text = "نظام تحويل العملات";
            heading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            heading.TextAlign = ContentAlignment.MiddleCenter;
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            userLabel = new Label();
            userLabel.Name = "userLabel";
            userLabel.Location = new Point(270, 85);
            userLabel.Size = new Size(112, 32);
            userLabel.Text = "اسم المستخدم";
            userLabel.Font = new Font("Segoe UI", 10F);
            userLabel.TextAlign = ContentAlignment.MiddleRight;
            userLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            userBox = new TextBox();
            userBox.Name = "userBox";
            userBox.Location = new Point(35, 86);
            userBox.Size = new Size(224, 31);
            userBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            userBox.TextAlign = HorizontalAlignment.Right;
            passLabel = new Label();
            passLabel.Name = "passLabel";
            passLabel.Location = new Point(270, 132);
            passLabel.Size = new Size(112, 32);
            passLabel.Text = "كلمة المرور";
            passLabel.Font = new Font("Segoe UI", 10F);
            passLabel.TextAlign = ContentAlignment.MiddleRight;
            passLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            passBox = new TextBox();
            passBox.Name = "passBox";
            passBox.Location = new Point(35, 133);
            passBox.Size = new Size(224, 31);
            passBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            passBox.UseSystemPasswordChar = true;
            passBox.TextAlign = HorizontalAlignment.Right;
            loginButton = new Button();
            loginButton.Name = "loginButton";
            loginButton.Location = new Point(35, 196);
            loginButton.Size = new Size(347, 42);
            loginButton.Text = "تسجيل الدخول";
            loginButton.BackColor = Color.FromArgb(35, 105, 158);
            loginButton.ForeColor = Color.White;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Cursor = Cursors.Hand;
            loginButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(card);
            card.Controls.Add(heading);
            card.Controls.Add(userLabel);
            card.Controls.Add(userBox);
            card.Controls.Add(passLabel);
            card.Controls.Add(passBox);
            card.Controls.Add(loginButton);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(241, 246, 250);
            ForeColor = Color.FromArgb(29, 51, 69);
            ClientSize = new Size(590, 390);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            Text = "Currency Converter Application";
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = loginButton;
            loginButton.Click += LoginClick;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
