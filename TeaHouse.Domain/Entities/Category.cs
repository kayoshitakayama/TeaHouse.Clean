using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeaHouse.Domain.Entities
{
    [Table("categories")]
    public class Category
    {
        [Key]
        [Column("id_category")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}