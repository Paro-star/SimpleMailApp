using MailKit.Net.Imap;
using MailKit.Security;

namespace MailApp
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
            txt_psswd.UseSystemPasswordChar = true;
        }

        private void cb_showPsswd_CheckedChanged(object sender, EventArgs e)
        {
            txt_psswd.UseSystemPasswordChar = (cb_showPsswd.Checked) ? false : true;
        }

        private async void btn_dangNhap_Click(object sender, EventArgs e)
        {
            string email = txt_email.Text.Trim();
            string appPassword = txt_psswd.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(appPassword))
            {
                MessageBox.Show("Nhập đủ thông tin đã bạn ơi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btn_dangNhap.Enabled = false;
            string temp = btn_dangNhap.Text.Trim();
            btn_dangNhap.Text = "Đang đăng nhập ... ";

            try
            {
                await XacThucTaiKhoanAsync(email, appPassword);
                HomThu f = new HomThu(email, appPassword);
                FormNavigator.ChuyenForm(this, f);
            }
            catch(AuthenticationException ex)
            {
                MessageBox.Show("Mật khẩu hoặc tài khoảng không đúng, vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btn_dangNhap.Enabled = true;
                btn_dangNhap.Text = temp;
            }
        }

        public async Task XacThucTaiKhoanAsync(string email, string appPassword)
        {
            using var client = new ImapClient();
            await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync(email, appPassword);
            await client.DisconnectAsync(true);
        }
    }
}

