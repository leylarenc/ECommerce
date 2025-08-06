

using Application.Commons.Enums;

namespace Application.Commons.Interfaces
{
    public interface IResponse
    {
        //interface içerisinde sadece değişkenin tipi tanımlanır
         string? Message { get; set; }
         ResponseType ResponseType { get; set; }
    }
}
