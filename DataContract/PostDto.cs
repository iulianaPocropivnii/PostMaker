
using System;

namespace DataContract
{
    //transfera datele dintre aplication layer si bistes logic layer
    public class PostDto
    {
        public int Id { get; set; }
        public string Author { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
