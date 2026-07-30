using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DAL.Model
{
    public class Choice
    {
        public int ChoiceId { get; set; }

        public Question Question { get; set; }
        [ForeignKey("QuestionId")]
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public bool IsCorrect { get; set; } 
        public int OrderNo { get; set; }
    }
}
