using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ASC.Business.Interfaces;
using ASC.DataAccess.Interfaces;
using ASC.Model.Models;

namespace ASC.Business
{
    public class MasterDataOperations : IMasterDataOperations
    {
        private readonly IUnitOfWork _unitOfWork;
        public MasterDataOperations(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<MasterDataKey>> GetAllMasterKeysAsync()
        {
            return (await _unitOfWork.Repository<MasterDataKey>().FindAllAsync()).ToList();
        }

        public async Task<MasterDataKey> GetMasterKeyByNameAsync(string key)
        {
            return (await _unitOfWork.Repository<MasterDataKey>().FindAllByPartitionKeyAsync(key)).FirstOrDefault();
        }

        public async Task<bool> InsertMasterKeyAsync(MasterDataKey key)
        {
            await _unitOfWork.Repository<MasterDataKey>().AddAsync(key);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<bool> UpdateMasterKeyAsync(string oldKeyName, MasterDataKey key)
        {
            var repository = _unitOfWork.Repository<MasterDataKey>();
            var oldKey = (await repository.FindAllByPartitionKeyAsync(oldKeyName)).FirstOrDefault();
            if (oldKey == null)
                return false;

            oldKey.IsActive = key.IsActive;
            oldKey.Name = key.Name;
            repository.Update(oldKey);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<List<MasterDataValue>> GetAllMasterValuesAsync()
        {
            return (await _unitOfWork.Repository<MasterDataValue>().FindAllAsync()).ToList();
        }

        public async Task<List<MasterDataValue>> GetAllMasterValuesByKeyAsync(string key)
        {
            return (await _unitOfWork.Repository<MasterDataValue>().FindAllByPartitionKeyAsync(key)).ToList();
        }

        public async Task<MasterDataValue> GetMasterValueByNameAsync(string key, string value)
        {
            return (await _unitOfWork.Repository<MasterDataValue>().FindAsync(key, value));
        }

        public async Task<bool> InsertMasterValueAsync(MasterDataValue value)
        {
            await _unitOfWork.Repository<MasterDataValue>().AddAsync(value);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<bool> UpdateMasterValueAsync(string key, string oldValueName, MasterDataValue value)
        {
            var repository = _unitOfWork.Repository<MasterDataValue>();
            var oldValue = await repository.FindAsync(key, oldValueName);
            if (oldValue == null)
                return false;

            oldValue.IsActive = value.IsActive;
            oldValue.Name = value.Name;
            repository.Update(oldValue);
            return _unitOfWork.CommitTransaction() > 0;
        }
    }
}
