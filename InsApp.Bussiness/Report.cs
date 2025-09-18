using System;
using System.Collections.Generic;
using System.Linq;
using InsApp.Model;

namespace InsApp.Bussiness
{
	public class Report
	{
		#region Fields
		private readonly List<Lead> _leads = new List<Lead>();
		private readonly List<Plan> _plans = new List<Plan>();
		#endregion

		#region Properties
		public string LeadName { get; set; }
		public DateTime DOB { get; set; }
		public string Address { get; set; }
		public string PlanName { get; set; }
		public decimal Premium { get; set; }
		#endregion

		#region Constructors
		public Report(List<Lead> leads, List<Plan> plans)
		{
			_leads = leads;
			_plans = plans;
		}

		private Report()
		{
		}
		#endregion

		#region Publics
		public List<Report> GenerateReport()
		{
			IEnumerable<Report> query = from lead in _leads
			                            from plan in _plans
			                            select new Report
			                                   {
				                                   LeadName = lead.Name,
				                                   DOB = lead.DOB,
				                                   Address = lead.Address,
				                                   PlanName = plan.Name,
				                                   Premium = plan.Premium
			                                   };
			return query.ToList();
		}
		#endregion
	}
}