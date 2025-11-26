using SmartLibrary.DTO;
using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Services
{
    public class FineService
    {
        private readonly IFineService _fineRepo;

        public FineService(IFineService fineRepo)
        {
            _fineRepo = fineRepo;
        }

        public IEnumerable<Fine> GetAllFines()
        {
            return _fineRepo.GetAll();
        }

        public Fine GetFineById(int id)
        {
            return _fineRepo.GetById(id);
        }

        public Fine CreateFine(FineDto dto)
        {
            var fine = new Fine
            {
                Id = dto.LoanId,
                Amount = dto.Amount
            };
            return _fineRepo.Add(fine);
        }

        public Fine UpdateFine(int id, FineDto dto)
        {
            var fine = _fineRepo.GetById(id);
            if (fine == null) return null;

            fine.Id = dto.LoanId;
            fine.Amount = dto.Amount;

            return _fineRepo.Update(fine);
        }

        public bool DeleteFine(int id)
        {
            return _fineRepo.Delete(id);
        }

        public decimal? CalculateFine(int loanId)
        {
            return _fineRepo.CalculateFine(loanId);
        }
    }
}
