namespace LestalyTest;

[TestClass]
public class TempDirTests
{
    [TestMethod]
    public void Location_Default()
    {
        using var tempDir = new TempDir();

        var tempPathDir = Path.GetTempPath().AsDirectoryInfo();
        tempPathDir.IsAncestorOf(tempDir.Info).Should().BeTrue();
    }

    [TestMethod]
    public void Location_Specify()
    {
        var tempPathDir = Path.GetTempPath().AsDirectoryInfo();
        var tempSubDir = tempPathDir.RelativeDirectory($"hogehoge-{Guid.NewGuid()}").WithCreate();

        using var tempDir = new TempDir(tempSubDir.FullName);

        tempSubDir.IsAncestorOf(tempDir.Info).Should().BeTrue();
    }

    [TestMethod]
    public void AutoDelete_Normal()
    {
        var tempDirPath = default(string);

        using (var tempDir = new TempDir())
        {
            tempDirPath = tempDir.Info.FullName;
            tempDir.Info.RelativeFile("abc/def/xyz.txt").WithDirectoryCreate().WriteAllText("xxx");
        }

        Directory.Exists(tempDirPath).Should().BeFalse();
    }

    [TestMethod]
    public void AutoDelete_ReadOnly()
    {
        var tempDirPath = default(string);

        using (var tempDir = new TempDir())
        {
            tempDirPath = tempDir.Info.FullName;
            tempDir.Info.RelativeFile("abc/def/xyz.txt").WithDirectoryCreate().WriteAllText("xxx").SetReadOnly(true);
        }

        Directory.Exists(tempDirPath).Should().BeFalse();
    }
}
