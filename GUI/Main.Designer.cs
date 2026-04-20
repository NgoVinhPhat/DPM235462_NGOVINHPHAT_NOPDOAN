namespace GUI
{
    partial class Main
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnDangxuat = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnBaocao = new System.Windows.Forms.Button();
            this.btnLSGD = new System.Windows.Forms.Button();
            this.btnHoadon = new System.Windows.Forms.Button();
            this.btnPhieunhap = new System.Windows.Forms.Button();
            this.btnNhacungcap = new System.Windows.Forms.Button();
            this.btnQuanlysanpham = new System.Windows.Forms.Button();
            this.btnQuanlykhachhang = new System.Windows.Forms.Button();
            this.btnQuanlynhanvien = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnDangxuat);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1109, 82);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(194, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(455, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "QUẢN LÝ CỬA HÀNG GIÀY DÉP";
            // 
            // btnDangxuat
            // 
            this.btnDangxuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDangxuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangxuat.Location = new System.Drawing.Point(923, 20);
            this.btnDangxuat.Name = "btnDangxuat";
            this.btnDangxuat.Size = new System.Drawing.Size(127, 36);
            this.btnDangxuat.TabIndex = 0;
            this.btnDangxuat.Text = "Đăng xuất";
            this.btnDangxuat.UseVisualStyleBackColor = false;
            this.btnDangxuat.Click += new System.EventHandler(this.btnDangxuat_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnBaocao);
            this.panel2.Controls.Add(this.btnLSGD);
            this.panel2.Controls.Add(this.btnHoadon);
            this.panel2.Controls.Add(this.btnPhieunhap);
            this.panel2.Controls.Add(this.btnNhacungcap);
            this.panel2.Controls.Add(this.btnQuanlysanpham);
            this.panel2.Controls.Add(this.btnQuanlykhachhang);
            this.panel2.Controls.Add(this.btnQuanlynhanvien);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 82);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 440);
            this.panel2.TabIndex = 1;
            // 
            // btnBaocao
            // 
            this.btnBaocao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBaocao.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBaocao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaocao.Location = new System.Drawing.Point(0, 391);
            this.btnBaocao.Name = "btnBaocao";
            this.btnBaocao.Size = new System.Drawing.Size(200, 47);
            this.btnBaocao.TabIndex = 7;
            this.btnBaocao.Text = "Báo cáo";
            this.btnBaocao.UseVisualStyleBackColor = false;
            this.btnBaocao.Click += new System.EventHandler(this.btnBaocao_Click);
            // 
            // btnLSGD
            // 
            this.btnLSGD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnLSGD.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLSGD.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLSGD.Location = new System.Drawing.Point(0, 342);
            this.btnLSGD.Name = "btnLSGD";
            this.btnLSGD.Size = new System.Drawing.Size(200, 49);
            this.btnLSGD.TabIndex = 6;
            this.btnLSGD.Text = "Lịch sử giao dịch";
            this.btnLSGD.UseVisualStyleBackColor = false;
            this.btnLSGD.Click += new System.EventHandler(this.btnLSGD_Click);
            // 
            // btnHoadon
            // 
            this.btnHoadon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnHoadon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHoadon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHoadon.Location = new System.Drawing.Point(0, 289);
            this.btnHoadon.Name = "btnHoadon";
            this.btnHoadon.Size = new System.Drawing.Size(200, 53);
            this.btnHoadon.TabIndex = 5;
            this.btnHoadon.Text = "Hóa đơn ";
            this.btnHoadon.UseVisualStyleBackColor = false;
            this.btnHoadon.Click += new System.EventHandler(this.btnHoadon_Click);
            // 
            // btnPhieunhap
            // 
            this.btnPhieunhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnPhieunhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPhieunhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPhieunhap.Location = new System.Drawing.Point(0, 230);
            this.btnPhieunhap.Name = "btnPhieunhap";
            this.btnPhieunhap.Size = new System.Drawing.Size(200, 59);
            this.btnPhieunhap.TabIndex = 4;
            this.btnPhieunhap.Text = "Phiếu nhập";
            this.btnPhieunhap.UseVisualStyleBackColor = false;
            this.btnPhieunhap.Click += new System.EventHandler(this.btnPhieunhap_Click);
            // 
            // btnNhacungcap
            // 
            this.btnNhacungcap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnNhacungcap.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhacungcap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhacungcap.Location = new System.Drawing.Point(0, 171);
            this.btnNhacungcap.Name = "btnNhacungcap";
            this.btnNhacungcap.Size = new System.Drawing.Size(200, 59);
            this.btnNhacungcap.TabIndex = 3;
            this.btnNhacungcap.Text = "Nhà cung cấp";
            this.btnNhacungcap.UseVisualStyleBackColor = false;
            this.btnNhacungcap.Click += new System.EventHandler(this.btnNhacungcap_Click);
            // 
            // btnQuanlysanpham
            // 
            this.btnQuanlysanpham.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanlysanpham.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQuanlysanpham.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanlysanpham.Location = new System.Drawing.Point(0, 112);
            this.btnQuanlysanpham.Name = "btnQuanlysanpham";
            this.btnQuanlysanpham.Size = new System.Drawing.Size(200, 59);
            this.btnQuanlysanpham.TabIndex = 2;
            this.btnQuanlysanpham.Text = "Quản lý sản phẩm";
            this.btnQuanlysanpham.UseVisualStyleBackColor = false;
            this.btnQuanlysanpham.Click += new System.EventHandler(this.btnQuanlysanpham_Click);
            // 
            // btnQuanlykhachhang
            // 
            this.btnQuanlykhachhang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanlykhachhang.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQuanlykhachhang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanlykhachhang.Location = new System.Drawing.Point(0, 53);
            this.btnQuanlykhachhang.Name = "btnQuanlykhachhang";
            this.btnQuanlykhachhang.Size = new System.Drawing.Size(200, 59);
            this.btnQuanlykhachhang.TabIndex = 1;
            this.btnQuanlykhachhang.Text = "Quản lý khách hàng";
            this.btnQuanlykhachhang.UseVisualStyleBackColor = false;
            this.btnQuanlykhachhang.Click += new System.EventHandler(this.btnQuanlykhachhang_Click);
            // 
            // btnQuanlynhanvien
            // 
            this.btnQuanlynhanvien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnQuanlynhanvien.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQuanlynhanvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanlynhanvien.Location = new System.Drawing.Point(0, 0);
            this.btnQuanlynhanvien.Name = "btnQuanlynhanvien";
            this.btnQuanlynhanvien.Size = new System.Drawing.Size(200, 53);
            this.btnQuanlynhanvien.TabIndex = 0;
            this.btnQuanlynhanvien.Text = "Quản lý nhân viên";
            this.btnQuanlynhanvien.UseVisualStyleBackColor = false;
            this.btnQuanlynhanvien.Click += new System.EventHandler(this.btnQuanlynhanvien_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(200, 82);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(909, 440);
            this.pnlContent.TabIndex = 2;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1109, 522);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnLSGD;
        private System.Windows.Forms.Button btnHoadon;
        private System.Windows.Forms.Button btnPhieunhap;
        private System.Windows.Forms.Button btnNhacungcap;
        private System.Windows.Forms.Button btnQuanlysanpham;
        private System.Windows.Forms.Button btnQuanlykhachhang;
        private System.Windows.Forms.Button btnQuanlynhanvien;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnBaocao;
        private System.Windows.Forms.Button btnDangxuat;
        private System.Windows.Forms.Label label1;
    }
}