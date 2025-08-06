
using Application.Commons.Interfaces;

namespace Application.Customer.CQRS.Dto.CustomerSmartSearch
{
    public class ProductSearchDto : IDto
    {
        public  string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string Brand { get; set; }
        public int MainPrice { get; set; }
        public int DisplayPrice { get; set; }
        public int DiscountPercentage { get; set; }
        public string ImgUrl { get; set; }
    }
}
