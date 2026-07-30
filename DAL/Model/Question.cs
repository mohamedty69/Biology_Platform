using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.Model
{
    public class Question
    {
        public int QuestionId { get; set; }
        [ForeignKey("AssessmentId")]
        public Assessment Assessment { get; set; }
        public int AssessmentId { get; set; }
        public List<Choice> Choices { get; set; }
        public string QuestionText { get; set; }
        public decimal  Points { get; set; }
        public int OrderNo { get; set; }

    }
}
