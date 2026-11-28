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
// FINAL 

/*
ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();
Player player = new Player();
Shop shop = new Shop();
Army wave = waves[0];

player.Earn(3);
shop.Refresh();

bool battleStarted = false;
while (!battleStarted)
{
   view.ShowPreparation(player, shop, wave, 1, waves.Count);
   char action = view.AskAction ();

   switch (action)
   {
      case 'C':
         int slot = view.AskPosition("Espacio de la tienda", shop.OfferCount);
         if (!shop.TryBuy(slot, player))
         {
            view.ShowMessage("No se pudo comprar: espacio vacío, fila llena u oro insuficiente.");
         }
         break;
      case 'B':
         if (player.Army.Count == 0)
         {
            view.ShowMessage("No puedes iniciar la batalla con la fila vacía.");
         }
         else
         {
            battleStarted = true ;
         }
         break;
      
      // Clase 6. Vender, mover y renovar
      case 'V':
         if (player.Army.Count == 0)
         {
            view.ShowMessage("No tienes unidades para vender.");
         }
         else
         {
            int position = view.AskPosition("Posición de la unidad a vender", player.Army.Count);
            shop.Sell(position, player);
         }
         break;
        
      case 'M':
         if (player.Army.Count < 2)
         {
            view.ShowMessage("Necesitas al menos dos unidades para moverlas.");
         }
         else
         {
            int first = view.AskPosition("Primera posición", player.Army.Count);
            int second = view.AskPosition("Segunda posición", player.Army.Count);
            player.Army.Swap(first, second);
         }
         break;
   }
}

// Despúes del ciclo: el combate de siempre.
Battle battle = new Battle(player.Army,wave);
view.ShowMessage("¡Comienza el combate!");

while (!battle.IsOver)
{
   BattleEvent battleEvent = battle.NextTurn();
   view.ShowTurn(battle, battleEvent);
}
view.ShowResult(battle);
*/

// ----------------- 7 --------------------

/*
BossPhase phase = BossPhase.Calm;
int health = 10;

while (phase != BossPhase.Dead)
{
   switch (phase)
   {
      case BossPhase.Calm:
         health -= 4;
         Console.WriteLine($"Calma. Vida: {health}");
         phase = BossPhase.Enraged;
         break;
      case BossPhase.Enraged:
         health -= 4;
         Console.WriteLine($"Furia. Vida: {health}");
         if (health <= 0)
         {
            phase = BossPhase.Dead;
         }
         break;
   }
}
Console.WriteLine("El jefe cae");

public enum BossPhase
{
   Calm,
   Enraged,
   Dead
}
*/

Game game = new Game();
game.Run();