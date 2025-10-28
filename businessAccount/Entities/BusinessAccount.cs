using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessAccount.Entities
{
     class BusinessAccount : Account /*BussinessAccount é uma subclasse de Account herdando tudo que a mesma possui*/
    {
        public double LoanLimit { get; set; }
        public BusinessAccount() {
        }

        public BusinessAccount(int number, string holder, double balance, double loanLimit) 
            : base(number, holder, balance) /*base é usado para chamar o construtor da superclasse*/
        {
            LoanLimit = loanLimit;
        }

        public void Loan(double amount) { 
            if (amount <= LoanLimit) {
                Balance += amount;
            }
        }
    }
}
