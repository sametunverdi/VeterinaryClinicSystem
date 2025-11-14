using VeterinaryClinic.Entities;
using VeterinaryClinic.DataAccess;
using System.Collections.Generic;
using System.Linq; 

namespace VeterinaryClinic.Business
{
    public class AnimalService : IAnimalService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnimalService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<Animal> GetAnimalsByOwnerId(int ownerId)
        {          
            return _unitOfWork.AnimalRepository.Find(a => a.OwnerId == ownerId);
        }

        public Animal GetAnimalById(int id)
        {
            return _unitOfWork.AnimalRepository.GetById(id);
        }

        public void CreateAnimal(Animal animal)
        {       
            _unitOfWork.AnimalRepository.Add(animal);

            _unitOfWork.Save();
        }

        public void UpdateAnimal(Animal animal)
        {
            _unitOfWork.AnimalRepository.Update(animal);
            _unitOfWork.Save();
        }

        public void DeleteAnimal(int id)
        {
            var animal = _unitOfWork.AnimalRepository.GetById(id);
            if (animal != null)
            {
                _unitOfWork.AnimalRepository.Remove(animal);
                _unitOfWork.Save();
            }
        }
    }
}