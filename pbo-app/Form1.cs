using System.Security.Cryptography.X509Certificates;

namespace pbo_app
{
    public partial class Form1 : Form
    {
        private string username;
        private string password;
        public Form1()
        {
            InitializeComponent();
            username = "user123";
            password = "pass123";
            TBpassword.UseSystemPasswordChar = true;
        }

        private void BTNlogin_Click(object sender, EventArgs e)
        {
            string user = TBusername.Text;
            string pass = TBpassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Username & Password wajib diisi!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (user == username && pass == password)
            {
                MessageBox.Show("Berhasil Login", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            } else
            {
                MessageBox.Show("Username atau Password salah. Silahkan coba lagi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
