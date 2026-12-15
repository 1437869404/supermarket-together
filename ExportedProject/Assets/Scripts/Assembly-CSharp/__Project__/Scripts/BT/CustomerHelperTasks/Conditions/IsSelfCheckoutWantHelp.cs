using NodeCanvas.Framework;

namespace __Project__.Scripts.BT.CustomerHelperTasks.Conditions
{
	public class IsSelfCheckoutWantHelp : ConditionTask
	{
		public BBParameter<Checkout> checkoutParam;

		private Checkout Checkout => null;

		protected override bool OnCheck()
		{
			return false;
		}
	}
}
