using ASC.Model.Models;

namespace ASC.Business.Interfaces;

public interface IMasterDataCacheOperations
{
    Task<MasterDataCache> GetMasterDataCacheAsync();
    Task RefreshMasterDataCacheAsync();
}
