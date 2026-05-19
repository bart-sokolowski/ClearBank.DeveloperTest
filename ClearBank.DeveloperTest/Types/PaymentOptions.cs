using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Types
{
    public class PaymentOptions
    {
        public const string SectionName = "Payment";

        public DataStoreType DataStoreType { get; set; } = DataStoreType.Primary;
    }
}
