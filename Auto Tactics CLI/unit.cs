namespace Auto_Tactics_CLI;

public class Unit
{
    public string Name; 
    public int Health;
    public int Damage; 
    
    // El constructor recibe los valores iniciales y los guarda en los campos.
    public Unit(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
    }
// la unidad pierde tanta vida como el daño recibio
    public void TakeDamage(int amount)
    {
        Health -= amount;
    }
}

