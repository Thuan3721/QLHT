namespace QuanLyHieuThuoc
{
    partial class FormHoaDonNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMaHoaDon = new TextBox();
            dtpNgayNhap = new DateTimePicker();
            cbbNhaCungCap = new ComboBox();
            cbbNhanVien = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            bttthem = new Button();
            bttsua = new Button();
            bttxoa = new Button();
            bttluu = new Button();
            dataGridViewNhapThuoc = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhapThuoc).BeginInit();
            SuspendLayout();
            // 
            // txtMaHoaDon
            // 
            txtMaHoaDon.Location = new Point(297, 35);
            txtMaHoaDon.Name = "txtMaHoaDon";
            txtMaHoaDon.Size = new Size(121, 27);
            txtMaHoaDon.TabIndex = 0;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Location = new Point(257, 99);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(200, 27);
            dtpNgayNhap.TabIndex = 1;
            // 
            // cbbNhaCungCap
            // 
            cbbNhaCungCap.FormattingEnabled = true;
            cbbNhaCungCap.Location = new Point(297, 162);
            cbbNhaCungCap.Name = "cbbNhaCungCap";
            cbbNhaCungCap.Size = new Size(121, 28);
            cbbNhaCungCap.TabIndex = 2;
            // 
            // cbbNhanVien
            // 
            cbbNhanVien.FormattingEnabled = true;
            cbbNhanVien.Location = new Point(297, 231);
            cbbNhanVien.Name = "cbbNhanVien";
            cbbNhanVien.Size = new Size(121, 28);
            cbbNhanVien.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(78, 38);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 4;
            label1.Text = "Mã Hóa Đơn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(78, 98);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 5;
            label2.Text = "Ngày Nhập";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 165);
            label3.Name = "label3";
            label3.Size = new Size(104, 20);
            label3.TabIndex = 6;
            label3.Text = "Nhà Cung Cấp";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(78, 234);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 7;
            label4.Text = "Nhân Viên";
            // 
            // bttthem
            // 
            bttthem.Location = new Point(634, 32);
            bttthem.Name = "bttthem";
            bttthem.Size = new Size(75, 32);
            bttthem.TabIndex = 8;
            bttthem.Text = "Thêm";
            bttthem.UseVisualStyleBackColor = true;
            // 
            // bttsua
            // 
            bttsua.Location = new Point(634, 92);
            bttsua.Name = "bttsua";
            bttsua.Size = new Size(75, 33);
            bttsua.TabIndex = 9;
            bttsua.Text = "Sửa";
            bttsua.UseVisualStyleBackColor = true;
            // 
            // bttxoa
            // 
            bttxoa.Location = new Point(634, 158);
            bttxoa.Name = "bttxoa";
            bttxoa.Size = new Size(75, 35);
            bttxoa.TabIndex = 10;
            bttxoa.Text = "Xóa";
            bttxoa.UseVisualStyleBackColor = true;
            // 
            // bttluu
            // 
            bttluu.Location = new Point(634, 228);
            bttluu.Name = "bttluu";
            bttluu.Size = new Size(75, 33);
            bttluu.TabIndex = 11;
            bttluu.Text = "Lưu";
            bttluu.UseVisualStyleBackColor = true;
            // 
            // dataGridViewNhapThuoc
            // 
            dataGridViewNhapThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNhapThuoc.Location = new Point(78, 288);
            dataGridViewNhapThuoc.Name = "dataGridViewNhapThuoc";
            dataGridViewNhapThuoc.Size = new Size(631, 150);
            dataGridViewNhapThuoc.TabIndex = 12;
            // 
            // FormHoaDonNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewNhapThuoc);
            Controls.Add(bttluu);
            Controls.Add(bttxoa);
            Controls.Add(bttsua);
            Controls.Add(bttthem);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbbNhanVien);
            Controls.Add(cbbNhaCungCap);
            Controls.Add(dtpNgayNhap);
            Controls.Add(txtMaHoaDon);
            Name = "FormHoaDonNhap";
            Text = "FormHoaDonNhap";
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhapThuoc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMaHoaDon;
        private DateTimePicker dtpNgayNhap;
        private ComboBox cbbNhaCungCap;
        private ComboBox cbbNhanVien;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button bttthem;
        private Button bttsua;
        private Button bttxoa;
        private Button bttluu;
        private DataGridView dataGridViewNhapThuoc;
    }
}