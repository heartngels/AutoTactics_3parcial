namespace Auto_Tactics_CLI;

public class Player
{
     private const int ArmyCapacity = 3;
    
        public int Gold { get; private set; } = 0;
        public Army Army { get; }

        public Player()
        {
            Gold = 0;
            Army = new Army(ArmyCapacity);
        }
    
        public void Earn(int amount)
        {
            Gold += amount;
        }

        public bool TrySpend(int amout)
        {
            if (Gold < amout) return false;

            Gold -= amout;

            return true;
        }
    }
