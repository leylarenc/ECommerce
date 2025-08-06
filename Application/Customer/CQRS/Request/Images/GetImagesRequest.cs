
using Application.Commons.Response;
using Application.Customer.CQRS.Dto.Images;
using MediatR;

namespace Application.Customer.CQRS.Request.Images
{
    public class GetImagesRequest : IRequest<GenericResponse<GetImageDto>>
    {
        public string ImageName { get; set; }

        public GetImagesRequest(string imageName)
        {
            ImageName = imageName;
        }
    }
}
