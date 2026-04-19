namespace SocialMediaApp.Application.DTOs.Friend
{
    public class UserFollowDto
    {
        public string UserId { get; set; }
        public string DisplayName { get; set; }
        public string ProfilePicture { get; set; }
        public int MutualFriends { get; set; }
    }
}
