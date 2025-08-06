
using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminCategory
{
    public class CreateCategoryDto : IDto
    {
        public string Message { get; set; }
    }
}
