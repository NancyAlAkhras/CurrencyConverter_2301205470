using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label heading;
        private Button useButton;
        private Button deleteButton;
        private DataGridView favGrid;
        private Label statusLabel;
        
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
            heading.Location = new Point(24, 22);
            heading.Size = new Size(692, 46);
            heading.Text = "التحويلات المفضلة";
            heading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            heading.TextAlign = ContentAlignment.MiddleRight;
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            useButton = new Button();
            useButton.Name = "useButton";
            useButton.Location = new Point(546, 89);
            useButton.Size = new Size(170, 38);
            useButton.Text = "استخدام الزوج";
            useButton.BackColor = Color.FromArgb(35, 105, 158);
            useButton.ForeColor = Color.White;
            useButton.FlatStyle = FlatStyle.Flat;
            useButton.FlatAppearance.BorderSize = 0;
            useButton.UseVisualStyleBackColor = false;
            useButton.Cursor = Cursors.Hand;
            useButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            deleteButton = new Button();
            deleteButton.Name = "deleteButton";
            deleteButton.Location = new Point(366, 89);
            deleteButton.Size = new Size(166, 38);
            deleteButton.Text = "حذف المحدد";
            deleteButton.BackColor = Color.FromArgb(35, 105, 158);
            deleteButton.ForeColor = Color.White;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Cursor = Cursors.Hand;
            deleteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            favGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)favGrid).BeginInit();
            favGrid.Name = "favGrid";
            favGrid.Location = new Point(24, 150);
            favGrid.Size = new Size(692, 375);
            favGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            favGrid.AllowUserToAddRows = false;
            favGrid.AllowUserToDeleteRows = false;
            favGrid.AllowUserToResizeRows = false;
            favGrid.AutoGenerateColumns = false;
            favGrid.ReadOnly = true;
            favGrid.MultiSelect = false;
            favGrid.RowHeadersVisible = false;
            favGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            favGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            favGrid.BackgroundColor = Color.White;
            favGrid.BorderStyle = BorderStyle.None;
            favGrid.EnableHeadersVisualStyles = false;
            favGrid.ColumnHeadersHeight = 36;
            favGrid.RowTemplate.Height = 30;
            favGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 59, 91);
            favGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            favGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            favGrid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            favGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(232, 241, 248);
            ((System.ComponentModel.ISupportInitialize)favGrid).EndInit();
            statusLabel = new Label();
            statusLabel.Name = "statusLabel";
            statusLabel.Location = new Point(24, 535);
            statusLabel.Size = new Size(692, 35);
            statusLabel.Text = "المفضلة مؤقتة طوال جلسة الاستخدام.";
            statusLabel.Font = new Font("Segoe UI", 10F);
            statusLabel.TextAlign = ContentAlignment.MiddleRight;
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(heading);
            this.Controls.Add(useButton);
            this.Controls.Add(deleteButton);
            this.Controls.Add(favGrid);
            this.Controls.Add(statusLabel);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(241, 246, 250);
            ForeColor = Color.FromArgb(29, 51, 69);
            ClientSize = new Size(740, 590);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            Text = "Currency Converter Application";
            Name = "FavoritesForm";
            FormBorderStyle = FormBorderStyle.None;
            useButton.Click += UseClick;
            deleteButton.Click += DeleteClick;
            favGrid.CellDoubleClick += GridDoubleClick;
            favGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "FromCurrency", HeaderText = "من عملة", SortMode = DataGridViewColumnSortMode.NotSortable });
            favGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ToCurrency", HeaderText = "إلى عملة", SortMode = DataGridViewColumnSortMode.NotSortable });
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
