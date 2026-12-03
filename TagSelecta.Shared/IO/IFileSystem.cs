namespace TagSelecta.Shared.IO;

public interface IFileSystem
{
    void Move(string sourceFileName, string destFileName);
    void CreateDirectory(string getDirectoryName);
    bool Exists(string path);
    bool IsDirectoryEmpty(string path);
    void DeleteDirectory(string path, bool recursive = false);
    string[] GetFiles(string path);
    void Copy(string sourceFileName, string destFileName);
    string ReadAllText(string path);
    Task<string> ReadAllTextAsync(string path, CancellationToken token);
    Task WriteAllTextAsync(string path, string contents, CancellationToken token);
    byte[] ReadAllBytes(string path);
    void WriteAllBytes(string path, byte[] contents);
    void DeleteFile(string path);
}
