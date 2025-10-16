using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLThuVien_Form
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                frm_DangNhap loginForm = new frm_DangNhap();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    frm_HomePage home = new frm_HomePage();
                    home.HienThiThongTinDangNhap(loginForm.ThuThuDangNhap);
                    if (home.ShowDialog() != DialogResult.Retry)
                    {
                        break; 
                    }
                }
                else
                {
                    break;
                }
            }
        }
    }
}
