using System;
using ES3Internal;
using UnityEngine.Scripting;

namespace ES3Types
{
	[Preserve]
	public abstract class ES3GenericType : ES3Type
	{
		public Type[] genericArguments;

		public ES3Type[] genericArgumentES3Types;

		public ES3Type argumentES3Type;

		public Type genericArgument;

		private ES3Reflection.ES3ReflectedMember hasValueProperty;

		private ES3Reflection.ES3ReflectedMember valueProperty;

		public ES3GenericType(Type type)
			: base(null)
		{
		}

		public override void Write(object obj, ES3Writer writer)
		{
		}

		public override object Read<T>(ES3Reader reader)
		{
			return null;
		}
	}
}
