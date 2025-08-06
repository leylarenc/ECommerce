using Application.Admin.CQRS.Dto.AdminBrand;
using Application.Commons.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Admin.CQRS.Request.AdminBrand
{
    public class CreateBrandRequest : IRequest<GenericResponse<CreateBrandDto>>
    {
        public string BrandName { get; set; }
        public byte[]? BrandLogo { get; set; }
    }
}
