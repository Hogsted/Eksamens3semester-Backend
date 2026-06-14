using Eksamens3semester.Models;

namespace Eksamens3semester.Repositories
{
    public class WeaponRepository
    {
        private List<Weapon> _weapons = new List<Weapon>
        {
            new Weapon { Id = 1, Name = "Excalibur", Damage = 100, Range = 2 },
            new Weapon { Id = 2, Name = "Longbow", Damage = 45, Range = 150 },
            new Weapon { Id = 3, Name = "Dagger", Damage = 20, Range = 1 },
            new Weapon { Id = 4, Name = "Crossbow", Damage = 60, Range = 100 },
            new Weapon { Id = 5, Name = "Warhammer", Damage = 85, Range = 3 }
        };

        private int _nextId = 6;

        public List<Weapon> GetAll()
        {
            return _weapons;
        }

        public Weapon? GetById(int id)
        {
            return _weapons.FirstOrDefault(w => w.Id == id);
        }

        public Weapon Add(Weapon weapon)
        {
            weapon.Id = _nextId++;
            _weapons.Add(weapon);
            return weapon;
        }

        public Weapon? Update(int id, Weapon updatedWeapon)
        {
            var existing = _weapons.FirstOrDefault(w => w.Id == id);
            if (existing == null) return null;

            existing.Name = updatedWeapon.Name;
            existing.Damage = updatedWeapon.Damage;
            existing.Range = updatedWeapon.Range;
            return existing;
        }
    }
}
