namespace Url_Shortner.Models
{
    public class ShortUrl
    {

        public int Id { get; set; }

        public string OriginalUrl { get; set; } = "";

        public string ShortCode { get; set; } = "";

        public DateTime CrudDate { get; set; }


    }
}
