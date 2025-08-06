

using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminCategory
{
    public class GetAllCategoriesDto : IDto
    { 
        public int CategoryId { get; set; }

        public int? ParentCategory { get; set; }       

        public string CategoryName { get; set; }

        public List<GetAllCategoriesDto> SubCategories { get; set; }
    }
}
