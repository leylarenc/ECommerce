
using System.Text;

namespace Application.Commons.Tools
{
    public class HashingHelper 
    {
        public static void CreatedPasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }


        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            //burda HMACSHA512 sınıfına passwordSalt(bu değer daha önce veritabanına kaydettiğimiz değer olmalı) gönderilir ve bize bu salta ait hasleme sınıfı döner
            //using kullanımı açılan sınıfı otomatik kaptmak için kullanılır 
            using (var hmac = new System.Security.Cryptography.HMACSHA512(passwordSalt))
            {
                //burda passworSalt ile ilişkili olan hmac sınıfım ham passwordu alıp buna karşılık gelen passwordHashi verir 
                var computeHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

                //bu for döngüsünde veri tabanındaki hash ile bizim oluşturduğumuz computeHash eşleştirme kontrolü yapılır, eğer bir eşleşme sorunu yoksa başarılı dönüş yapılır 
                for (int i = 0; i < computeHash.Length; i++)
                {
                    if (computeHash[i] != passwordHash[i])
                    {
                        return false;
                    }
                }
                return true;
               
            }
        }
    }
}
