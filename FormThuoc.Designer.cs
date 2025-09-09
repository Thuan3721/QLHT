namespace QuanLyHieuThuoc
{
    partial class FormThuoc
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
            bttThem = new Button();
            bttSua = new Button();
            bttXoa = new Button();
            bttLuu = new Button();
            dtpHanSuDung = new DateTimePicker();
            label1 = new Label();
            txtGia = new TextBox();
            label2 = new Label();
            cbbNhaSanXuat = new ComboBox();
            cbbDonViTinh = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            txtTenThuoc = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // bttThem
            // 
            bttThem.Location = new Point(77, 360);
            bttThem.Name = "bttThem";
            bttThem.Size = new Size(75, 36);
            bttThem.TabIndex = 0;
            bttThem.Text = "Thêm";
            bttThem.UseVisualStyleBackColor = true;
            // 
            // bttSua
            // 
            bttSua.Location = new Point(267, 360);
            bttSua.Name = "bttSua";
            bttSua.Size = new Size(75, 36);
            bttSua.TabIndex = 1;
            bttSua.Text = "Sửa";
            bttSua.UseVisualStyleBackColor = true;
            // 
            // bttXoa
            // 
            bttXoa.Location = new Point(466, 360);
            bttXoa.Name = "bttXoa";
            bttXoa.Size = new Size(75, 36);
            bttXoa.TabIndex = 2;
            bttXoa.Text = "Xóa";
            bttXoa.UseVisualStyleBackColor = true;
            // 
            // bttLuu
            // 
            bttLuu.Location = new Point(649, 360);
            bttLuu.Name = "bttLuu";
            bttLuu.Size = new Size(75, 36);
            bttLuu.TabIndex = 3;
            bttLuu.Text = "Lưu";
            bttLuu.UseVisualStyleBackColor = true;
            // 
            // dtpHanSuDung
            // 
            dtpHanSuDung.Location = new Point(316, 262);
            dtpHanSuDung.Name = "dtpHanSuDung";
            dtpHanSuDung.Size = new Size(214, 27);
            dtpHanSuDung.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(144, 267);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 5;
            label1.Text = "Hạn Sử Dụng";
            // 
            // txtGia
            // 
            txtGia.Location = new Point(325, 198);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(156, 27);
            txtGia.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(144, 201);
            label2.Name = "label2";
            label2.Size = new Size(31, 20);
            label2.TabIndex = 7;
            label2.Text = "Giá";
            // 
            // cbbNhaSanXuat
            // 
            cbbNhaSanXuat.FormattingEnabled = true;
            cbbNhaSanXuat.Location = new Point(133, 126);
            cbbNhaSanXuat.Name = "cbbNhaSanXuat";
            cbbNhaSanXuat.Size = new Size(233, 28);
            cbbNhaSanXuat.TabIndex = 8;
            // 
            // cbbDonViTinh
            // 
            cbbDonViTinh.FormattingEnabled = true;
            cbbDonViTinh.Location = new Point(536, 126);
            cbbDonViTinh.Name = "cbbDonViTinh";
            cbbDonViTinh.Size = new Size(233, 28);
            cbbDonViTinh.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 129);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 10;
            label3.Text = "Nhà Sản Xuất";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(444, 129);
            label4.Name = "label4";
            label4.Size = new Size(86, 20);
            label4.TabIndex = 11;
            label4.Text = "Đơn Vị Tính";
            // 
            // txtTenThuoc
            // 
            txtTenThuoc.Location = new Point(304, 53);
            txtTenThuoc.Name = "txtTenThuoc";
            txtTenThuoc.Size = new Size(170, 27);
            txtTenThuoc.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(154, 56);
            label5.Name = "label5";
            label5.Size = new Size(76, 20);
            label5.TabIndex = 13;
            label5.Text = "Tên Thuốc";
            // 
            // FormThuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(txtTenThuoc);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbbDonViTinh);
            Controls.Add(cbbNhaSanXuat);
            Controls.Add(label2);
            Controls.Add(txtGia);
            Controls.Add(label1);
            Controls.Add(dtpHanSuDung);
            Controls.Add(bttLuu);
            Controls.Add(bttXoa);
            Controls.Add(bttSua);
            Controls.Add(bttThem);
            Name = "FormThuoc";
            Text = "FormThuoc";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bttThem;
        private Button bttSua;
        private Button bttXoa;
        private Button bttLuu;
        private DateTimePicker dtpHanSuDung;
        private Label label1;
        private TextBox txtGia;
        private Label label2;
        private ComboBox cbbNhaSanXuat;
        private ComboBox cbbDonViTinh;
        private Label label3;
        private Label label4;
        private TextBox txtTenThuoc;
        private Label label5;
    }
}