using Newtonsoft.Json;

namespace Application.Commons.Models
{
    public class ErrorDetails
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this); 
            //Json'ı stringe çevirmek için ya da stringe çevirilmiş modeli json'a çevirmek için
        }
    }
}
