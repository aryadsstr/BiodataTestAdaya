namespace BiodataTestAdaya.Models
{
    public class SubmitModel
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public List<PersonModel> Payload { get; set; } = new();
    }
}
