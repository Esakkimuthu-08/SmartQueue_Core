using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class AccountExistsException : AppException
    {
        public AccountExistsException()
            : base(ErrorConstant.AccountExist, 409) { }
    }
}
