using System;
using System.Collections.Generic;
using System.Text;

namespace BeautyRate
{
    public class Review
    {
        public string Date { get; set; }      
        public string Author { get; set; }   
        public string Category { get; set; }  
        public int Rating { get; set; }       
        public string Text { get; set; }      
        public string ToFileString()
        {
            return $"{Date};{Author};{Category};{Rating};{Text}";
        }
    }
}