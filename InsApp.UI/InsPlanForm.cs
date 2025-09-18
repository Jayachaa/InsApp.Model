using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InsApp.Bussiness;
using InsApp.Model;

namespace InsApp.UI
{
	internal class InsPlanForm
	{
		private PlanBO _planBO = new PlanBO();
		internal void Add()
		{
			Plan plan = new Plan();

			Console.WriteLine("ADD PLAN");
			Console.WriteLine("_________");

			Console.WriteLine("Enter Plan name: ");
			string strName = Console.ReadLine();
			plan.Name = strName;

			Console.WriteLine("Enter Premium: ");
			string strPremium = Console.ReadLine();
			Decimal dstrPremium = Decimal.Parse(strPremium);
			plan.Premium = dstrPremium;

			_planBO.Add(plan);
		}

		internal List<Plan> GetList()
		{
			return _planBO.GetAll();
		}
	}
}
