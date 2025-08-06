
namespace Application.Commons.Models
{
    public class PagingRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int Skip => (Page - 1) * PageSize; // işlem sonucu gelen değer kadar veriyi atla ve pagesize kadar değer getir
    }
}
