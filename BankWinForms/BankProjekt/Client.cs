using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProjekt
{
    public class Client
    {
        public int id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int pin { get; set; }
        public int phone { get; set; }
        public int money { get; set; }

        public Client(string firstName, string lastName, int pin, int phone, int money)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.pin = pin;
            this.phone = phone;
            this.money = money;
        }

        public Client(int id, string firstName, string lastName, int pin, int phone, int money)
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;
            this.pin = pin;
            this.phone = phone;
            this.money = money;
        }
    }
}
