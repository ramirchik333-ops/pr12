using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12
{
    class PurchastRecord
    {
        public string ProductName { get; set; }
        public int ProductPrics { get; set; }
        public int AvailableMoney { get; set; }
        public int MoodValue { get; private set; }
        public PurchastRecord(string name, int price, int money)
        {
            ProductName = name;
            ProductPrics = price;
            AvailableMoney = money;
            CalculateMod();
        }
        private void CalculateMod()
        {
            if (AvailableMoney >= ProductPrics)
            {
                MoodValue += 2;
            }
            else
            {
                MoodValue -= (ProductPrics - AvailableMoney);
            }
        }
        public string GetMoodStatus()
        {
            if (MoodValue > 15) return "бодрое";
            else if (MoodValue >= 5) return "нормальное";
            else if (MoodValue >= -10) return "плохое";
            return "депрессивное";
        }
    }
}
