using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.IRepositeries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class ProgramCleanupService : IProgramCleanupService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProgramCleanupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task DeleteExpiredProgramsAsync()
        {
            var expiredPrograms = await _unitOfWork.Repository<Program>()
                .GetAllAsync(); // optionally filter by endDate < DateTime.UtcNow

            foreach (var program in expiredPrograms.Where(p => p.endDate < DateTime.UtcNow))
            {
                await _unitOfWork.Repository<Program>().DeleteAsync(program);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
