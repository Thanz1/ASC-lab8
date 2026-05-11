using ASC.Business;
using ASC.Business.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ASC.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddCongfig(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<IMasterDataOperations, MasterDataOperations>();
        services.AddScoped<IMasterDataCacheOperations, MasterDataCacheOperations>();
        services.AddScoped<IServiceRequestOperations, ServiceRequestOperations>();
        // AutoMapper 16+: overload mặc định yêu cầu lambda cấu hình trước danh sách assembly/type chứa Profile.
        services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = config.GetSection("CacheSettings:CacheConnectionString").Value;
            options.InstanceName = config.GetSection("CacheSettings:CacheInstance").Value;
        });
        return services;
    }

    public static IServiceCollection AddMyDependencyGroup(this IServiceCollection services, IConfiguration config)
    {
        return services.AddCongfig(config);
    }
}
