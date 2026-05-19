using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Types
{
    public enum PaymentFailureReason
    {
        ACCOUNT_NOT_FOUND,
        SCHEME_NOT_ALLOWED,
        INSUFFICIENT_FUNDS,
        ACCOUNT_NOT_LIVE,
        UNKNOWN_SCHEME
    }
}
