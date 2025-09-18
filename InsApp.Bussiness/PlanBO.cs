using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InsApp.Model;

namespace InsApp.Bussiness
{
	public class PlanBO
	{
		private List<Plan> _plans = new List<Plan>();
		public void Add(Model.Plan plan)
		{
			_plans.Add(plan);
		}

		public List<Plan> GetAll()
		{
			return _plans;
		}
	}
}
