using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using BankProjekt;
using NUnit.Framework.Constraints;
using System.Windows.Forms;
using System.Reflection;

namespace Tests
{
    public class Test1
    {
        [Test]
        public void LoginFalse()
        {
            using (var context = new AppDbContext())
            {
                LoginForm loginform = new LoginForm();
                var idField = typeof(LoginForm).GetField("id", BindingFlags.NonPublic | BindingFlags.Instance);
                var pinField = typeof(LoginForm).GetField("pin", BindingFlags.NonPublic | BindingFlags.Instance);

                idField.SetValue(loginform, new TextBox { Text = "44" });
                pinField.SetValue(loginform, new TextBox { Text = "9999" });

                loginform.button1_Click(null, EventArgs.Empty);

                Assert.That(false.Equals(loginform.IsAccountManagerShown));

            }
        }
    }
}
