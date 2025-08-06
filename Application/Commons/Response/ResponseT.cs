using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commons.Response
{
    public class ResponseT<T> : Response, IResponseT<T> 
      
    {
        public T? Data { get; set; }
        public List<CustomValidationError>? ValidationErrors { get; set; }

        public ResponseT(ResponseType responseType, string message) : base(responseType, message)
        {

        }
        public ResponseT(ResponseType responseType, T data) : base(responseType)
        {
            Data = data;
        }

        public ResponseT(T data, List<CustomValidationError> errors) : base(ResponseType.ValidationError)
        {
            ValidationErrors = errors;
            Data = data;
        }
        public ResponseT(ResponseType responseType, List<CustomValidationError> errors) : base(responseType)
        {
            ValidationErrors = errors;
        }

        //constructer içerisindeki constructra parametre atamak için base kullanılır
        //
    }
}
