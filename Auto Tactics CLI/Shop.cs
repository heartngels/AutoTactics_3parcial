namespace Auto_Tactics_CLI;
public class Shop

{
    private const string OfferSlots= null;
    private const int UnitTypeCount = 3;
    
    private List<Unit?> offers = new List <Unit?>();
    private Random random = new Random();
    
    public int RerollCost { get; } = 1;
    public int OfferCount = OfferSlots.Length;

    public void Refresh()
    {
        offers.Clear();
        for (int i = 0; i < OfferCount; i++)
        {
            offers.Add(CreateUnit(random.Next(0, UnitTypeCount)));
        }
    }

    public Unit? GetOffer(int slot)
    {
        return offers[slot];
    }

    private Unit CreateUnit(int typeIndex)
    {
        switch (typeIndex)
        {
            case 0:
                return new Warrior(1);
            case 1: 
                return new Archer(1);
            default:
                return new Mage(1);
        }
    }
}