using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InsApp.Bussiness;

namespace InsApp.UI
{
	internal class InsManager
	{
		
		private InsLeadForm _insLeadForm = new InsLeadForm(); 
		private InsPlanForm _insPlanForm = new InsPlanForm();

		public void Run()
		{	
			Console.WriteLine("INSURANCE MANAGER\r\n");

			while(true)
			{
				Console.WriteLine("1. Add Leads");
				Console.WriteLine("2. Add Plans");
				Console.WriteLine("3. View report");
				Console.WriteLine("4. Exit");
				Console.Write("Enter your choice: ");

				string choice = Console.ReadLine();

				switch(choice)
				{
					case "1":
						_insLeadForm.Add();
						break;
					case "2":
						_insPlanForm.Add();
						break;
					case "3":
						Report report = new Report(_insLeadForm.GetList(), _insPlanForm.GetList());
						List<Report> reports = report.GenerateReport();

						ReportViwer reportViwer = new ReportViwer();
						reportViwer.Print(reports);
						break;
					case "4":
						return;
					default:
						Console.WriteLine("Invalid option.");
						break;
				}
			}
		}
	}
}
