public interface IFileHander
{
    void ReadFileContent(string? filePath);
    void AppendFileContent(string? filePath, string? content);
}