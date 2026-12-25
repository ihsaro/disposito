using System.Globalization;
using Disposito.SharedKernel.Contracts.Items;

namespace Disposito.Web.Display;

public static class ItemDisplay
{
    extension(ItemResponse src)
    {
        /// <summary>
        /// Day of the upload, as disposable cameras print it on their pictures
        /// </summary>
        public string DateStamp =>
            src.UploadedAtUtc.ToString(@"\'yy MM dd", CultureInfo.InvariantCulture);

        public string DownloadUrl => $"/media/{src.ItemId}/download";

        /// <summary>
        /// Whether browsers can show the file, the others only being able to be downloaded
        /// </summary>
        public bool IsViewable =>
            src.ContentType
                is not (
                    "image/heic"
                    or "image/heif"
                    or "video/3gpp"
                    or "video/x-matroska"
                    or "video/x-msvideo"
                );

        public bool IsVideo => src.ContentType.StartsWith("video/");

        public string Kind => src.IsVideo ? "video" : "photo";

        public string MediaUrl => $"/media/{src.ItemId}";
    }
}
