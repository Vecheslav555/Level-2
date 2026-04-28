using System;
using System.Collections.Generic;

// Абстрактный базовый класс
public abstract class Character
{
    private string _name;
    private int _health;
    private int _maxHealth;
    private int _damage;
    protected Random random = new Random();

    public string Name
    {
        get => _name;
        set => _name = value ?? "Unnamed";
    }

    public int Health
    {
        get => _health;
        protected set => _health = Math.Clamp(value, 0, _maxHealth); // Инкапсуляция и валидация
    }

    public int MaxHealth { get => _maxHealth; }
    public int Damage
    {
        get => _damage;
        protected set => _damage = Math.Max(0, value); // Урон не может быть отрицательным
    }

    public int Level { get; protected set; } = 1;
    public int Experience { get; protected set; } = 0;

    // Конструктор
    public Character(string name, int health, int damage)
    {
        Name = name;
        _maxHealth = health;
        Health = health;
        Damage = damage;
    }

    // Абстрактный метод (должен быть реализован в наследниках)
    public abstract void Attack(Character target);

    // Виртуальный метод (можно переопределить)
    public virtual void TakeDamage(int amount)
    {
        Health -= amount;
        Console.WriteLine($"{Name} получил {amount} урона. Осталось здоровья: {Health}");

        if (Health <= 0)
        {
            Console.WriteLine($"{Name} побежден!");
        }
    }

    // Метод для получения опыта и повышения уровня
    public void GainExperience(int exp)
    {
        Experience += exp;
        Console.WriteLine($"{Name} получил {exp} опыта. Всего: {Experience}");

        // Простая система уровней: 100 опыта на уровень
        while (Experience >= Level * 100)
        {
            Experience -= Level * 100;
            LevelUp();
        }
    }

    protected virtual void LevelUp()
    {
        Level++;
        Health += 20; // При повышении уровня увеличиваем макс. здоровье
        Health = MaxHealth; // Полное восстановление
        Damage += 5; // Увеличиваем урон
        Console.WriteLine($"{Name} достиг {Level} уровня! Здоровье: {MaxHealth}, Урон: {Damage}");
    }
}

// Класс Воина (Warrior)
public class Warrior : Character
{
    private const double CritChance = 0.3; // 30% шанс крита

    public Warrior(string name) : base(name, health: 120, damage: 15) { }

    public override void Attack(Character target)
    {
        bool isCrit = random.NextDouble() < CritChance;
        int attackDamage = isCrit ? Damage * 2 : Damage;

        Console.WriteLine($"{Name} атакует {target.Name} на {attackDamage} урона.");
        if (isCrit) Console.WriteLine("**Критический удар!**");

        target.TakeDamage(attackDamage);

        // Получаем опыт за атаку, даже если враг еще жив
        GainExperience(10);
    }
}

// Класс Мага (Mage)
public class Mage : Character
{
    public Mage(string name) : base(name, health: 80, damage: 25) { }

    public override void Attack(Character target)
    {
        Console.WriteLine($"{Name} кастует заклинание в {target.Name} на {Damage} урона.");
        target.TakeDamage(Damage);

        // Шанс самоисцеления после атаки (25%)
        if (random.NextDouble() < 0.25)
        {
            Heal();
        }

        GainExperience(10);
    }

    // Уникальная способность Мага
    public void Heal()
    {
        int healAmount = random.Next(10, 21); // Лечение от 10 до 20 HP
        Health += healAmount;
        Console.WriteLine($"{Name} исцелил себя на {healAmount}. Здоровье: {Health}");
    }
}
п
// Класс Монстра (Monster)
public class Monster : Character
{
    public Monster(string name, int health, int damage) : base(name, health, damage) { }

    public override void Attack(Character target)
    {
        Console.WriteLine($"Монстр {Name} атакует {target.Name} на {Damage} урона.");
        target.TakeDamage(Damage);

        // Монстры тоже получают опыт за атаку
        GainExperience(15);

        if (Level < 3 && Experience >= Level * 100) // Монстр может стать сильнее в бою
        {
            LevelUp();
            Console.WriteLine($"Монстр {Name} стал сильнее! Теперь он уровень {Level}.");
            Damage += 10; // Резкий скачок силы при эволюции монстра
            Health = MaxHealth;
        }
    }
}

// Точка входа в программу
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== БИТВА ГЕРОЕВ ПРОТИВ МОНСТРОВ ===\n");

        // Создаем персонажей и монстров
        var party = new List<Character>
        {
            new Warrior("Арагорн"),
            new Mage("Гэндальф")
            // Можно добавить больше героев: new Warrior("Боромир")
        };

        var monsters = new List<Character>
        {
            new Monster("Гоблин", health: 100, damage: 12),
            new Monster("Тролль", health: 150, damage: 18)
            // Можно добавить больше монстров: new Monster("Скелет", health: 70, damage: 8)
        };

        Random rnd = new Random();

        // Цикл боя. Бой идет раундами.
        while (party.Exists(c => c.Health > 0) && monsters.Exists(m => m.Health > 0))
        {
            Console.WriteLine("\n--- НОВЫЙ РАУНД ---");

            // Ход героев (в случайном порядке)
            foreach (var hero in party.OrderBy(x => rnd.Next()))
            {
                if (hero.Health <= 0) continue; // Мертвые не атакуют

                var aliveMonsters = monsters.Where(m => m.Health > 0).ToList();
                if (!aliveMonsters.Any()) break; // Все монстры мертвы

                var target = aliveMonsters[rnd.Next(aliveMonsters.Count)];
                hero.Attack(target);

                if (monsters.All(m => m.Health <= 0)) break; // Проверка после атаки героя
            }

            if (monsters.All(m => m.Health <= 0)) break; // Проверка перед ходом монстров

            // Ход монстров (в случайном порядке)
            foreach (var monster in monsters.OrderBy(x => rnd.Next()))
            {
                if (monster.Health <= 0) continue;

                var aliveHeroes = party.Where(h => h.Health > 0).ToList();
                if (!aliveHeroes.Any()) break; // Все герои мертвы

                var target = aliveHeroes[rnd.Next(aliveHeroes.Count)];
                monster.Attack(target);

                if (party.All(h => h.Health <= 0)) break; // Проверка после атаки монстра
            }

            System.Threading.Thread.Sleep(1500); // Пауза для наглядности в консоли

            Console.WriteLine("\n--- СТАТУС ПОСЛЕ РАУНДА ---");
            foreach (var hero in party) Console.WriteLine($"{hero.Name} (HP: {hero.Health})");
            foreach (var monster in monsters) Console.WriteLine($"Монстр {monster.Name} (HP: {monster.Health})");

            if (party.All(h => h.Health <= 0))
                Console.WriteLine("\n💀 ПАРТИЯ ПОРАЖЕНА! Монстры победили.");

            if (monsters.All(m => m.Health <= 0))
                Console.WriteLine("\n🎉 ПОБЕДА! Все монстры повержены.");

            if (party.All(h => h.Health <= 0) || monsters.All(m => m.Health <= 0))
                break;

            Console.WriteLine("\n--- БОЙ ПРОДОЛЖАЕТСЯ ---");


            // Небольшая пауза для чтения лога перед следующим раундом.
            System.Threading.Thread.Sleep(2500);
        }
    }
}