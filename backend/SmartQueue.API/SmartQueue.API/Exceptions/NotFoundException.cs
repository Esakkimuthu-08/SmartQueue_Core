using SmartQueue.API.Constants;

namespace SmartQueue.API.Exceptions
{
    public class NotFoundException : AppException
    {
        public NotFoundException()
            : base(ErrorConstant.NotFound, 404) { }
    }
}
