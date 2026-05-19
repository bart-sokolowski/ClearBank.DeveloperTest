

### Flow Overview

When `MakePayment` is called on `PaymentService`, the following steps are executed:

1. `AccountStoreProvider` resolves the active data store. It reads the configured `PaymentOptions` (bound from the `"Payment"` configuration section) and returns either `AccountDataStore` or `BackupAccountDataStore` based on the `DataStoreType` value. Both implement `IAccountStore`, so the service is decoupled from the underlying choice.

2. The account is retrieved via `GetAccount` using the debtor account number. If no account is found, a failure result with `ACCOUNT_NOT_FOUND` is returned.

3. `PaymentValidatorFactory` is queried for a validator matching the request's `PaymentScheme`. The factory is constructed from the injected set of `IPaymentValidator` implementations (Bacs, FasterPayments, Chaps) and exposes them via a dictionary keyed by `Scheme`. If no validator is registered for the scheme, `UNKNOWN_SCHEME` is returned.

4. The selected validator verifies that the account permits the scheme via `AllowedPaymentSchemes`, and applies any scheme-specific rules:
   - Bacs — scheme flag only
   - FasterPayments — scheme flag and sufficient balance
   - Chaps — scheme flag and account status of `Live`

   A failed check produces a `PaymentValidationResult` carrying the relevant `PaymentFailureReason`, which is propagated back as a failure result.

5. On successful validation, the requested amount is deducted from the account balance and persisted via `UpdateAccount`. `MakePaymentResult.Success()` is returned.

All dependencies are registered through `PaymentServiceCollectionExtensions.AddPaymentServices`, which binds `PaymentOptions` and registers the stores, provider, validators, factory, and service as singletons.

Component interaction:

```
PaymentService
  ├── IAccountStoreProvider ──► AccountDataStore | BackupAccountDataStore
  │       (selected via PaymentOptions.DataStoreType)
  └── IPaymentValidatorFactory ──► Bacs | FasterPayments | Chaps validator
```

Note: the balance update is a read-modify-write operation and is not transactional. Concurrent payments against the same account could result in lost updates. This matches the behaviour of the original implementation and was considered out of scope for the exercise.
