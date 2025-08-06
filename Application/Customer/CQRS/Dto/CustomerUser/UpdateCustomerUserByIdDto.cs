using Application.Commons.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Customer.CQRS.Dto.CustomerUser
{
    public class UpdateCustomerUserByIdDto : IDto

    {
        public string? Message { get; set; }

        public bool IsSuccess { get; set; }
    }
}
