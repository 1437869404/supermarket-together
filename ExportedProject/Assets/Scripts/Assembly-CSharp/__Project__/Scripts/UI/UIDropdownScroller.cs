using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using __Project__.Scripts.ControllerInputModule;

namespace __Project__.Scripts.UI
{
	public class UIDropdownScroller : GamepadUIHandler, ISelectHandler, IEventSystemHandler
	{
		private ScrollRect m_scrollRect;

		private float m_scrollPosition;

		private int m_horizontalLimit;

		private bool m_isInitialized;

		private int m_initializeTryCount;

		private bool m_isGamepad;

		[SerializeField]
		private bool m_isHorizontal;

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void CheckGamepad(bool isGamepad)
		{
		}

		public void Initialize()
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		public virtual void Select()
		{
		}
	}
}
