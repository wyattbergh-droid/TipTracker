using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Tiptracker1
{
    public class Tip
    {
        // private constraints on properties
        public DateTime Date { get; set; } = DateTime.Today;
        public string Shift { get; set; } = "Dinner";
        public decimal Hours { get; set; }
        public decimal CashTips { get; set; }
        public decimal CardTips { get; set; } // Card and cash seperated for added tracking overall
        public decimal TotalTips { get; set; }// Combines the card and cash tips for easier use later.

        // Default
        // Constructor
        public Tip()
        {

        }

        public Tip(DateTime date, string shift, decimal cashTips = 0, decimal cardTips = 0, decimal hours = 0)
        {
            Date = date;
            Shift = shift;
            Hours = hours;
            CashTips = cashTips;
            CardTips = cardTips;
            TotalTips = cardTips + cashTips;
        }

        
    }
}
