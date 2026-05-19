using ClearBank.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Validation
{
    public interface IPaymentValidator
    {
        PaymentScheme Scheme { get; }

        PaymentValidationResult Validate(Account account, MakePaymentRequest request);
    }
}
