using MimeKit;

namespace MailApp
{
    public partial class MailItem : UserControl
    {
        public MimeMessage? messageData { get; private set; }

        public event EventHandler<MimeMessage?> MailClicked;
        
        public MailItem()
        {
            InitializeComponent();
            this.ResizeRedraw = true;
            ClickEvent(this);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using var pen = new Pen(Color.Black, 1);
            e.Graphics.DrawLine(pen, 0, this.Height - 1, this.Width, this.Height - 1);
        }
        public void GanDuLieu(MimeMessage message)
        {
            messageData = message;

            string nguoiGui = message.From.Mailboxes.FirstOrDefault()?.Name;
            string tieuDe = string.IsNullOrWhiteSpace(message.Subject) ? "" : message.Subject;
            string thoiGian = message.Date.ToLocalTime().ToString("dd/MM HH:mm");

            lb_nguoiGui.Text = nguoiGui;
            lb_noiDungTT.Text = tieuDe;
            lb_thoiGian.Text = thoiGian;
        }

        private void ClickEvent(Control parent)
        {
            parent.Click += OnItemClick;
            parent.MouseEnter += (s, e) => this.BackColor = Color.FromArgb(242, 245, 250);
            parent.MouseLeave += (s, e) => this.BackColor = Color.White;

            foreach (Control child in parent.Controls)
            {
                ClickEvent(child);
            }
        }
        private void OnItemClick(object? sender, EventArgs e)
        {
            if(messageData != null)
            {
                MailClicked?.Invoke(this, messageData);
            }
        }
    }
}
