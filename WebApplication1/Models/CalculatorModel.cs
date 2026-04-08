using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Lab1.Models
{
    public class CalculatorModel
    {
        
        [Required(ErrorMessage = "Первый операнд обязателен")]
        public uint FirstOperand { get; set; }

        [Range(0f, 1000f, ErrorMessage = "Второй операнд от 0 до 1000")]
        public float SecondOperand { get; set; }

        public string Operation { get; set; }
        public float Result { get; set; }
        
    }
}