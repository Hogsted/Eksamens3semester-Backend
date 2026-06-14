namespace Eksamens3semester.Models
{
    public class Weapon
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Damage { get; set; }
        public int Range { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Damage: {Damage}, Range: {Range}";
        }
    }
}
