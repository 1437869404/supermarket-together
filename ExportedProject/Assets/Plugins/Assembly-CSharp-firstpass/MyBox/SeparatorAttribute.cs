using UnityEngine;

namespace MyBox
{
	/// <summary>
	/// 分隔线特性。原版导出时构造函数为空、Title 未赋值，
	/// 这里补上正确实现（纯编辑器表现，不影响运行时逻辑）。
	/// </summary>
	public class SeparatorAttribute : PropertyAttribute
	{
		public readonly string Title;

		public readonly bool WithOffset;

		public SeparatorAttribute()
		{
			Title = string.Empty;
			WithOffset = false;
		}

		public SeparatorAttribute(string title, bool withOffset = false)
		{
			Title = title ?? string.Empty;
			WithOffset = withOffset;
		}
	}
}