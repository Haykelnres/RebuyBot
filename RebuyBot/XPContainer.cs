using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RebuyBotAdmin
{
    public class Experiences
    {
        public int ExperienceValue { get; set; }
        public int ExperienceLevel { get; set; }
        public string ExperienceString { get; set; }
    }

    internal class XPContainer
    {
        private static int[] experienceValues = new int[] { 0, 2000, 4000, 6000, 10000};
        private static string[] expirienceStrings = new string[] { "Bronze (скидка 1%)",
                                                                   "Silver (скидка 3%)",
                                                                   "Gold (скидка 5%)",
                                                                   "Platinum (скидка 10%)",
                                                                   "Titanium (скидка 15%)"
                                                                 };
        public static int[] ExperienceValues { get { return experienceValues; } }
        public static string[] ExperienceStrings { get { return expirienceStrings; } }
    }
}
