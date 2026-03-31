using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankProjekt
{
    public partial class CreateAccountForm : Form
    {
        public CreateAccountForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var client = new Client(firstName.Text, lastName.Text, Convert.ToInt32(pin.Text), Convert.ToInt32(phone.Text), 0);

                var validationResult = new CreateClientValidator().Validate(client);

                if (validationResult.IsValid == false)
                {
                    Console.WriteLine("error");
                    return;
                }


                using (var context = new AppDbContext())
                {
                    context.Clients.Add(client);
                    context.SaveChanges();
                    newAccountIdMessage.Text = "Your client ID: " + client.id.ToString();

                }
            }

            catch (Exception ex) 
            {
                Console.WriteLine("error");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }
    }
}
