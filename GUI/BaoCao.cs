using Microsoft.Reporting.WinForms;
using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using BUS;

namespace GUI
{
    public partial class BaoCao : Form
    {
        public BaoCao()
        {
            InitializeComponent();
        }

        private void BaoCao_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
        }

        public void NapDuLieuBaoCao(DataTable dt)
        {
            try
            {
                // QUAN TRỌNG: Tên file phải khớp với file thực tế trong Project (Report2.rdlc)
                string reportName = "Report2.rdlc";
                string reportPath = Path.Combine(Application.StartupPath, reportName);

                if (!File.Exists(reportPath))
                {
                    MessageBox.Show("Không tìm thấy file thiết kế tại: " + reportPath);
                    return;
                }

                reportViewer1.LocalReport.ReportPath = reportPath;
                reportViewer1.LocalReport.DataSources.Clear();

                // "DataSet1" phải khớp với tên trong file Dataset1.xsd
                ReportDataSource rds = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message);
            }

        }

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ tầng BUS thay vì lấy từ GridView của Form khác
            DataTable dt = BUS.BaoCao_BUS.LayDuLieuBaoCao();

            if (dt != null && dt.Rows.Count > 0)
            {
                NapDuLieuBaoCao(dt);
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để hiển thị!");
            }
        }

        private void ThucHienLoc()
        {
            // Lấy giá trị từ 2 ô DateTimePicker
            DateTime tuNgay = dtpTuNgay.Value;
            DateTime denNgay = dtpDenNgay.Value;

            if (tuNgay.Date > denNgay.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                return;
            }

            // Gọi tầng BUS
            DataTable dt = BUS.BaoCao_BUS.LocBaoCaoTheoNgay(tuNgay, denNgay);

            // Đổ vào Report
            NapDuLieuBaoCao(dt);
        }

        // Gán hàm này vào sự kiện ValueChanged của dtpTuNgay và dtpDenNgay
        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            ThucHienLoc();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            ThucHienLoc();
        }

    }
}