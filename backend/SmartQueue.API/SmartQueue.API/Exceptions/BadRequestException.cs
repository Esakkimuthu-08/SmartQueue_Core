using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class BadRequestException : AppException
    {
        public BadRequestException()
            : base(ErrorConstant.BadRequest, 400)
        {
        }

        public BadRequestException(string message)
            : base(message, 400)
        {
        }
    }
}
