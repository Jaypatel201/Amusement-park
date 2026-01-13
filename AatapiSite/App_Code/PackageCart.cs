using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
/// <summary>
/// Summary description for PackageCart
/// </summary>
public class PackageCart
{
	public PackageCart()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public int PackageId { get; set; }
    public string Name { get; set; }
    public int NoOfAdult { get; set; }
    public decimal? PricePerAdult { get; set; }
    public int NoOfChild { get; set; }
    public decimal? PricePerChild { get; set; }
    public decimal? SubTotal { get; set; }
   
}