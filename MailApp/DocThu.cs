using Microsoft.Web.WebView2.Core;
using MimeKit;
using System.Net;

namespace MailApp
{
    public partial class DocThu : Form
    {
        private readonly MimeMessage _message;

        public DocThu(MimeMessage message)
        {
            InitializeComponent();
            _message = message;
            this.Load += DocThu_Load;
        }

        private async void DocThu_Load(object? sender, EventArgs e)
        {
            lb_tieuDe.Text = string.IsNullOrWhiteSpace(_message.Subject) ? "(Không có tiêu đề)" : _message.Subject;
            lb_nguoiGui.Text = _message.From.ToString();
            lb_thoiGian.Text = _message.Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

            try
            {
                await webView21.EnsureCoreWebView2Async();

                string html = LayNoiDungHtml(_message);
                webView21.NavigateToString(html);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không tải được nội dung thư: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string LayNoiDungHtml(MimeMessage message)
        {
            const string forceLightStyle = @"
<style>
  :root { color-scheme: light; }
  html, body {
    background-color: #ffffff !important;
    color: #1f2328 !important;
    font-family: 'Segoe UI', Arial, sans-serif;
    font-size: 14px;
    line-height: 1.5;
  }
</style>";

            if (!string.IsNullOrEmpty(message.HtmlBody))
            {
                return forceLightStyle + message.HtmlBody;
            }

            string plainText = message.TextBody ?? string.Empty;
            string encoded = WebUtility.HtmlEncode(plainText)
                .Replace("\r\n", "<br>")
                .Replace("\n", "<br>");

            return $@"<!DOCTYPE html>
<html>
<head>
<meta charset=""utf-8"">
{forceLightStyle}
</head>
<body>{encoded}</body>
</html>";
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}