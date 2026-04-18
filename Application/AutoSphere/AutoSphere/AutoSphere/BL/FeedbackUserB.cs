using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class FeedbackUserB
    {
        public string Name { get; set; }
        public string Comment { get; set; }
        public string Rating { get; set; }
        public FeedbackUserB(string Name, string Comment, string Rating) 
        {
            this.Name = Name;
            this.Comment = Comment;
            this.Rating = Rating;
        }
    }
}
