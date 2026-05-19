using ClearBank.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Validation
{
    public class FasterPaymentsPaymentValidator : IPaymentValidator
    {
        public PaymentScheme Scheme => PaymentScheme.FasterPayments;

        public PaymentValidationResult Validate(Account account, MakePaymentRequest request)
        {
            if (!account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.FasterPayments))
            {
                return PaymentValidationResult.Fail(PaymentFailureReason.SCHEME_NOT_ALLOWED);
            }

            if (account.Balance < request.Amount)
            {
                return PaymentValidationResult.Fail(PaymentFailureReason.INSUFFICIENT_FUNDS);
            }

            return PaymentValidationResult.Success();
        }
    }
}
