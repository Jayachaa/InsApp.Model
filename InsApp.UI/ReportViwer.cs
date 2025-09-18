using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InsApp.Bussiness;

namespace InsApp.UI
{
	internal class ReportViwer
	{
		public void Print(List<Report> reports)
		{
			Console.WriteLine("INSURANCE LIST\r\n");

			Console.WriteLine($"LeadName \t|\t DOB \t|\t Address \t|\t PlanName \t|\t Premium");
			foreach(Report report in reports)
			{
				Console.WriteLine($"{report.LeadName} \t|\t {report.DOB} \t|\t {report.Address} \t|\t {report.PlanName} \t|\t {report.Premium}");
			}
		}
	}
}
