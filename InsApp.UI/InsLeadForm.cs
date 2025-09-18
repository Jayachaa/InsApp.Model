using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InsApp.Bussiness;
using InsApp.Model;

namespace InsApp.UI
{
	internal class InsLeadForm
	{
		private LeadBO _leadBO = new LeadBO();
		internal void Add()
		{
			Lead lead = new Lead();

			Console.WriteLine("ADD LEAD");
			Console.WriteLine("_________");

			Console.WriteLine("Enter Lead name: ");
			string strName = Console.ReadLine();
			lead.Name = strName;

			Console.WriteLine("Enter DOB: ");
			string strDate = Console.ReadLine();
			DateTime dtDOB = DateTime.Parse(strDate);
			lead.DOB = dtDOB;

			Console.WriteLine("Enter Address: ");
			string strAddress = Console.ReadLine();
			lead.Address = strAddress;

			_leadBO.Add(lead);
		}

		internal List<Lead>  GetList()
		{
			return _leadBO.GetAll();
		}
	}
}
