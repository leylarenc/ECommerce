using Application.Customer.CQRS.Dto.CustomerUser;

namespace Application.Commons.Interfaces
{
    public interface IToken
    {
        TokenDto CreateAccessToken(int minute,string userEmail); //JWT'nin bir diğer ismi
        TokenDto CreateIdAccessToken(int minute,int userId);
    }
}
