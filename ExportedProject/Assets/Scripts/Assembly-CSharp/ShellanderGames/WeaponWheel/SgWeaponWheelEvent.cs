namespace ShellanderGames.WeaponWheel
{
	public struct SgWeaponWheelEvent
	{
		public readonly SgWeaponWheelEventType type;

		public readonly SgSliceController slice;

		public SgWeaponWheelEvent(SgWeaponWheelEventType type, SgSliceController slice)
		{
			this.type = SgWeaponWheelEventType.Dehighlight;
			this.slice = null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
