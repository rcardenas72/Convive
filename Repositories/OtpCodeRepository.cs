using Condominio.Web.Data;
using Condominio.Web.Models;
using Condominio.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Web.Repositories
{
    public class OtpCodeRepository : IOtpCodeRepository
    {
        private readonly AppDbContext _context;

        public OtpCodeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(OtpCode otpCode)
        {
            _context.OtpCodes.Add(otpCode);
            await _context.SaveChangesAsync();
        }

        public async Task<OtpCode?> GetValidOtpAsync(int userId)
        {
            return await _context.OtpCodes
                .AsNoTracking()
                .Where(o => o.UserId == userId
                         && !o.IsUsed
                         && o.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task MarkAsUsedAsync(int otpId)
        {
            var otp = await _context.OtpCodes.FindAsync(otpId);
            if (otp != null)
            {
                otp.IsUsed = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task InvalidateActiveOtpsAsync(int userId)
        {
            var activeOtps = await _context.OtpCodes
                .Where(o => o.UserId == userId && !o.IsUsed)
                .ToListAsync();

            foreach (var otp in activeOtps)
            {
                otp.IsUsed = true;
            }

            await _context.SaveChangesAsync();
        }
    }
}
