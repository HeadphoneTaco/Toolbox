#nullable enable
using System.IO;
using NUnit.Framework;
using Toolbox.Tools.Editor.TitleChanger;

namespace Toolbox.Tools.Tests.Editor
{
    public class TitleChangerTests
    {
        private string _dir = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "toolbox-title-" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(_dir, true);
        }

        [Test]
        public void Build_WithoutVc_IsFolderAndVersion()
        {
            Assert.AreEqual("Game - Unity 6000.3.15f1", TitleText.Build("Game", "6000.3.15f1", false, "ignored"));
        }

        [Test]
        public void Build_WithVc_AppendsInfo()
        {
            Assert.AreEqual("Game - Unity 6000.3.15f1 - main", TitleText.Build("Game", "6000.3.15f1", true, "main"));
        }

        private const string Scene = "New Scene";
        private const string Target = "Windows, Mac, Linux";

        [TestCase(false, false, false, "Toolbox - Unity 6000.3.15f1")]
        [TestCase(false, false, true, "Toolbox - Unity 6000.3.15f1 - master")]
        [TestCase(true, false, false, "Toolbox - New Scene - Unity 6000.3.15f1")]
        [TestCase(true, false, true, "Toolbox - New Scene - Unity 6000.3.15f1 - master")]
        [TestCase(false, true, false, "Toolbox - Windows, Mac, Linux - Unity 6000.3.15f1")]
        [TestCase(false, true, true, "Toolbox - Windows, Mac, Linux - Unity 6000.3.15f1 - master")]
        [TestCase(true, true, false, "Toolbox - New Scene - Windows, Mac, Linux - Unity 6000.3.15f1")]
        [TestCase(true, true, true, "Toolbox - New Scene - Windows, Mac, Linux - Unity 6000.3.15f1 - master")]
        public void Build_EveryCombination_FollowsUnitysOrder(bool scene, bool target, bool vc, string expected)
        {
            Assert.AreEqual(expected, TitleText.Build("Toolbox", "6000.3.15f1", vc, "master", scene, Scene, target, Target));
        }

        [TestCase("", "", "Toolbox - Unity 6000.3.15f1 - master")]
        [TestCase("", Target, "Toolbox - Windows, Mac, Linux - Unity 6000.3.15f1 - master")]
        [TestCase(Scene, "", "Toolbox - New Scene - Unity 6000.3.15f1 - master")]
        public void Build_EmptyValues_AddNothing(string scene, string target, string expected)
        {
            Assert.AreEqual(expected, TitleText.Build("Toolbox", "6000.3.15f1", true, "master", true, scene, true, target));
        }

        [TestCase(true, true, "Toolbox - New Scene - Unity 6000.3.15f1 - master")]
        [TestCase(false, true, "New Scene - Unity 6000.3.15f1 - master")]
        [TestCase(true, false, "Toolbox - New Scene - master")]
        [TestCase(false, false, "New Scene - master")]
        public void Build_ProjectNameAndUnityVersionSwitches_DropTheirPart(bool project, bool version, string expected)
        {
            Assert.AreEqual(expected, TitleText.Build("Toolbox", "6000.3.15f1", true, "master", true, Scene, false, Target, project, version));
        }

        [Test]
        public void Build_OnlyUnityVersion_HasNoLeadingSeparator()
        {
            Assert.AreEqual("Unity 6000.3.15f1", TitleText.Build("Toolbox", "6000.3.15f1", false, "master", false, Scene, false, Target, false, true));
        }

        [Test]
        public void Build_EveryPartOff_IsEmptyForABlankTitleBar()
        {
            Assert.AreEqual(string.Empty, TitleText.Build("Toolbox", "6000.3.15f1", false, "master", false, Scene, false, Target, false, false));
        }

        [Test]
        public void Settings_ProjectNameUnityVersionAndGraphicsApi_HoldTheirValues()
        {
            TitleChangerSettings settings = TitleChangerSettings.instance;
            bool project = settings.IncludeProjectName;
            bool version = settings.IncludeUnityVersion;
            bool graphics = settings.IncludeGraphicsApi;
            settings.IncludeProjectName = !project;
            settings.IncludeUnityVersion = !version;
            settings.IncludeGraphicsApi = !graphics;
            Assert.AreEqual(!project, settings.IncludeProjectName);
            Assert.AreEqual(!version, settings.IncludeUnityVersion);
            Assert.AreEqual(!graphics, settings.IncludeGraphicsApi);
            settings.IncludeProjectName = project;
            settings.IncludeUnityVersion = version;
            settings.IncludeGraphicsApi = graphics;
        }

        [Test]
        public void Settings_NewSwitchesHoldTheirValues()
        {
            TitleChangerSettings settings = TitleChangerSettings.instance;
            bool scene = settings.IncludeSceneName;
            bool target = settings.IncludeBuildTarget;
            settings.IncludeSceneName = !scene;
            settings.IncludeBuildTarget = !target;
            Assert.AreEqual(!scene, settings.IncludeSceneName);
            Assert.AreEqual(!target, settings.IncludeBuildTarget);
            settings.IncludeSceneName = scene;
            settings.IncludeBuildTarget = target;
        }

        [Test]
        public void Settings_IncludeAdministrator_HoldsItsValue()
        {
            TitleChangerSettings settings = TitleChangerSettings.instance;
            bool admin = settings.IncludeAdministrator;
            settings.IncludeAdministrator = !admin;
            Assert.AreEqual(!admin, settings.IncludeAdministrator);
            settings.IncludeAdministrator = admin;
        }

        private const string Elevated = "Administrator: Toolbox - Unity 6000.3.15f1 <DX12>";

        [TestCase(true, true, "Administrator: Toolbox - Unity 6000.3.15f1 <DX12>")]
        [TestCase(true, false, "Administrator: Toolbox - Unity 6000.3.15f1")]
        [TestCase(false, true, "Toolbox - Unity 6000.3.15f1 <DX12>")]
        [TestCase(false, false, "Toolbox - Unity 6000.3.15f1")]
        public void WindowTitleParts_PrefixAndTagSwitches_GiveTheWantedText(bool prefixOn, bool tagOn, string expected)
        {
            Assert.IsTrue(WindowTitleParts.TrySplit(Elevated, "Toolbox - Unity 6000.3.15f1", out string prefix, out string tag));
            Assert.AreEqual("Administrator: ", prefix);
            Assert.AreEqual(" <DX12>", tag);
            Assert.AreEqual(expected, WindowTitleParts.Assemble(prefix, "Toolbox - Unity 6000.3.15f1", tag, prefixOn, tagOn));
        }

        [Test]
        public void WindowTitleParts_NoPrefixPresent_PrefixIsEmptyWhateverTheSwitch()
        {
            Assert.IsTrue(WindowTitleParts.TrySplit("Toolbox - Unity 6000.3.15f1 <DX12>", "Toolbox - Unity 6000.3.15f1", out string prefix, out string tag));
            Assert.AreEqual(string.Empty, prefix);
            Assert.AreEqual("Toolbox - Unity 6000.3.15f1 <DX12>", WindowTitleParts.Assemble(prefix, "Toolbox - Unity 6000.3.15f1", tag, true, true));
            Assert.AreEqual("Toolbox - Unity 6000.3.15f1", WindowTitleParts.Assemble(prefix, "Toolbox - Unity 6000.3.15f1", tag, true, false));
        }

        [Test]
        public void WindowTitleParts_OtherLanguagePrefix_IsTakenFromTheWindowText()
        {
            Assert.IsTrue(WindowTitleParts.TrySplit("Administrateur : Toolbox <DX12>", "Toolbox", out string prefix, out string tag));
            Assert.AreEqual("Administrateur : ", prefix);
            Assert.AreEqual("Administrateur : Toolbox", WindowTitleParts.Assemble(prefix, "Toolbox", tag, true, false));
        }

        [Test]
        public void WindowTitleParts_EmptyTitle_UsesTrailingTagAndRestAsPrefix()
        {
            Assert.IsTrue(WindowTitleParts.TrySplit("Administrator:  <DX12>", string.Empty, out string prefix, out string tag));
            Assert.AreEqual("Administrator: ", prefix);
            Assert.AreEqual(" <DX12>", tag);
            Assert.AreEqual(string.Empty, WindowTitleParts.Assemble(prefix, string.Empty, tag, false, false));
            Assert.AreEqual("Administrator: ", WindowTitleParts.Assemble(prefix, string.Empty, tag, true, false));
        }

        [Test]
        public void WindowTitleParts_TitleWithAngleBracketAndColon_IsKeptWhole()
        {
            const string title = "Game: <Test> - Unity 6000";
            Assert.IsTrue(WindowTitleParts.TrySplit("Administrator: " + title + " <DX12>", title, out string prefix, out string tag));
            Assert.AreEqual("Administrator: ", prefix);
            Assert.AreEqual(" <DX12>", tag);
            Assert.AreEqual(title, WindowTitleParts.Assemble(prefix, title, tag, false, false));
        }

        [Test]
        public void WindowTitleParts_TextWithoutOurTitle_CannotBeSplit()
        {
            Assert.IsFalse(WindowTitleParts.TrySplit("Something else <DX12>", "Toolbox", out _, out _));
        }

        [Test]
        public void ProjectFolderName_PlainPath_IsLastFolder()
        {
            Assert.AreEqual("Game", TitleText.ProjectFolderName("C:/Work/Game"));
        }

        [Test]
        public void ProjectFolderName_ClientFolder_KeepsParent()
        {
            Assert.AreEqual("Game/client", TitleText.ProjectFolderName("C:/Work/Game/client"));
            Assert.AreEqual("Game/Client/Unity_Client", TitleText.ProjectFolderName("C:/Work/Game/Client/Unity_Client"));
        }

        [Test]
        public void ProjectFolderName_RepeatedFolderName_IsNotJoinedFromTheFirstMatch()
        {
            // CoreUtils returned "Game/Game" here because IndexOf found the first "Game".
            Assert.AreEqual("Game", TitleText.ProjectFolderName("C:/Game/Game"));
        }

        [Test]
        public void ProjectFolderName_EveryPieceHasClient_ReturnsWholePath()
        {
            Assert.AreEqual("client/client", TitleText.ProjectFolderName("client/client"));
        }

        [Test]
        public void ProjectRootFromDataPath_OnlyStripsTheLastAssetsFolder()
        {
            Assert.AreEqual("C:/Assets/Game", TitleText.ProjectRootFromDataPath("C:/Assets/Game/Assets"));
            Assert.AreEqual("C:/Work/Game", TitleText.ProjectRootFromDataPath("C:/Work/Game/Assets"));
        }

        [Test]
        public void ParseHead_Branch_ReturnsName()
        {
            Assert.AreEqual("AjsAgent/x", GitBranchReader.ParseHead("ref: refs/heads/AjsAgent/x\n"));
        }

        [Test]
        public void ParseHead_Detached_ReturnsShortId()
        {
            Assert.AreEqual("f34966e", GitBranchReader.ParseHead("f34966eb0000000000000000000000000000abcd\n"));
        }

        [Test]
        public void ParseHead_Empty_ReturnsNull()
        {
            Assert.IsNull(GitBranchReader.ParseHead("  \n"));
        }

        [Test]
        public void Read_NormalRepo_ReturnsBranch()
        {
            Directory.CreateDirectory(Path.Combine(_dir, ".git"));
            File.WriteAllText(Path.Combine(_dir, ".git", "HEAD"), "ref: refs/heads/main\n");
            Assert.AreEqual("main", GitBranchReader.Read(_dir));
        }

        [Test]
        public void Read_WorktreeGitFile_FollowsRelativePointer()
        {
            string real = Path.Combine(_dir, "meta", "wt");
            Directory.CreateDirectory(real);
            File.WriteAllText(Path.Combine(real, "HEAD"), "ref: refs/heads/feature\n");
            string project = Path.Combine(_dir, "project");
            Directory.CreateDirectory(project);
            File.WriteAllText(Path.Combine(project, ".git"), "gitdir: ../meta/wt\n");
            Assert.AreEqual("feature", GitBranchReader.Read(project));
        }

        [Test]
        public void Read_WorktreeGitFile_FollowsAbsolutePointer()
        {
            string real = Path.Combine(_dir, "abs");
            Directory.CreateDirectory(real);
            File.WriteAllText(Path.Combine(real, "HEAD"), "0123456789abcdef0123456789abcdef01234567\n");
            string project = Path.Combine(_dir, "project");
            Directory.CreateDirectory(project);
            File.WriteAllText(Path.Combine(project, ".git"), "gitdir: " + real + "\n");
            Assert.AreEqual("0123456", GitBranchReader.Read(project));
        }

        [Test]
        public void Read_NoRepo_ReturnsNull()
        {
            Assert.IsNull(GitBranchReader.Read(_dir));
        }
    }
}
