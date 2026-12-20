using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: bygger en begränsad exportmodell och ska serialisera den. Web skapar filmottagandet; säkerhetskänsliga Identity-fält tillhör aldrig exporten.
public class ProfileExportService : IProfileExportService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IProjectRepository _projectRepository;

    public ProfileExportService(IProfileRepository profileRepository, IProjectRepository projectRepository)
    {
        _profileRepository = profileRepository;
        _projectRepository = projectRepository;
    }

    public Task<ProfileExportDto> CreateExportAsync(string userId, CancellationToken cancellationToken = default)
    {
        // TODO VG7: Utgå från serverns userId och hämta egen aktiv profil via IProfileRepository. Hämta CV-poster och IProjectRepository.GetCreatedByProfileAsync. Mappa uttryckliga fält till ProfileExportDto, utan lösenordshash, säkerhetsstämpel eller kontoentitet.
        throw new NotImplementedException();
    }

    public byte[] Serialize(ProfileExportDto export)
    {
        // TODO VG7: Använd XmlSerializer(typeof(ProfileExportDto)) och en MemoryStream, serialisera export och returnera streamens byte-array. Låt Web sätta XML-innehållstyp och filnamn.
        throw new NotImplementedException();
    }
}
