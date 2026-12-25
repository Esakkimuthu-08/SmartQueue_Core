using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class ForbiddenException : AppException
    {
        public ForbiddenException()
            : base(ErrorConstant.FORBIDDEN_MESSAGE,403)
        {

        }
    }
}
