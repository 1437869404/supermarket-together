using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TinyGiantStudio.Text
{
	[DisallowMultipleComponent]
	public class ButtonInputProcessor : MonoBehaviour
	{
		[Serializable]
		public class StandardInput
		{
			public KeyCode key;

			public UnityEvent unityEvent;

			[HideInInspector]
			public float lastPressed;
		}

		[Tooltip("How long you have to press a key down for it to register as a second key press")]
		public float tickRate;

		public float tickRateSideWays;

		public UnityEvent upAxisEvent;

		public UnityEvent downAxisEvent;

		public UnityEvent leftAxisEvent;

		public UnityEvent rightAxisEvent;

		public UnityEvent submitEvent;

		private float lastPressedUp;

		private float lastPressedDown;

		private float lastPressedLeft;

		private float lastPressedRight;

		private float lastPressedSubmit;

		private Vector2 axisInput;

		private float axisSensitivity;

		private string verticalAxisString;

		private string horizontalAxisString;

		private string submitString;

		[HideInInspector]
		public List<StandardInput> inputs;

		private void Update()
		{
		}

		private void ProcessAxisInput()
		{
		}

		private void AttemptUp()
		{
		}

		private void AttemptDown()
		{
		}

		private void AttemptLeft()
		{
		}

		private void AttemptRight()
		{
		}
	}
}
