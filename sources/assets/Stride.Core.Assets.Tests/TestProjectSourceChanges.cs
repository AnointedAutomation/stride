// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;

namespace Stride.Core.Assets.Tests;

public class TestProjectSourceChanges
{
    private const string Project = "/p";
    private const string Foo = Project + "/Foo.cs";

    /// <summary>Proves that a temporary file renamed over a script is a content change of that script.</summary>
    [Fact]
    public void ATempFileRenamedOverAScriptIsAContentChange()
    {
        Assert.Equal(SourceFileChange.Content, ProjectSourceChanges.Classify(FileEventChangeType.Renamed, Foo, Project + "/Foo.cs~RF1.TMP", Project));
    }

    /// <summary>Proves that the backup step of a save, a script renamed to a temporary name, is a membership change.</summary>
    [Fact]
    public void AScriptRenamedToABackupIsAMembershipChange()
    {
        Assert.Equal(SourceFileChange.Membership, ProjectSourceChanges.Classify(FileEventChangeType.Renamed, Project + "/Foo.cs~RF2.TMP", Foo, Project));
    }

    /// <summary>Proves that a script renamed to another script is a membership change, not a content change.</summary>
    [Fact]
    public void AScriptRenamedToAnotherScriptIsAMembershipChange()
    {
        Assert.Equal(SourceFileChange.Membership, ProjectSourceChanges.Classify(FileEventChangeType.Renamed, Project + "/B.cs", Project + "/A.cs", Project));
    }

    /// <summary>Proves that a change of a script is a content change.</summary>
    [Fact]
    public void AChangedScriptIsAContentChange()
    {
        Assert.Equal(SourceFileChange.Content, ProjectSourceChanges.Classify(FileEventChangeType.Changed, Foo, null, Project));
    }

    /// <summary>Proves that a new script is a membership change.</summary>
    [Fact]
    public void ACreatedScriptIsAMembershipChange()
    {
        Assert.Equal(SourceFileChange.Membership, ProjectSourceChanges.Classify(FileEventChangeType.Created, Foo, null, Project));
    }

    /// <summary>Proves that a deleted script is a membership change.</summary>
    [Fact]
    public void ADeletedScriptIsAMembershipChange()
    {
        Assert.Equal(SourceFileChange.Membership, ProjectSourceChanges.Classify(FileEventChangeType.Deleted, Foo, null, Project));
    }

    /// <summary>Proves that a script outside the folder of the project is ignored.</summary>
    [Fact]
    public void AFileOutsideTheProjectIsIgnored()
    {
        Assert.Equal(SourceFileChange.None, ProjectSourceChanges.Classify(FileEventChangeType.Changed, "/q/Foo.cs", null, Project));
    }

    /// <summary>Proves that a file that is not a script is ignored, even under the project.</summary>
    [Fact]
    public void ANonScriptFileIsIgnored()
    {
        Assert.Equal(SourceFileChange.None, ProjectSourceChanges.Classify(FileEventChangeType.Changed, Project + "/Foo.txt", null, Project));
    }

    /// <summary>Proves that a path whose folder case differs from the project still matches.</summary>
    [Fact]
    public void AFolderCaseDifferenceStillMatches()
    {
        Assert.NotEqual(SourceFileChange.None, ProjectSourceChanges.Classify(FileEventChangeType.Changed, "/P/Foo.cs", null, "/p"));
    }

    /// <summary>Proves that a rename with no old path fails loudly instead of being taken for a content change.</summary>
    [Fact]
    public void ARenameWithoutTheOldPathThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ProjectSourceChanges.Classify(FileEventChangeType.Renamed, Foo, null, Project));
    }
}
