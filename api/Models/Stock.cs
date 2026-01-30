using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Security.Cryptography.X509Certificates;

/// <summary>
/// Summary description for Class1
/// </summary>
namespace api.Models
{
	public class Stock
	{
		public int Id { get; set; }
        
        public string symbol { get; set; } = string.Empty;
        
        public string CompanyName { get; set; } = string.Empty;
        
        public decimal Purchase { get; set; }
     
        public decimal LastDiv { get; set; }
     
        public string Indrustry { get; set; } = string.Empty;
        
        public long MarketCap { get; set; }

        // navigation -> 1:M ewlationship hota h

        public List<Comment> Comments { get; set; } = new List<Comment>();

}
}
