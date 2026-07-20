using AssetsRacoon.Editor;
using NUnit.Framework;

namespace AssetsRacoon.Editor.Tests
{
    public class PathUtilityTests
    {
        [Test]
        public void NormalizePath_Null_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, PathUtility.NormalizePath(null));
        }

        [Test]
        public void NormalizePath_Empty_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, PathUtility.NormalizePath(""));
        }

        [Test]
        public void NormalizePath_Backslashes_AreConverted()
        {
            Assert.AreEqual("Assets/FBX/a.fbx", PathUtility.NormalizePath("Assets\\FBX\\a.fbx"));
        }

        [Test]
        public void NormalizePath_ForwardSlashes_Unchanged()
        {
            Assert.AreEqual("Assets/FBX/a.fbx", PathUtility.NormalizePath("Assets/FBX/a.fbx"));
        }

        [Test]
        public void NormalizePath_MixedSeparators_AllForward()
        {
            Assert.AreEqual("Assets/FBX/a.fbx", PathUtility.NormalizePath("Assets\\FBX/a.fbx"));
        }
    }
}
