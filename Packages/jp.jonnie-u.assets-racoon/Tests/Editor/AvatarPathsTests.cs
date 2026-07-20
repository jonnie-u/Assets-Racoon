using AssetsRacoon.Editor;
using NUnit.Framework;

namespace AssetsRacoon.Editor.Tests
{
    public class AvatarPathsTests
    {
        [Test]
        public void SanitizeAvatarName_InvalidChars_Replaced()
        {
            // クロスプラットフォームの不正文字集合を明示的に判定するようになったため、
            // OSに依存せず結果を厳密にアサートできる
            string sanitized = AvatarPaths.SanitizeAvatarName("a<b>:c");
            Assert.AreEqual("a_b__c", sanitized);
        }

        [Test]
        public void SanitizeAvatarName_CrossPlatformInvalidChars_Replaced()
        {
            string sanitized = AvatarPaths.SanitizeAvatarName("tail:*?");
            Assert.AreEqual("tail___", sanitized);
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
