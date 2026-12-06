using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;

namespace MailApp
{
    public partial class HomThu : Form
    {
        private readonly string _email;
        private readonly string _appPassword;

        public HomThu(string email, string appPassword)
        {
            InitializeComponent();
            _email = email;
            _appPassword = appPassword;
            this.Load += btn_lamMoi_Click;
        }

        private async void btn_lamMoi_Click(object sender, EventArgs e)
        {
            btn_lamMoi.Enabled = false;
            await TaiDanhSachEmailAsync();
            btn_lamMoi.Enabled = true;
        }

        private async Task TaiDanhSachEmailAsync(int SoLuong = 20)
        {
            flpn_frame.Controls.Clear();

            try
            {
                using var client = new ImapClient();
                await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(_email, _appPassword);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                if (inbox.Count == 0)
                {
                    await client.DisconnectAsync(true);
                    return;
                }

                var query = SearchQuery.DeliveredAfter(DateTime.UtcNow.AddDays(-7));
                var uids = await inbox.SearchAsync(query);
                var uidsMoiNhat = uids.TakeLast(SoLuong).Reverse().ToList();

                var items = new List<MailItem>();

                foreach (var uid in uidsMoiNhat)
                {
                    MimeMessage message = await inbox.GetMessageAsync(uid);

                    var item = new MailItem
                    {
                        Width = Math.Max(200, flpn_frame.ClientSize.Width - 25)
                    };
                    item.GanDuLieu(message);
                    item.MailClicked += MoDocThu;

                    items.Add(item);
                }

                flpn_frame.Controls.AddRange(items.ToArray());
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void MoDocThu(object? sender, MimeMessage message)
        {
            DocThu docThuForm = new DocThu(message);
            FormNavigator.MoFormCon(this, docThuForm);
        }

        private void btn_soanThu_Click(object sender, EventArgs e)
        {
            SoanThu f = new SoanThu(_email, _appPassword);
            FormNavigator.MoFormCon(this, f);
        }
    }
}