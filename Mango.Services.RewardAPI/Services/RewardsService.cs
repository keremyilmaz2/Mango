using Mango.Services.RewardAPI.Data;
using Mango.Services.RewardAPI.Message;
using Mango.Services.RewardAPI.Models;

using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Mango.Services.RewardAPI.Services
{
    public class RewardsService : IRewardsService
    {
        private DbContextOptions<AppDbContext> _dboptions;

        public RewardsService(DbContextOptions<AppDbContext> dboptions)
        {
            _dboptions = dboptions;
        }

        

        public async Task UpdateRewards(RewardsMessage rewardsMessage)
        {
            try
            {
                Rewards rewards = new()
                {
                    OrderId = rewardsMessage.OrderId,   
                    RewardsActivity = rewardsMessage.RewardsActivity,
                    UserId = rewardsMessage.userId,
                    RewardsDate = DateTime.Now,
                };
                await using var _db = new AppDbContext(_dboptions);
                await _db.Rewards.AddAsync(rewards);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
               
            }
        }

    }
}
