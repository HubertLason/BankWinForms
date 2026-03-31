using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankProjekt
{
    public partial class LoginForm : Form
    {
        public bool IsAccountManagerShown { get; private set; } = false;
        public LoginForm()
        {
            InitializeComponent();
        }

        public void button1_Click(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    var client = context.Clients.Find(Convert.ToInt32(id.Text));
                    if (client.pin == Convert.ToInt32(pin.Text))
                    {
                        AccountManager accountManager = new AccountManager(client);
                        accountManager.Shown += (s, args) => IsAccountManagerShown = true;
                        accountManager.Show();
                        this.Close();
                    }
                }
                catch (Exception ex) 
                { 
                    Console.WriteLine(ex.ToString());
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new CreateAccountForm().Show();
            this.Close ();
        }
    }
}
