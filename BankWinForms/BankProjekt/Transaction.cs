using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProjekt
{
    public class Transaction
    {
        public int id { get; set; }
        public int clientId { get; set; }
        public int money { get; set; }
        public string transactionType { get; set; }

        public Transaction(int clientId, int money, string transactionType)
        {
            this.clientId = clientId;
            this.money = money;
            this.transactionType = transactionType;
        }
    }
}
