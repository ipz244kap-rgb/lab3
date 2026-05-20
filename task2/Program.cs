using System;
using System.Text;

namespace StructuralPatternsLab
{
    public interface IHero
    {
        string GetDescription();
        int GetPower();
    }

    public class Warrior : IHero
    {
        public string GetDescription() => "Warrior";
        public int GetPower() => 100;
    }

    public class Mage : IHero
    {
        public string GetDescription() => "Mage";
        public int GetPower() => 80;
    }

    public class Palladin : IHero
    {
        public string GetDescription() => "Palladin";
        public int GetPower() => 90;
    }

    public abstract class InventoryDecorator : IHero
    {
        protected IHero _hero;

        public InventoryDecorator(IHero hero)
        {
            _hero = hero;
        }

        public virtual string GetDescription() => _hero.GetDescription();
        public virtual int GetPower() => _hero.GetPower();
    }

    public class Weapon : InventoryDecorator
    {
        private readonly string _weaponName;
        private readonly int _damage;

        public Weapon(IHero hero, string weaponName, int damage) : base(hero)
        {
            _weaponName = weaponName;
            _damage = damage;
        }

        public override string GetDescription() => $"{base.GetDescription()} -> Weapon [{_weaponName}]";
        public override int GetPower() => base.GetPower() + _damage;
    }

    public class Clothing : InventoryDecorator
    {
        private readonly string _clothingName;
        private readonly int _defense;

        public Clothing(IHero hero, string clothingName, int defense) : base(hero)
        {
            _clothingName = clothingName;
            _defense = defense;
        }

        public override string GetDescription() => $"{base.GetDescription()} -> Clothing [{_clothingName}]";
        public override int GetPower() => base.GetPower() + _defense;
    }

    public class Artifact : InventoryDecorator
    {
        private readonly string _artifactName;
        private readonly int _magicPower;

        public Artifact(IHero hero, string artifactName, int magicPower) : base(hero)
        {
            _artifactName = artifactName;
            _magicPower = magicPower;
        }

        public override string GetDescription() => $"{base.GetDescription()} -> Artifact [{_artifactName}]";
        public override int GetPower() => base.GetPower() + _magicPower;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            IHero warrior = new Warrior();
            warrior = new Clothing(warrior, "Броня", 50);
            warrior = new Weapon(warrior, "Меч", 40);

            IHero mage = new Mage();
            mage = new Clothing(mage, "Плащ", 10);
            mage = new Artifact(mage, "Амулет рожевий", 30);
            mage = new Artifact(mage, "Амулет блакитний", 20);

            IHero palladin = new Palladin();
            palladin = new Clothing(palladin, "Облдунки", 45);
            palladin = new Weapon(palladin, "Молот", 35);
            palladin = new Artifact(palladin, "Амулет чорний", 15);

            Console.WriteLine($"{warrior.GetDescription()} | Загальна сила: {warrior.GetPower()}");
            Console.WriteLine($"{mage.GetDescription()} | Загальна сила: {mage.GetPower()}");
            Console.WriteLine($"{palladin.GetDescription()} | Загальна сила: {palladin.GetPower()}");
        }
    }
}