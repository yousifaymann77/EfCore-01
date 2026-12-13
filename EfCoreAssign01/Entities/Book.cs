using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreAssign01.Entities
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public String Isbn { get; set; }
        public decimal Price { get; set; }
        public int NoOfPages { get; set; }
        public int YearOfPublish { get; set; }
        public bool InStock { get; set; }
        public int  CategoryId { get; set; }
    }
}
