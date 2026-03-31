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
    public partial class AccountManager : Form
    {
        public Client client { get; set; }

        public AccountManager(Client client)
        {
            this.client = client;
            InitializeComponent();
            UpdateMoneyLabel();
            LoadTransactions();
            LoadPersonalInfo();
        }

        private void LoadPersonalInfo()
        {
            firstNameLabel.Text = client.firstName;
            lastNameLabel.Text = client.lastName;
        }

        private void UpdateMoneyLabel()
        {
            using (var context = new AppDbContext())
            {
                moneyAmountLabel.Text = context.Clients.Find(client.id).money.ToString();
            }
        }

        private void LoadTransactions()
        {
            using (var context = new AppDbContext())
            {
                var transactions = context.Transactions
                .Where(t => t.clientId == client.id)
                .Select(t => new { t.money, t.transactionType })
                .ToList();
                transactionsDataGridView.DataSource = transactions;
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    context.Clients.Find(client.id).money += Convert.ToInt32(amount.Text);
                    Transaction transaction = new Transaction(client.id, Convert.ToInt32(amount.Text), "Deposit");
                    context.Transactions.Add(transaction);
                    context.SaveChanges();
                    UpdateMoneyLabel();
                    LoadTransactions();
                }
                catch (Exception ex) 
                {
                   Console.WriteLine(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    if (context.Clients.Find(client.id).money >= Convert.ToInt32(amount.Text)) {
                        context.Clients.Find(client.id).money -= Convert.ToInt32(amount.Text);
                        Transaction transaction = new Transaction(client.id, Convert.ToInt32(amount.Text), "Withdrawal");
                        context.Transactions.Add(transaction);
                        context.SaveChanges();
                        UpdateMoneyLabel();
                        LoadTransactions(); }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                try
                {
                    if (context.Clients.Find(client.id).money >= Convert.ToInt32(amount.Text))
                    {
                        context.Clients.Find(client.id).money -= Convert.ToInt32(amount.Text);
                        context.Clients.Find(Convert.ToInt32(accountid.Text)).money += Convert.ToInt32(amount.Text);
                        Transaction transaction = new Transaction(client.id, Convert.ToInt32(amount.Text), "Outgoing transfer");
                        context.Transactions.Add(transaction);
                        transaction = new Transaction(Convert.ToInt32(accountid.Text), Convert.ToInt32(amount.Text), "Incoming transfer");
                        context.Transactions.Add(transaction);
                        context.SaveChanges();
                        UpdateMoneyLabel();
                        LoadTransactions();
                    }
                }
                catch (Exception ex) 
                { 
                    Console.WriteLine(); 
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }
    }
}
