namespace MadenImparatorlugu
{
    public class Player
    {
        private Random random = new Random();

        public const int SilverUnlockScore = 500;
        public const int GoldUnlockScore = 2000;
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public int Money { get; set; }
        public int Score { get; set; }
        public int Level { get; set; } = 1;

        public int Copper { get; set; }
        public int Silver { get; set; }
        public int Gold { get; set; }

        public int PickaxeLevel { get; set; } = 1;
        public int MachineCount { get; set; }

        public int PickaxeCost
        {
            get { return PickaxeLevel * 50; }
        }

        public int MachineCost
        {
            get { return (MachineCount + 1) * 100; }
        }

        public bool UpgradePickaxe()
        {
            if (Money < PickaxeCost)
                return false;

            Money -= PickaxeCost;
            PickaxeLevel++;

            return true;
        }

        public bool BuyMachine()
        {
            if (Money < MachineCost)
                return false;

            Money -= MachineCost;
            MachineCount++;

            return true;
        }

        public string Mine(int amount)
        {
            int chance = random.Next(100);
            string ore = "Bakır";

            if (Level == 2 && chance >= 65)
            {
                ore = "Gümüş";
            }
            else if (Level == 3)
            {
                if (chance >= 85)
                    ore = "Altın";
                else if (chance >= 50)
                    ore = "Gümüş";
            }

            if (ore == "Bakır")
                Copper += amount;
            else if (ore == "Gümüş")
                Silver += amount;
            else
                Gold += amount;

            Score += amount;

            UpdateLevel();

            return ore;
        }

        public void UpdateLevel()
        {
            if (Score >= GoldUnlockScore)
                Level = 3;
            else if (Score >= SilverUnlockScore)
                Level = 2;
            else
                Level = 1;
        }

        public int SellOres()
        {
            int income = Copper * 2 + Silver * 5 + Gold * 10;

            Money += income;

            Copper = 0;
            Silver = 0;
            Gold = 0;

            return income;
        }
    }


}