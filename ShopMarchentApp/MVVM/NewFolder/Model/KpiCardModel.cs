using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopMarchentApp.MVVM.NewFolder.Model
{
    public class KpiCardModel
    {
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Trend { get; set; } = string.Empty;
        public string SubLabel { get; set; } = "vs previous 7 days";
        public bool IsPositive { get; set; } = true;
    }
}
