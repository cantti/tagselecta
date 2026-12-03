using TagSelecta.Shared.Tagging;
using TagSelecta.TagDataActions.Abstractions;

namespace TagSelecta.TagDataActions.Tests.Utils;

public class TestTarget : ITagDataActionTarget
{
    private TagData _currentTagData;
    private readonly TagData _backupTagData;

    public TestTarget(string path, TagData tagData)
    {
        _currentTagData = tagData.Clone();
        _backupTagData = tagData.Clone();
        BackupPath = path;
        CurrentPath = path;
    }

    public string CurrentPath { get; private set; }

    public MoveOptions MoveOptions { get; set; }

    public TagData GetCurrentTagDataCopy()
    {
        return _currentTagData.Clone();
    }

    public TagData GetBackupTagDataCopy()
    {
        return _backupTagData.Clone();
    }

    public string BackupPath { get; }

    public void UpdatePath(string path, MoveOptions moveOptions)
    {
        CurrentPath = path;
        MoveOptions = moveOptions;
    }

    public void UpdateTagData(TagData tagData)
    {
        _currentTagData = tagData.Clone();
    }
}
