using NodeCanvas.Framework;

namespace __Project__.Scripts.BT.CustomerHelperTasks.Conditions
{
	public class CanSelfCheckoutUsable : ConditionTask
	{
		public BBParameter<Checkout> Checkout;

		public SelfCheckout SelfCheckout => null;

		protected override bool OnCheck()
		{
			return false;
		}
	}
}
