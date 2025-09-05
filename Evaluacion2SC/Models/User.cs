namespace Evaluacion2SC.Models
{
    public class UserName
    {
        public string Title { get; set; }
        public string First { get; set; }
        public string Last { get; set; }
    }

    public class UserPicture
    {
        public string Large { get; set; }
        public string Medium { get; set; }
        public string Thumbnail { get; set; }
    }

    public class User
    {
        public UserName Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public UserPicture Picture { get; set; }
    }

    public class RandomUserResponse
    {
        public List<User> Results { get; set; }
    }
}
