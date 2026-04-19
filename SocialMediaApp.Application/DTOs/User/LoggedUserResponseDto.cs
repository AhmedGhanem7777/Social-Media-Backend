namespace SocialMediaApp.Application.DTOs.User
{
    public class LoggedUserResponseDto
    {
        public string DisplayName { get; set; }
        public string UserName { get; set; }
        public string ProfilePicture { get; set; }
        public string CoverPicture { get; set; }
        public string Bio { get; set; }
        public DateTime CreatedAt { get; set; }
        public AddressToReturnDto Address { get; set; }
        public List<SocialLinkToReturnDto> SocialLinks { get; set; }
        public int PostsCount { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }

    }
}
