using System.Collections.Generic;

namespace ASC.Web.Areas.Configuration.Models;

public class MasterValuesViewModel
{
    public MasterDataKeyViewModel? ParentKey { get; set; }

    public MasterDataValueViewModel NewValue { get; set; } = new();

    public List<MasterDataValueViewModel> Values { get; set; } = new();
}
