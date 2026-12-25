using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class AccountPendingException : AppException
    {
        public AccountPendingException()
            : base(ErrorConstant.AccountPending, 400)
        {
        }
    }

}
