using Disposito.Contract.Media;
using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services.Interfaces;

public interface IMediaService
{
    Task<Result<MediaResponse>> ListMedia(CancellationToken ct);
}