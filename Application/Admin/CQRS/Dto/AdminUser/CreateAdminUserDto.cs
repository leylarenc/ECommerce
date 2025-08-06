using Application.Commons.Interfaces;

namespace Application.Admin.CQRS.Dto.AdminUser
{
    public class CreateAdminUserDto : IDto
    {
        public string? Message { get; set; }
        public bool IsSuccess { get; set; }
    }
}
