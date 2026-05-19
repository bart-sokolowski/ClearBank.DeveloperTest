using ClearBank.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Validation
{
    public interface IPaymentValidatorFactory
    {
        bool TryGetValidator(PaymentScheme scheme, out IPaymentValidator validator);
    }
}
