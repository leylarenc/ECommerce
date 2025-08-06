using Application.Admin.CQRS.Dto.AdminCategory;
using Application.Admin.CQRS.Request.AdminCategory;
using Application.Commons.Enums;
using Application.Commons.Interfaces;
using Application.Commons.Response;
using Domain.EfCoreModels;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Admin.CQRS.Handler.AdminCategory
{
    public class GetAllCategoriesHandler(IRepository<Category> repository) : IRequestHandler<GetAllCategoriesRequest, GenericResponse<List<GetAllCategoriesDto>>>
    {
        public async Task<GenericResponse<List<GetAllCategoriesDto>>> Handle(GetAllCategoriesRequest request, CancellationToken cancellationToken)
        {
            // product tablosune birtane IsSale kolonu eklenmeli bool olarak.+

            // cancellationtoken ef coreda parametre olarak neden gönderilir.+
            var getData = await repository.GetQuery().ToListAsync(cancellationToken); 


            // ?? nedir nasıl çalışır.+
            // GroupBy nedir nasıl çalışır.+
            // Dictionary nedir ToDictionary nasıl çalışır.+
            var dto = getData
               .GroupBy(x => x.ParentCategory ?? 0)
               .ToDictionary(x => x.Key, x => x.ToList());

            List<GetAllCategoriesDto> BuildTree(int? parentId)
            {
                // if koşulu içerisindeki kontrol nasıl çalışır mantığı nedir.+
                if (!dto.TryGetValue(parentId ?? 0, out var children))
                    return new List<GetAllCategoriesDto>();


                // bir listede select kullanımı ne işe yarar nasıl çalışırız.+
                return children.Select(c => new GetAllCategoriesDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    ParentCategory = c.ParentCategory,
                    SubCategories = BuildTree(c.CategoryId)
                }).ToList();
            }

            var result = BuildTree(null); // Ana kategoriler (parent = null)

            return new GenericResponse<List<GetAllCategoriesDto>>(ResponseType.Success, result);
        }
    }
}
