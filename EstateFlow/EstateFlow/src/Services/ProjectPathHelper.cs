//will be deleted in the future
namespace EstateFlow.src.Services
{
    public static class ProjectPathHelper
    {
        public static string GetDataFilePath(string fileName)
        {
            return Path.Combine(FindProjectDirectory(), fileName);
        }

        private static string FindProjectDirectory()
        {
            foreach (string startPath in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                DirectoryInfo? directory = new(startPath);
                while (directory != null)
                {
                    if (File.Exists(Path.Combine(directory.FullName, "EstateFlow.csproj")))
                        return directory.FullName;

                    directory = directory.Parent;
                }
            }

            return Directory.GetCurrentDirectory();
        }
    }
}