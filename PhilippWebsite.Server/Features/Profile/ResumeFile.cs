
namespace PhilippWebsite.Server.Features.Profile
{
    public class ResumeFile
    {
        public string Path { get; private set; }
        public string ContentType { get; private set; }
        public string DownloadName { get; private set; }

        public ResumeFile(string path, string contentType, string downloadName)
        {
            this.Path = path;
            this.ContentType = contentType;
            this.DownloadName = downloadName;
        }
    }
}
