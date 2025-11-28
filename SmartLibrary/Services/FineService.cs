//using SmartLibrary.DTO;
//using SmartLibrary.Interfaces;
//using SmartLibrary.Models;
//using SmartLibrary.Data;
//using System.Linq;

//namespace SmartLibrary.Services
//{
//    public class FineService
//    {
//        private readonly IFineRepository _fineRepo;
//        private readonly LibraryDbContext _context;

//        public FineService(IFineRepository fineRepo, LibraryDbContext context)
//        {
//            _fineRepo = fineRepo;
//            _context = context;
//        }

//        public decimal? CalculateFine(int loanId)
//        {
//            var loan = _context.Loans.FirstOrDefault(l => l.Id == loanId);
//            if (loan == null || !loan.Returned) return null;

//            var overdueDays = (DateTime.Now - loan.DueDate).Days;
//            return overdueDays > 0 ? overdueDays * 5 : 0; // 5 units per day
//        }

//        //public Fine CreateFine(FineDto dto)
//        //{
//        //    var fine = new Fine { Loan = _context.Loans.Find(dto.LoanId), Amount = dto.Amount };
//        //    return _fineRepo.Add(fine);
//        //}

//        public Fine UpdateFine(int id, FineDto dto)
//        {
//            var fine = _fineRepo.GetById(id);
//            if (fine == null) return null;

//            fine.Amount = dto.Amount;
//            return _fineRepo.Update(fine);
//        }

//        public bool DeleteFine(int id) => _fineRepo.Delete(id);
//        public Fine GetFineById(int id) => _fineRepo.GetById(id);
//        public IEnumerable<Fine> GetAllFines() => _fineRepo.GetAll();
//    }
//}
