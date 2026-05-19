using ClearBank.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Validation
{
    public class BacsPaymentValidator : IPaymentValidator
    {
        public PaymentScheme Scheme => PaymentScheme.Bacs;

        public PaymentValidationResult Validate(Account account, MakePaymentRequest request)
        {
            if (!account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.Bacs))
            {
                return PaymentValidationResult.Fail(PaymentFailureReason.SCHEME_NOT_ALLOWED);
            }

            return PaymentValidationResult.Success();
        }
    }
}
