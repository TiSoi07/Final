using System;
using System.Collections.Generic;
using System.Data.Linq.Mapping;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
  
        public class Events
        {
            [Column(IsPrimaryKey = true, IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
            public int event_id { get; set; }
            public DateTime event_time { get; set; }

            public string event_type { get; set; }

            public int? product_id { get; set; }

            public int? category_id { get; set; }

            public string category_code { get; set; }

            public string brand { get; set; }

            public decimal? price { get; set; }

            public int? user_id { get; set; }

            public string user_session { get; set; }
        }
    
}