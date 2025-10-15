namespace BiodataTestAdaya.Models
{
    public class PersonModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int GenderId { get; set; }
        public string GenderName { get; set; } = string.Empty;
        public string HobbyName { get; set; } = string.Empty;
        public int Age { get; set; }
    }
}
