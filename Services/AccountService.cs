using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyPracFacade.Services
{
    public interface IAccountService {
        void CreateAccount();
        void CloseAccount();
        bool IsAccountActive();
    }
    public class AccountService : IAccountService
    {
        public void CloseAccount()
        {
            Console.WriteLine("Account deleted successfully");
        }

        public void CreateAccount()
        {
            Console.WriteLine("Account created successfully");
        }

        public bool IsAccountActive()
        {
            return true;
        }
    }
}
