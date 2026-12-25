using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class UnauthorizedException : AppException
    {
        public UnauthorizedException()
            : base(ErrorConstant.Unauthorized, 401) { }
    }
}
