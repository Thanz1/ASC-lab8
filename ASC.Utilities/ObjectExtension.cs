using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace ASC.Utilities
{
    public static class ObjectExtension
    {
        public static string ToJson(this object value)
        {
            return value != null ? JsonConvert.SerializeObject(value) : string.Empty;
        }
    }
}
