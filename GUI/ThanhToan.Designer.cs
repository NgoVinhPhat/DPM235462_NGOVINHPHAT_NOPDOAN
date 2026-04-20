namespace GUI
{
    partial class ThanhToan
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvXacNhanGioHang = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSoTienPhaiTra = new System.Windows.Forms.TextBox();
            this.txtSoTienKhachDua = new System.Windows.Forms.TextBox();
            this.txtSoTienTraLai = new System.Windows.Forms.TextBox();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.txtMaHD = new System.Windows.Forms.TextBox();
            this.btnLuuHD = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXacNhanGioHang)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvXacNhanGioHang);
            this.panel1.Location = new System.Drawing.Point(2, 151);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(799, 166);
            this.panel1.TabIndex = 0;
            // 
            // dgvXacNhanGioHang
            // 
            this.dgvXacNhanGioHang.AllowUserToAddRows = false;
            this.dgvXacNhanGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvXacNhanGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvXacNhanGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvXacNhanGioHang.Location = new System.Drawing.Point(0, 0);
            this.dgvXacNhanGioHang.Name = "dgvXacNhanGioHang";
            this.dgvXacNhanGioHang.RowHeadersWidth = 51;
            this.dgvXacNhanGioHang.RowTemplate.Height = 24;
            this.dgvXacNhanGioHang.Size = new System.Drawing.Size(799, 166);
            this.dgvXacNhanGioHang.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(336, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Thanh toán";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 335);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Số tiền phải trả:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 376);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số tiền khách đưa:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 410);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "Số tiền trả lại:";
            // 
            // txtSoTienPhaiTra
            // 
            this.txtSoTienPhaiTra.Location = new System.Drawing.Point(135, 329);
            this.txtSoTienPhaiTra.Name = "txtSoTienPhaiTra";
            this.txtSoTienPhaiTra.ReadOnly = true;
            this.txtSoTienPhaiTra.Size = new System.Drawing.Size(138, 22);
            this.txtSoTienPhaiTra.TabIndex = 3;
            // 
            // txtSoTienKhachDua
            // 
            this.txtSoTienKhachDua.Location = new System.Drawing.Point(135, 373);
            this.txtSoTienKhachDua.Name = "txtSoTienKhachDua";
            this.txtSoTienKhachDua.Size = new System.Drawing.Size(138, 22);
            this.txtSoTienKhachDua.TabIndex = 3;
            this.txtSoTienKhachDua.TextChanged += new System.EventHandler(this.txtSoTienKhachDua_TextChanged);
            this.txtSoTienKhachDua.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSoTienKhachDua_KeyPress);
            // 
            // txtSoTienTraLai
            // 
            this.txtSoTienTraLai.Location = new System.Drawing.Point(135, 407);
            this.txtSoTienTraLai.Name = "txtSoTienTraLai";
            this.txtSoTienTraLai.Size = new System.Drawing.Size(138, 22);
            this.txtSoTienTraLai.TabIndex = 3;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnXacNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhan.Location = new System.Drawing.Point(586, 402);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(202, 36);
            this.btnXacNhan.TabIndex = 4;
            this.btnXacNhan.Text = "Xác nhận thanh toán";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // txtMaHD
            // 
            this.txtMaHD.Location = new System.Drawing.Point(2, 123);
            this.txtMaHD.Name = "txtMaHD";
            this.txtMaHD.Size = new System.Drawing.Size(140, 22);
            this.txtMaHD.TabIndex = 5;
            // 
            // btnLuuHD
            // 
            this.btnLuuHD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnLuuHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuHD.Location = new System.Drawing.Point(586, 352);
            this.btnLuuHD.Name = "btnLuuHD";
            this.btnLuuHD.Size = new System.Drawing.Size(153, 29);
            this.btnLuuHD.TabIndex = 6;
            this.btnLuuHD.Text = "Lưu hĐ";
            this.btnLuuHD.UseVisualStyleBackColor = false;
            this.btnLuuHD.Click += new System.EventHandler(this.btnLuuHD_Click);
            // 
            // ThanhToan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 459);
            this.Controls.Add(this.btnLuuHD);
            this.Controls.Add(this.txtMaHD);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.txtSoTienTraLai);
            this.Controls.Add(this.txtSoTienKhachDua);
            this.Controls.Add(this.txtSoTienPhaiTra);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "ThanhToan";
            this.Text = "ThanhToan";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvXacNhanGioHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSoTienKhachDua;
        private System.Windows.Forms.TextBox txtSoTienTraLai;
        private System.Windows.Forms.Button btnXacNhan;
        public System.Windows.Forms.DataGridView dgvXacNhanGioHang;
        public System.Windows.Forms.TextBox txtSoTienPhaiTra;
        private System.Windows.Forms.Button btnLuuHD;
        public System.Windows.Forms.TextBox txtMaHD;
    }
}