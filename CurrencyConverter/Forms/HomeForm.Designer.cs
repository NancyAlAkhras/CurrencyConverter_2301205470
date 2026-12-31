using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter.Forms
{
    public partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label heading;
        private Label welcome;
        private Label desc;
        private Label tip;
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            SuspendLayout();
            heading = new Label();
            heading.Name = "heading";
            heading.Location = new Point(42, 45);
            heading.Size = new Size(650, 60);
            heading.Text = "نظام تحويل العملات";
            heading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            heading.TextAlign = ContentAlignment.MiddleRight;
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            welcome = new Label();
            welcome.Name = "welcome";
            welcome.Location = new Point(42, 125);
            welcome.Size = new Size(650, 42);
            welcome.Text = "مرحباً بك في نظام تحويل العملات";
            welcome.Font = new Font("Segoe UI", 10F);
            welcome.TextAlign = ContentAlignment.MiddleRight;
            welcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            desc = new Label();
            desc.Name = "desc";
            desc.Location = new Point(42, 177);
            desc.Size = new Size(650, 52);
            desc.Text = "إدارة أسعار العملات وتحويل العملات وتحليل تغير الأسعار تاريخياً.";
            desc.Font = new Font("Segoe UI", 10F);
            desc.TextAlign = ContentAlignment.MiddleRight;
            desc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tip = new Label();
            tip.Name = "tip";
            tip.Location = new Point(42, 239);
            tip.Size = new Size(650, 40);
            tip.Text = "اختر إحدى الوظائف من القائمة الجانبية.";
            tip.Font = new Font("Segoe UI", 10F);
            tip.TextAlign = ContentAlignment.MiddleRight;
            tip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(heading);
            this.Controls.Add(welcome);
            this.Controls.Add(desc);
            this.Controls.Add(tip);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(241, 246, 250);
            ForeColor = Color.FromArgb(29, 51, 69);
            ClientSize = new Size(740, 590);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            Text = "Currency Converter Application";
            Name = "HomeForm";
            FormBorderStyle = FormBorderStyle.None;
            
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
