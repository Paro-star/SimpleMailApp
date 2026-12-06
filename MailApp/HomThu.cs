namespace MailApp
{
    public partial class HomThu : Form
    {

        private readonly string _email, _appPassword;
        public HomThu(string email, string appPassword)
        {
            InitializeComponent();
            _email = email;
            _appPassword = appPassword;
        }

        public void btn_soanThu_Click(object sender, EventArgs e)
        {
            SoanThu f = new SoanThu();
            f.Show();
        }
    }
}
