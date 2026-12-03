namespace TagSelecta.Shared.IO;

public class FileSystem : IFileSystem
{
    public void Move(string sourceFileName, string destFileName)
    {
        File.Move(sourceFileName, destFileName);
    }

    public void CreateDirectory(string getDirectoryName)
    {
        Directory.CreateDirectory(getDirectoryName);
    }

    public bool Exists(string path)
    {
        return PathUtils.Exists(path);
    }

    public bool IsDirectoryEmpty(string path)
    {
        return !Directory.EnumerateFileSystemEntries(path).Any();
    }

    public void DeleteDirectory(string path, bool recursive = false)
    {
        Directory.Delete(path, recursive);
    }

    public string[] GetFiles(string path)
    {
        return Directory.GetFiles(path);
    }

    public void Copy(string sourceFileName, string destFileName)
    {
        File.Copy(sourceFileName, destFileName);
    }

    public string ReadAllText(string path)
    {
        return File.ReadAllText(path);
    }

    public Task<string> ReadAllTextAsync(string path, CancellationToken token)
    {
        return File.ReadAllTextAsync(path, token);
    }

    public Task WriteAllTextAsync(string path, string contents, CancellationToken token)
    {
        return File.WriteAllTextAsync(path, contents, token);
    }

    public byte[] ReadAllBytes(string path)
    {
        return File.ReadAllBytes(path);
    }

    public void WriteAllBytes(string path, byte[] contents)
    {
        File.WriteAllBytes(path, contents);
    }

    public void DeleteFile(string path)
    {
        File.Delete(path);
    }
}
