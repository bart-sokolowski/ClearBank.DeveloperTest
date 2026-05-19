using ClearBank.DeveloperTest.Types;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Data
{
    public class AccountStoreProvider : IAccountStoreProvider
    {
        private readonly IOptionsMonitor<PaymentOptions> _options;
        private readonly IReadOnlyDictionary<DataStoreType, IAccountStore> _stores;


        public AccountStoreProvider(IOptionsMonitor<PaymentOptions> options, AccountDataStore primary, BackupAccountDataStore backup)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _stores = new Dictionary<DataStoreType, IAccountStore>
            {
                [DataStoreType.Primary] = primary ?? throw new ArgumentNullException(nameof(primary)),
                [DataStoreType.Backup] = backup ?? throw new ArgumentNullException(nameof(backup))
            };
        }

        //Determines which store to use base on the type provided
        public IAccountStore GetStore()
        {
            var type = _options.CurrentValue.DataStoreType;
            if (!_stores.TryGetValue(type, out var store))
            {
                throw new InvalidOperationException($"Couldnt find account store for '{type}' type.");
            }

            return store;
        }
    }
}
