using Application.Commons.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commons.Interfaces
{
    public interface IResponseT <T> : IResponse 
    {
        T? Data { get; set; }
        List<CustomValidationError>? ValidationErrors { get; set; }
    }
}
