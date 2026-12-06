using MimeKit;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace MailApp
{
    public partial class SoanThu : Form
    {
        private readonly string _email, _appPassword;
        private readonly List<string> _dsFile = new List<string>();
        public SoanThu(string email, string appPassword)
        {
            InitializeComponent();
            _email = email;
            _appPassword = appPassword;
        }

        private async void btn_gui_Click(object sender, EventArgs e)
        {
            string to = txt_nguoiNhan.Text.Trim();
            string tieuDe = txt_tieuDe.Text.Trim();
            string noiDung = rtxt_noiDung.Text.Trim();

            if (string.IsNullOrWhiteSpace(to))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ người nhận.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btn_gui.Enabled = false;

            try
            {
                var thu = new MimeMessage();
                thu.From.Add(MailboxAddress.Parse(_email));
                thu.To.Add(MailboxAddress.Parse(to));
                thu.Subject = tieuDe;

                var than = new BodyBuilder{ TextBody = noiDung };
                foreach(var file in _dsFile)
                {
                    than.Attachments.Add(file);
                }
                thu.Body = than.ToMessageBody();

                using var may = new SmtpClient();
                await may.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
                await may.AuthenticateAsync(_email, _appPassword);
                await may.SendAsync(thu);

                MessageBox.Show("Gửi thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btn_gui.Enabled = true;
                flpn_dinhKem.Controls.Clear();
                _dsFile.Clear();
            }
        }

        private async void btn_them_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn tệp hoặc ảnh đính kèm",
                Multiselect = true,
                Filter = "Tất cả tệp (*.*)|*.*|Hình ảnh (*.png;*.jpg;*.jpeg;*.webp)|*.png;*.jpg;*.jpeg;*.webp|Tài liệu (*.pdf;*.docx;*.xlsx;*.txt)|*.pdf;*.docx;*.xlsx;*.txt"
            };

            if(ofd.ShowDialog() == DialogResult.OK)
            {
                foreach(var filePath in ofd.FileNames)
                {
                    if (!_dsFile.Contains(filePath))
                    {
                        _dsFile.Add(filePath);
                    }
                }
            }
        }

        private void HienThiChipFile(string filePath)
        {
            var chip = new Button
            {
                Text = $"{Path.GetFileName(filePath)}  ✕",
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(235, 240, 248),
                Margin = new Padding(3),
                Tag = filePath
            };

            chip.Click += (_, _) =>
            {
                _dsFile.Remove(filePath);
                flpn_dinhKem.Controls.Remove(chip);
                chip.Dispose();
            };

            flpn_dinhKem.Controls.Add(chip);
        }
    }
}
