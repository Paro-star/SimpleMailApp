using System.Runtime.CompilerServices;

namespace MailApp
{
    public static class FormNavigator
    {
        public static void ChuyenForm(Form from, Form to, bool CloseFromWhenToCloses = true)
        {
            if(CloseFromWhenToCloses)
            {
                to.FormClosed += (s, e) => from.Close();
            }

            to.Show();
            from.Hide();
        }

        public static void MoFormCon(Form cha, Form con)
        {
            con.StartPosition = FormStartPosition.CenterParent;
            con.ShowDialog(cha);
        }
    }
}
