using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business; 
using VeterinaryClinic.Entities; 
using Microsoft.AspNetCore.Authorization; 

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")] // Bu controller'a "siteadi.com/api/animals" adresinden ulaşılacak
    [ApiController]
    public class AnimalsController : ControllerBase
    {
        
        private readonly IAnimalService _animalService;

        
        public AnimalsController(IAnimalService animalService)
        {
            _animalService = animalService;
        }

        
        [HttpGet("owner/{ownerId}")]
        
        public IActionResult GetAnimalsByOwner(int ownerId)
        {
            var animals = _animalService.GetAnimalsByOwnerId(ownerId);
            return Ok(animals); 
        }

       
        [HttpGet("{id}")]
        public IActionResult GetAnimal(int id)
        {
            var animal = _animalService.GetAnimalById(id);
            if (animal == null)
            {
                return NotFound(); 
            }
            return Ok(animal); 
        }

        
        [HttpPost]
        public IActionResult CreateAnimal(Animal animal)
        {
            _animalService.CreateAnimal(animal);
            return CreatedAtAction(nameof(GetAnimal), new { id = animal.Id }, animal);
        }

        
        [HttpPut("{id}")]
        public IActionResult UpdateAnimal(int id, Animal animal)
        {
            if (id != animal.Id)
            {
                return BadRequest(); 
            }

            _animalService.UpdateAnimal(animal);
            return NoContent(); 
        }

       
        [HttpDelete("{id}")]
        public IActionResult DeleteAnimal(int id)
        {
            _animalService.DeleteAnimal(id);
            return NoContent(); 
        }
    }
}