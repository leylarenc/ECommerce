using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Models;

namespace Application.Commons.Response
{
    public class GenericResponse<T> : ResponseT<T>, IResponseT<T> 
    {
        public GenericResponse(ResponseType responseType, string message) : base(responseType, message)
        {
        }

        public GenericResponse(ResponseType responseType, T data) : base(responseType, data)
        {
        }

        public GenericResponse(T data, List<CustomValidationError> errors) : base(data, errors)
        {
        }

        public GenericResponse(ResponseType responseType, List<CustomValidationError> errors) : base(responseType, errors)
        {
        }
    }
}
