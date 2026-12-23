public record QueryUpdateMessageStatus(
    int UserId,
    string UserSessionKey,
    int MessageId,
    int ChatId
);