using DryreLHub.SupabaseGameAchievements.Editor;
using NUnit.Framework;

namespace DryreLHub.SupabaseGameAchievements.Tests
{
    public class SvgIconImportTests
    {
        [TestCase("Assets/Resources/Achievements/my-game/first_blood.svg", true)]
        [TestCase("Assets/Game/Resources/achievements/first_blood.SVG", true)]
        [TestCase("Assets/Resources/Achievements/my-game/first_blood.png", false)]
        [TestCase("Assets/Art/first_blood.svg", false)]
        public void Only_packaged_svg_icons_are_touched(string path, bool expected) =>
            Assert.AreEqual(expected, AchievementSvgIconImport.IsIconPath(path));
    }
}
