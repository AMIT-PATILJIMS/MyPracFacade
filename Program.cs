// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using Microsoft.Extensions.DependencyInjection;
using MyPracFacade;
using MyPracFacade.Services;

var serviceCollection = new ServiceCollection()
    .AddSingleton<IKycVerificationService, KycVerification>()
    .AddSingleton<IAccountService, AccountService>()
    .AddSingleton<BankFacade>()
    .BuildServiceProvider();

/*
var kycVerificationService = serviceCollection.GetService<IKycVerificationService>();
var accountService = serviceCollection.GetService<IAccountService>();

if (!kycVerificationService.VerifyKyc()) 
{
    Console.WriteLine("KYC Verification failed. Account opening failed");
    return;
}

accountService.CreateAccount();
*/

var facade = serviceCollection.GetService<BankFacade>();

facade.OpenAccount();

facade.Deposit(500);