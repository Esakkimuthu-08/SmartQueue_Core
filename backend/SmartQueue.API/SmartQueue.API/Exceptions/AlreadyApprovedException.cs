using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class AlreadyApprovedException : AppException
    {
        public AlreadyApprovedException()
            : base(ErrorConstant.AlreadyApproved, 400)
        {
        }
    }
}
