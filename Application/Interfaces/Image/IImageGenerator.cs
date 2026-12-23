namespace Application.Interfaces.Image;

public interface IImageGenerator
{
    byte[] GenerateChatImage(string nameChat);
    byte[] GenerateUserAvatar(string userName);
}