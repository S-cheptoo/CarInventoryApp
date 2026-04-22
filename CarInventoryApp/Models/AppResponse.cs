namespace CarInventoryApp.Models
{
    public class AppResponse
    {
        public int Count { get; set; }
        public string Message { get; set; }
        public List<CarDto> Results { get; set; }

    }
}
