using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ASC.Model.Models;

namespace ASC.Business.Interfaces
{
    public interface IMasterDataOperations
    {
        // Master Data Keys
        Task<List<MasterDataKey>> GetAllMasterKeysAsync();
        Task<MasterDataKey> GetMasterKeyByNameAsync(string key);
        Task<bool> InsertMasterKeyAsync(MasterDataKey key);
        Task<bool> UpdateMasterKeyAsync(string oldKeyName, MasterDataKey key);

        // Master Data Values
        Task<List<MasterDataValue>> GetAllMasterValuesAsync();
        Task<List<MasterDataValue>> GetAllMasterValuesByKeyAsync(string key);
        Task<MasterDataValue> GetMasterValueByNameAsync(string key, string value);
        Task<bool> InsertMasterValueAsync(MasterDataValue value);
        Task<bool> UpdateMasterValueAsync(string key, string oldValueName, MasterDataValue value);
    }
}
