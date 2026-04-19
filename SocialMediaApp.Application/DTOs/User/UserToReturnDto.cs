namespace SocialMediaApp.Application.DTOs.User
{
    public class UserToReturnDto
    {
        public string DisplayName { get; set; }
        public string username { get; set; }
        public string ProfilePicture { get; set; }
        public string CoverPicture { get; set; }
        public int PostsCount { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public string Bio { get; set; }
        public DateTime CreatedAt { get; set; }
        public AddressToReturnDto Address { get; set; }
        public List<SocialLinkToReturnDto> SocialLinks { get; set; }
    }
}
