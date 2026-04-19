namespace SocialMediaApp.Application.DTOs.Friend
{
    public class SuggestedFriendsDto
    {
        public string userId { get; set; }
        public string DisplayName { get; set; }
        public string ProfilePicture { get; set; }
        public string Username { get; set; }
        public int MutualFriends { get; set; }
    }
}
