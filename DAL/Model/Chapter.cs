using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.Model
{
    public class Chapter
    {
        public int ChapterId { get; set; }
        public string Title { get; set; }
        public int OrderNo { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }
        public int CourseId { get; set; }
        public List<Lesson> Lessons { get; set; }
        public Assessment Assessment { get; set; }

    }
}
