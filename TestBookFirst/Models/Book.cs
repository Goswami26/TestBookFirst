using System.Globalization;

namespace TestBookFirst.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime Created { get; set; } = DateTime.Now;
        public float price { get; set; }
        public String PublisherName { get; set; } = string.Empty ;
        public string PublisherAddress { get; set;} = string.Empty ;
    }
}
