namespace ClearBank.DeveloperTest.Types
{
    public class MakePaymentResult
    {
        public bool IsSuccess { get; set; }
        public PaymentFailureReason? FailureReason { get; set; }
        public string? Message { get; set; }

        private MakePaymentResult(bool isSuccess, PaymentFailureReason? failureReason = null, string? message = null) { 
            IsSuccess = isSuccess;
            FailureReason = failureReason;
            Message = message;
        } 

        public static MakePaymentResult Success(string? message = null)
        {
            return new MakePaymentResult (true, null, message);
        }
        public  static MakePaymentResult Fail(PaymentFailureReason reason, string? message = null)
        {
            return new MakePaymentResult(false, reason, message);
        }
    }
}
