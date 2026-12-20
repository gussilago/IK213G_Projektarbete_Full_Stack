using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: samordnar profiluppslag och meddelanderepository. Mottagarens autentiserade profil måste kontrolleras för alla privata inkorgsåtgärder.
public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MessageService(IMessageRepository messageRepository, IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _messageRepository = messageRepository;
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    public Task SendAsync(SendMessageDto input, string? senderUserId, CancellationToken cancellationToken = default)
    {
        // TODO G11: Om senderUserId finns, hämta avsändarens aktiva profil via GetActiveByUserIdAsync och avbryt om den saknas.
        // Anropa GetVisibleByIdAsync för mottagaren med härledd autentiseringsstatus. Registrerat SenderName byggs av hela för- och efternamnet
        // med ett mellanrum (max 201). Vid anonymt anrop krävs ett namn på max 100 tecken. Ignorera inskickat anonymt namn för inloggade.
        // Validera innehåll, skapa Message med serverns tid, lägg till via IMessageRepository och spara IUnitOfWork.
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<MessageDto>> GetInboxAsync(string userId, CancellationToken cancellationToken = default)
    {
        // TODO G13/VG3: Hämta aktiv mottagarprofil via GetActiveByUserIdAsync och dess meddelanden med GetReceivedAsync.
        // Kontrollera registrerade avsändares aktiva status via en explicit fråga. Bevara meddelandet men ersätt inaktiv avsändares namn med neutral visningstext i MessageDto.
        // Mappa enbart godkända fält och returnera listan.
        throw new NotImplementedException();
    }

    public Task<MessageDto?> GetReceivedMessageAsync(string userId, int messageId, CancellationToken cancellationToken = default)
    {
        // TODO VG4: Hämta aktiv mottagarprofil med serverns userId via GetActiveByUserIdAsync och enbart den begärda posten via IMessageRepository.GetByIdAsync.
        // Jämför RecipientProfileId med den egna profilens ID. Returnera null vid saknad eller obehörig post; ID:t från URL är inget bevis på åtkomst.
        // Mappa till MessageDto och dölj inaktiv registrerad avsändares identitet som i inkorgen. Ladda inte hela inkorgen.
        throw new NotImplementedException();
    }

    public Task MarkAsReadAsync(string userId, int messageId, CancellationToken cancellationToken = default)
    {
        // TODO G13: Hämta aktiv profil och meddelande med IMessageRepository.GetByIdAsync. Kontrollera RecipientProfileId; sätt ReadAtUtc endast om oläst och spara IUnitOfWork.
        throw new NotImplementedException();
    }

    public Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default)
    {
        // TODO G14: Hämta aktiv mottagarprofil med userId och returnera IMessageRepository.CountUnreadAsync för profilens ID.
        throw new NotImplementedException();
    }

    public Task DeleteAsync(string userId, int messageId, CancellationToken cancellationToken = default)
    {
        // TODO VG4: Efter bekräftad POST, hämta aktiv profil och meddelande på nytt. Kontrollera RecipientProfileId mot den egna profilen
        // oberoende av den tidigare GET-bekräftelsen. Anropa Remove och IUnitOfWork.SaveChangesAsync först vid godkänt ägarskap.
        // Hantera saknad eller obehörig post utan ändring.
        throw new NotImplementedException();
    }
}
