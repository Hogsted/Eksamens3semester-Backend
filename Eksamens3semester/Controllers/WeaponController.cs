using Eksamens3semester.Models;
using Eksamens3semester.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eksamens3semester.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeaponController : ControllerBase
    {
        private readonly WeaponRepository _repository;

        public WeaponController(WeaponRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<Weapon>> GetAll()
        {
            return Ok(_repository.GetAll());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Weapon> GetById(int id)
        {
            var weapon = _repository.GetById(id);
            if (weapon == null) return NotFound();
            return Ok(weapon);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public ActionResult<Weapon> Add(Weapon weapon)
        {
            var created = _repository.Add(weapon);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Weapon> Update(int id, Weapon weapon)
        {
            var updated = _repository.Update(id, weapon);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
    }
}
