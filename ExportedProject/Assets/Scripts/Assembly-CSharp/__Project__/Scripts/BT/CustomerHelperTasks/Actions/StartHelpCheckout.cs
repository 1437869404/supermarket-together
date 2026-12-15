using NodeCanvas.Framework;

namespace __Project__.Scripts.BT.CustomerHelperTasks.Actions
{
	public class StartHelpCheckout : ActionTask
	{
		public BBParameter<CustomerHelper> helperParam;

		public BBParameter<SelfCheckout> scParam;

		private CustomerHelper Helper => null;

		private SelfCheckout SelfCheckout => null;

		protected override void OnExecute()
		{
		}
	}
}
