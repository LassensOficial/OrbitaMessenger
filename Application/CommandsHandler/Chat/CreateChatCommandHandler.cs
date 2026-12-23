using MediatR;
using Application.Interfaces.Image;
using System.Data;
using Domain.Entities.Chats;
using Application.Interfaces.UserInterface;

public class CreateChatCommandHandler(IChatRepository chatRepository, IImageGenerator image, INotificationService notificationService, IUserRepository userRepository) : IRequestHandler<CreateChatCommand, bool>
{
    public async Task<bool> Handle(CreateChatCommand command, CancellationToken cancellationToken)
    {
        try
        {
            Chat chat = new();

            if (command.ChatImage != null)
            {
                chat = await chatRepository.CreateChatAsync(command.UsersIdInChat, command.ChatName, command.IsGroup, command.ChatImage);
            }
            else
            {
                chat = await chatRepository.CreateChatAsync(command.UsersIdInChat, command.ChatName, command.IsGroup, image.GenerateChatImage(command.ChatName));
            }

            List<string> usersSessionKeys = await userRepository.GetUsersSessionKeyByIdAsync(command.UsersIdInChat);

            await notificationService.SendNotificationCreateNewChat(usersSessionKeys, chat);
        }
        catch
        {
            throw;
        }

        return true;
    }
}