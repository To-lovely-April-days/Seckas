using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Entities
{
    [Table("Setting")]
    public class SettingEntity : BaseEntity
    {
        [PrimaryKey,Identity]
        public int? Id { get; set; }

        [Column]
        public string FilePath { get; set; }


        [Column]
        public string Name { get; set; }

    }
}
