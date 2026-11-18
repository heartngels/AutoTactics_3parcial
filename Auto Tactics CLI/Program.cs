using Auto_Tactics_CLI;

Unit warrior = new Unit("Guerrero", 12, 4);
Unit archer = new Unit("Arquero", 6, 2);
Unit knight = new Unit("Hollow Knight", 6, 7);

archer.TakeDamage(warrior.Damage);
archer.TakeDamage(warrior.Damage);
archer.TakeDamage(knight.Damage);

Console.WriteLine($"{warrior.Name}: {warrior.Health} de vida");
Console.WriteLine($"{archer.Name}: {archer.Health} de vida");
Console.WriteLine($"{knight.Name}: {knight.Health} de vida");
