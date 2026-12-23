using MediatR;
using Application.Commands.MessageCommand;
using Application.Interfaces.UserInterface;

public class SendMessageCommandHandler(IMessageRepository messageRepository, INotificationService notificationService, IUserRepository userRepository) : IRequestHandler<SendMessageCommand, bool>
{
    public async Task<bool> Handle(SendMessageCommand command, CancellationToken cancellationToken)
    {
        try
        {
            if (command.message.IsByte)
                await messageRepository.AddMessageByteTypeAsync(command.message);
            else
                await messageRepository.AddMessageTextTypeAsync(command.message);

            List<string> usersSessionKeys = await userRepository.GetUsersSessionKeyByIdAsync(command.UsersIdInChat);

            await notificationService.SendNotificationSendMessageAsync(usersSessionKeys, command.message);

            return true;
        }
        catch
        {
            throw;
            // throw new Exception("Не удалось отправить сообщение!");
        }
    }
}