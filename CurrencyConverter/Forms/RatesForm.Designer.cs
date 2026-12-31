using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label heading;
        private Label dateLabel;
        private ComboBox dateBox;
        private Button importButton;
        private DataGridView ratesGrid;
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
            heading.Text = "أسعار العملات اليومية";
            heading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            heading.TextAlign = ContentAlignment.MiddleRight;
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dateLabel = new Label();
            dateLabel.Name = "dateLabel";
            dateLabel.Location = new Point(630, 89);
            dateLabel.Size = new Size(86, 36);
            dateLabel.Text = "التاريخ";
            dateLabel.Font = new Font("Segoe UI", 10F);
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            dateLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dateBox = new ComboBox();
            dateBox.Name = "dateBox";
            dateBox.Location = new Point(430, 92);
            dateBox.Size = new Size(192, 32);
            dateBox.DropDownStyle = ComboBoxStyle.DropDownList;
            dateBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            importButton = new Button();
            importButton.Name = "importButton";
            importButton.Location = new Point(24, 88);
            importButton.Size = new Size(160, 40);
            importButton.Text = "استيراد JSON";
            importButton.BackColor = Color.FromArgb(35, 105, 158);
            importButton.ForeColor = Color.White;
            importButton.FlatStyle = FlatStyle.Flat;
            importButton.FlatAppearance.BorderSize = 0;
            importButton.UseVisualStyleBackColor = false;
            importButton.Cursor = Cursors.Hand;
            importButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            ratesGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)ratesGrid).BeginInit();
            ratesGrid.Name = "ratesGrid";
            ratesGrid.Location = new Point(24, 150);
            ratesGrid.Size = new Size(692, 375);
            ratesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ratesGrid.AllowUserToAddRows = false;
            ratesGrid.AllowUserToDeleteRows = false;
            ratesGrid.AllowUserToResizeRows = false;
            ratesGrid.AutoGenerateColumns = false;
            ratesGrid.ReadOnly = true;
            ratesGrid.MultiSelect = false;
            ratesGrid.RowHeadersVisible = false;
            ratesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ratesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ratesGrid.BackgroundColor = Color.White;
            ratesGrid.BorderStyle = BorderStyle.None;
            ratesGrid.EnableHeadersVisualStyles = false;
            ratesGrid.ColumnHeadersHeight = 36;
            ratesGrid.RowTemplate.Height = 30;
            ratesGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 59, 91);
            ratesGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ratesGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ratesGrid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ratesGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(232, 241, 248);
            ((System.ComponentModel.ISupportInitialize)ratesGrid).EndInit();
            statusLabel = new Label();
            statusLabel.Name = "statusLabel";
            statusLabel.Location = new Point(24, 535);
            statusLabel.Size = new Size(692, 35);
            statusLabel.Text = "";
            statusLabel.Font = new Font("Segoe UI", 10F);
            statusLabel.TextAlign = ContentAlignment.MiddleRight;
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(heading);
            this.Controls.Add(dateLabel);
            this.Controls.Add(dateBox);
            this.Controls.Add(importButton);
            this.Controls.Add(ratesGrid);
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
            Name = "RatesForm";
            FormBorderStyle = FormBorderStyle.None;
            dateBox.SelectedIndexChanged += DateChanged;
            importButton.Click += ImportClick;
            ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "الرمز", FillWeight = 25, SortMode = DataGridViewColumnSortMode.NotSortable });
            ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Currency", HeaderText = "العملة", FillWeight = 45, SortMode = DataGridViewColumnSortMode.NotSortable });
            ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "PerDollar", HeaderText = "لكل دولار", FillWeight = 30, SortMode = DataGridViewColumnSortMode.NotSortable });
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
