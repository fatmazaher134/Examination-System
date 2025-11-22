using System.Threading.Tasks;

namespace ExaminationSystem.Services
{
    public class RoleFeatureService 
    {
        GenericRepository<RoleFeature> _roleFeatureRepository;  
        public RoleFeatureService(GenericRepository<RoleFeature> roleFeatureRepository)
        {
            _roleFeatureRepository = roleFeatureRepository;
        }
        public async Task AssignFeatureTorole(Role role, Feature feature)
        {
            RoleFeature roleFeature = new RoleFeature
            {
                Role = role,
                Feature = feature
            };
            await _roleFeatureRepository.AddAsync(roleFeature);
        }

        internal async Task<bool> CheckFeatureAccess(Role role, Feature feature)
        {
            var roleFeatures = await _roleFeatureRepository.GetAllAsync();
            var roleFeature = roleFeatures.Where(rf => rf.Role == role && rf.Feature == feature);
            return roleFeature.Any();
        }
    }
}
