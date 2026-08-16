using MyPracFacade.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace MyPracFacade
{
    public class BankFacade
    {
        private IKycVerificationService _kyc;
        private IAccountService _account;
        public BankFacade(IKycVerificationService kyc, IAccountService account) 
        {
            _kyc = kyc;
            _account = account;
        }

        public void OpenAccount() 
        {
            if (!_kyc.VerifyKyc())
            {
                Console.WriteLine("KYC Verification failed. Account opening failed");
                return;
            }

            _account.CreateAccount();
        }

        public void Deposit(int amount) 
        {
            if (!_account.IsAccountActive()) {
                Console.WriteLine("Account is not Active deposit failed");
                return;
            }

            Console.WriteLine($"Amount rupees {amount} deposit successfully");
        }

        public void Withdraw(int amount) 
        {
            if (!_account.IsAccountActive())
            {
                Console.WriteLine("Account is not Active deposit failed");
                return;
            }

            Console.WriteLine($"Amount rupees {amount} is debited from your account");
        }
    }
}
