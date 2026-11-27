using Auto_Tactics_CLI;
// -------------------------- 1 --------------------------------
/*
it warrior = new Unit("Guerrero", 12, 4);   // vida 12
warrior.TakeDamage(2);
warrior.TakeDamage(2);
Console.WriteLine(warrior.Health);
Console.WriteLine(warrior.IsAlive);

Unit archer = new Unit("Arquero", 6, 2);   // vida 6
archer.TakeDamage(4);
archer.TakeDamage(4);
Console.WriteLine(archer.Health);
Console.WriteLine(archer.IsAlive);

Unit attacker = warrior;
Unit defender = archer;
int turn = 1; 

while (attacker.IsAlive && defender.IsAlive);
{
   defender.TakeDamage(attacker.Damage);
   turn++;
   
   Console.WriteLine($"{turn} damage");
}
Un
// player recibe oro

Player player = new Player();
Console.WriteLine(player.Gold);
player.Earn(100);
Console.WriteLine(player.Gold);

bool pudoGastar = player.TrySpend(180);
Console.WriteLine(pudoGastar);
Console.WriteLine(player.Gold);
*/ 

// ------------------------- 2 -----------------------------

/*
Unit warrior = new Unit("Guerrero", 12, 4);   // vida 12
warrior.TakeDamage(2);
warrior.TakeDamage(2);


Unit archer = new Unit("Arquero", 6, 2);   // vida 6
archer.TakeDamage(4);
archer.TakeDamage(4);


Unit attacker = warrior;
Unit defender = archer;
int turn = 1; 

while (attacker.IsAlive && defender.IsAlive);
{
   defender.TakeDamage(attacker.Damage);
   Console.WriteLine(
      "Turno " + turn + " | " + attacker.Name + " : -" 
      + attacker.Damage + ", queda en " + defender.Health + "/" 
      + defender.MaxHealth);
   
   turn++;
   
   Unit tmp = attacker;
   attacker = defender;
   defender = tmp;
}
if (attacker.IsAlive == true)
{
   Console.WriteLine("Gana :D : " + attacker.Health);
}
else
{
   Console.WriteLine("Gana :D : " + defender.Health);
}

Console.Write("\n\n\n");

Player player = new Player(); // ??????
Console.Write("Oro: ");
player.Earn(3);

Console.WriteLine(player.Gold);

bool pudoGastar = player.TrySpend(2);
Console.Write("Gastar 2: " + pudoGastar);
Console.WriteLine(",oro restante: " + player.Gold);

bool pudoGastar2 = player.TrySpend(2);
Console.Write("Gastar 2: " + pudoGastar2);
Console.WriteLine(", oro restante: " + player.Gold);
*/ 

// --------------------- 3 -------------------------
/*
Console.Write("\n\n\n");

ConsoleView view = new ConsoleView();
Player player = new Player();

player.Army.TryAdd(new Unit("Guerrero", 12, 4));
player.Army.TryAdd(new Unit("Arquero", 6, 2));
player.Army.TryAdd(new Unit("Mago", 4, 2));

if (!player.Army.TryAdd(new Unit("Guerrero", 12, 4)))
{
   view.ShowMessage("La fila está llena: ya no cabe el cuarto Guerrero.");
}
view.ShowArmy("Fila inicial: ", player.Army);

player.Army.Swap(0,2);
view.ShowArmy("\n Después de intercambiar posiciones: ", player.Army);

//En caso de perder un jugador
var mago = player.Army.GetUnit(0);
mago.TakeDamage(10);
view.ShowArmy("\n Después de recibir daño: ", player.Army);

var aliveUnits = player.Army.GetAliveUnits();
Console.WriteLine("\nUnidades vivas:");
foreach (var u in aliveUnits)
{
   Console.WriteLine(u.Name);
}
*/

// ------------------------- 4 ---------------------------


/* OLEADA 1
ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Unit("Guerrero", 12, 4, 1));
player.Army.TryAdd(new Unit("Arquero", 6, 2, 1));

// waves[0] es la oleada 1: la lista empieza en 0.
Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 1 (solo ataca el jugador)");

for (int i = 0; i < 4; i++)
{
   BattleEvent battleEvent = battle.NextTurn();
   view.ShowTurn(battle, battleEvent);
}
*/
//-------
/*
Console.Write("\n\n\n"); 

ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Unit("Guerrero", 12, 4, 1));
player.Army.TryAdd(new Unit("Arquero", 6, 2, 1));

// waves[0] es la oleada 1: la lista empieza en 0.
Battle battle = new Battle(player.Army, waves[1]);
view.ShowMessage("Combate contra la oleada 2");

while (!battle.IsOver)
{
   BattleEvent battleEvent = battle.NextTurn();
   view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);
*/

// ------------------- 5 --------------------- 
/*
Console.Write("\n\n\n"); 

ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Warrior(5));
player.Army.TryAdd(new Archer(1));
player.Army.TryAdd(new Mage(2));

// waves[0] es la oleada 1: la lista empieza en 0.
Battle battle = new Battle(player.Army, waves[1]);
view.ShowMessage("Combate contra la oleada 2");

while (!battle.IsOver)
{
   BattleEvent battleEvent = battle.NextTurn();
   view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);
*/

// ---------------- 6 ----------------

/*
Coin coin = new Coin(5);
Gem gem = new Gem("Rubí");
Console.WriteLine(coin);
Console.WriteLine(gem);

public class Coin
{
   public int Value { get; }

   public Coin(int value)
   {
      Value = value;
   }
}

public class Gem
{
   public string Name { get; }

   public Gem(string name)
   {
      Name = name;
   }

   public override string ToString()
   {
      return $"Gema: {Name}";
   }
}
*/
/*
ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

// Fila a propósito: el Guerrero detrás del Arquero.
Player player = new Player();
player.Army.TryAdd(new Archer(1));
player.Army.TryAdd(new Warrior(1));

// La interpolación usa ToString: la unidad se convierte en texto sin ayuda de la vista.
view.ShowMessage($"Tu primera unidad: {player.Army.GetUnit(0)}");

Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 1");

while (!battle.IsOver)
{
   BattleEvent battleEvent = battle.NextTurn();
   view.ShowTurn(battle, battleEvent);
}
view.ShowResult(battle);
*/
 
/*
ConsoleView view = new ConsoleView();
Shop shop = new Shop();
shop.Refresh();

for (int i = 0; i < shop.OfferCount; i++)
{
   Unit? offer = shop.GetUnit(i);
   if (offer != null)
   {
      view.ShowMessage($"Espacio {i + 1}: {offer.Name} ({offer.Cost})");
   }
}
*/

ConsoleView view = new ConsoleView();
Player player = new Player();
Shop shop = new Shop();
player.Earn(3); 
shop.Refresh();

// Prueba de compra
view.ShowMessage($"Oro: {player.Gold}  | Fila: {player.Army.Count}/{player.Army.Capacity}");
Unit? offer = shop.GetOffer(0);
bool bought = shop.TryBuy(0, player);
view.ShowMessage($"Compré {offer}: {bought} | Oro: {player.Gold} | Fila: {player.Army.Count}/{player.Army.Capacity}");

for (int i = 0; i < player.Army.Capacity; i++)
{
   int goldBefore = player.Gold;
   bool rerolled = shop.TryReroll(player);
   view.ShowMessage($"Renovar: {rerolled} | Oro: {goldBefore} -> {player.Gold}");
}