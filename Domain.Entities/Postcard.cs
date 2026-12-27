namespace Domain.Entities;

public class Postcard
{
    public Guid Id { get; set; }

    // Отправитель
    public Guid SenderId { get; set; }
    public User Sender { get; set; } = null!;

    // Получатель
    public Guid ReceiverId { get; set; }
    public User Receiver { get; set; } = null!;

    // Информация об открытке
    public required string PostcardCode { get; set; }
    public PostCardStatus Status { get; set; } = PostCardStatus.Created;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SentAt { get; set; }
    public DateTimeOffset? GetAt { get; set; }

    // города отправителя и получателя, адрес получателя могут измениться со временем
    // города отправителя и получателя для истории
    public required string SenderSettlement { get; set; }
    public required string ReceiverSettlement { get; set; }

    // данные, которые указываются при отправке открытки: город, адрес, индекс, ФИО получателя
    public required string FullAddressInformation { get; set; } 
}
