using System.Collections.Generic;

namespace ASC.Web.Areas.Configuration.Models;

public class MasterKeysViewModel
{
    public MasterDataKeyViewModel NewKey { get; set; } = new();

    public List<MasterDataKeyViewModel> Keys { get; set; } = new();
}
