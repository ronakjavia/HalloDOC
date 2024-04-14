using DataAccessLayer.ViewModels.Admin.MyProfile;
using DataAccessLayer.ViewModels.Admin.Partners;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IPartnerRepository
    {
        Task<PartnerMain> Partners();
        Task<PartnerMain> Business();
        Task<bool> Business(PartnerMain pm);
        Task<PartnerMain> EditBusiness(int id);
        Task<bool> EditBusiness(PartnerMain pm);
        Task<bool> DeleteBusiness(int id);
    }
}
