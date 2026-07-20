using System.Collections.Generic;
using AssetsRacoon.Editor;
using NUnit.Framework;

namespace AssetsRacoon.Editor.Tests
{
    public class TextureNameMatcherTests
    {
        [Test]
        public void FindBest_ExactMatch_CaseInsensitive()
        {
            var paths = new List<string> { "Assets/T/body.png", "Assets/T/body_outline.png" };
            Assert.AreEqual("Assets/T/body.png", TextureNameMatcher.FindBest("Body", paths));
        }

        [Test]
        public void FindBest_TextureContainsMaterialName()
        {
            var paths = new List<string> { "Assets/T/hair_albedo.png" };
            Assert.AreEqual("Assets/T/hair_albedo.png", TextureNameMatcher.FindBest("hair", paths));
        }

        [Test]
        public void FindBest_MaterialContainsTextureName()
        {
            var paths = new List<string> { "Assets/T/face.png" };
            Assert.AreEqual("Assets/T/face.png", TextureNameMatcher.FindBest("face_mat", paths));
        }

        [Test]
        public void FindBest_PrefersLongestOverlap()
        {
            var paths = new List<string> { "Assets/T/b.png", "Assets/T/body_color.png" };
            Assert.AreEqual("Assets/T/body_color.png", TextureNameMatcher.FindBest("body", paths));
        }

        [Test]
        public void FindBest_NoMatch_ReturnsNull()
        {
            var paths = new List<string> { "Assets/T/face.png" };
            Assert.IsNull(TextureNameMatcher.FindBest("tail", paths));
        }

        [Test]
        public void FindBest_EmptyList_ReturnsNull()
        {
            Assert.IsNull(TextureNameMatcher.FindBest("body", new List<string>()));
        }

        [Test]
        public void FindBest_SubfolderFilenameUsed()
        {
            var paths = new List<string> { "Assets/T/sub/body.png" };
            Assert.AreEqual("Assets/T/sub/body.png", TextureNameMatcher.FindBest("body", paths));
        }

        [Test]
        public void FindBest_NonMainSuffix_ExcludedFromPartialMatch()
        {
            var paths = new List<string> { "Assets/T/body_normal.png", "Assets/T/body_color.png" };
            Assert.AreEqual("Assets/T/body_color.png", TextureNameMatcher.FindBest("body", paths));
        }

        [Test]
        public void FindBest_OnlyNonMainCandidates_ReturnsNull()
        {
            var paths = new List<string> { "Assets/T/body_normal.png" };
            Assert.IsNull(TextureNameMatcher.FindBest("body", paths));
        }

        [Test]
        public void FindBest_SuffixCheckUsesEndsWith()
        {
            // "_night" は "_n" を含むが末尾一致ではないため除外されない
            var paths = new List<string> { "Assets/T/body_night.png" };
            Assert.AreEqual("Assets/T/body_night.png", TextureNameMatcher.FindBest("body", paths));
        }

        [Test]
        public void FindBest_ExactMatch_NotAffectedByExclusion()
        {
            // 完全一致フェーズ（フェーズ①）は部分一致の除外ロジックの影響を受けない
            var paths = new List<string> { "Assets/T/body_normal.png" };
            Assert.AreEqual("Assets/T/body_normal.png", TextureNameMatcher.FindBest("body_normal", paths));
        }
    }
}
