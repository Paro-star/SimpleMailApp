namespace MailApp
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void cb_showPsswd_CheckedChanged(object sender, EventArgs e)
        {
            txt_psswd.UseSystemPasswordChar = (cb_showPsswd.Checked) ? false : true;
        }

        private void btn_dangNhap_Click(object sender, EventArgs e)
        {
            HomThu f = new HomThu();
            f.ShowDialog();
        }
    }
}
