using System.IO;
using System.Linq;
using AssetsRacoon.Editor;
using NUnit.Framework;

namespace AssetsRacoon.Editor.Tests
{
    public class AvatarPathsTests
    {
        [Test]
        public void SanitizeAvatarName_InvalidChars_Replaced()
        {
            string sanitized = AvatarPaths.SanitizeAvatarName("a<b>:c");

            // 実際に置換される不正文字集合はプラットフォーム依存のため、
            // 「'_' を含む」かつ「不正文字を含まない」ことのみをアサートする
            char[] invalid = Path.GetInvalidFileNameChars();
            Assert.IsTrue(sanitized.Contains('_'));
            Assert.IsFalse(sanitized.Any(c => invalid.Contains(c)));
        }

        [Test]
        public void SanitizeAvatarName_Empty_ReturnsAvatar()
        {
            Assert.AreEqual("Avatar", AvatarPaths.SanitizeAvatarName(""));
        }

        [Test]
        public void SanitizeAvatarName_Normal_Unchanged()
        {
            Assert.AreEqual("MyAvatar", AvatarPaths.SanitizeAvatarName("MyAvatar"));
        }

        [Test]
        public void GetFolders_ComposePaths()
        {
            Assert.AreEqual("Assets/X", AvatarPaths.GetAvatarRoot("X"));
            Assert.AreEqual("Assets/X/FBX", AvatarPaths.GetFBXFolder("X"));
            Assert.AreEqual("Assets/X/Materials", AvatarPaths.GetMaterialsFolder("X"));
            Assert.AreEqual("Assets/X/Textures", AvatarPaths.GetTexturesFolder("X"));
        }
    }
}
