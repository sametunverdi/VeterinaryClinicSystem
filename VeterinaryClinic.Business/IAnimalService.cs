using VeterinaryClinic.Entities;
using System.Collections.Generic;

namespace VeterinaryClinic.Business
{
    public interface IAnimalService
    {
        IEnumerable<Animal> GetAnimalsByOwnerId(int ownerId);

        Animal GetAnimalById(int id);
        void CreateAnimal(Animal animal);
        void UpdateAnimal(Animal animal);
        void DeleteAnimal(int id);
    }
}