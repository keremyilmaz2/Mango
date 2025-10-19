using Mango.Services.RewardAPI.Message;
using Mango.Services.RewardAPI.Models;

namespace Mango.Services.RewardAPI.Services
{
    public interface IRewardsService
    {
        Task UpdateRewards(RewardsMessage rewardsMessage);
    }
}
