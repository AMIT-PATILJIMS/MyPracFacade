using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyPracFacade.Services
{
    public interface IKycVerificationService {
        bool VerifyKyc();
    }
    public class KycVerification : IKycVerificationService
    {
        public bool VerifyKyc()
        {
            Console.WriteLine("KYC verified successfully");
            return true;
        }
    }
}
