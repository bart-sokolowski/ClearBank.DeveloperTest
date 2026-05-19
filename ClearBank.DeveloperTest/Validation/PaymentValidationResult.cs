using ClearBank.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Validation
{
    public struct PaymentValidationResult
    {
        public bool IsValid { get; }

        public PaymentFailureReason? FailureReason { get; }

        private PaymentValidationResult(bool isValid, PaymentFailureReason? failureReason)
        {
            IsValid = isValid;
            FailureReason = failureReason;
        }

        public static PaymentValidationResult Success()
        {
            return new PaymentValidationResult(true, null);
        }

        public static PaymentValidationResult Fail(PaymentFailureReason reason)
        {
            return new PaymentValidationResult(false, reason);
        }
    }
}
