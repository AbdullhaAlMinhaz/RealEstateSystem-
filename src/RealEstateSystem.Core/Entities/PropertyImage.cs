using RealEstateSystem.Core.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RealEstateSystem.Core.Entities
{
    public class PropertyImage : AuditableEntity
    {
        // public int Id;
        public long PropertyId { get; set; }
        public Property Property { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public int DisplayOrder { get; set; }
        public DateTimeOffset UploadedDate { get; set; }
    }
}
