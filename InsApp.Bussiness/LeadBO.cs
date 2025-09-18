using System.Collections.Generic;
using InsApp.Model;

namespace InsApp.Bussiness
{
	public class LeadBO
	{
		#region Fields
		private readonly List<Lead> _leads = new List<Lead>();
		#endregion

		#region Publics
		public void Add(Lead lead)
		{
			_leads.Add(lead);
		}

		public List<Lead> GetAll()
		{
			return _leads;
		}
		#endregion
	}
}