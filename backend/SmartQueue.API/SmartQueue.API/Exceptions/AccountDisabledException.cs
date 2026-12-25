using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class AccountDisabledException : AppException
    {
        public AccountDisabledException()
            : base(ErrorConstant.AccountDisabled, 403)
        {
        }
    }
}
