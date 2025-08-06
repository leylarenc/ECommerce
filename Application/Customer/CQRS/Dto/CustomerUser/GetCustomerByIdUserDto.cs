using Application.Commons.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Customer.CQRS.Dto.CustomerUser
{
    public class GetCustomerByIdUserDto : IDto
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string? PhoneNo { get; set; }

        public DateOnly CreatedAt { get; set; }
    }
}
