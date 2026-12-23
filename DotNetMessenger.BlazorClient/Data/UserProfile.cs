public class UserProfile
{
    public string UserName { get; set; }
    public string UserTag { get; set; }

    public int? UserId { get; set; }

    public DateTime TimeLastOnline { get; set; }

    public byte[] UserImage { get; set; }
}