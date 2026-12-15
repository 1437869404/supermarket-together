using System.Collections.Generic;
using MyBox;
using UnityEngine;
using __Project__.Scripts.Data;
using __Project__.Scripts.WallPaintSystem;

namespace __Project__.Scripts.Managers
{
	public class CategorySignManager : Singleton<CategorySignManager>
	{
		private List<CategorySign> m_CategorySigns;

		private List<CategorySignData> m_CategorySignDatas;

		private CategorySign m_CurrentCategorySign;

		public List<ColorData> categorySignBackgroundColorDataList;

		public List<ColorData> categorySignTextColorDataList;

		[Header("Sounds")]
		[SerializeField]
		private AudioSource m_NameChangedSound;

		public List<CategorySignData> Data
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public CategorySign currentCategorySign
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Start()
		{
		}

		private void SetupCategorySigns()
		{
		}

		private void LoadCategorySigns()
		{
		}

		public void AddCategorySign(CategorySign categorySign)
		{
		}

		public void RemoveCategorySign(CategorySign categorySign)
		{
		}

		public void ChangeSignName(string signName, bool isFinalChoice)
		{
		}

		public void AutoTextSize(string signName)
		{
		}

		internal void ChangeIcon(Vector2Int index, bool isFinalChoice)
		{
		}

		public void ChangeSignTextColor(int index)
		{
		}

		public void ChangeSignTextColor(int index, bool isFinalized)
		{
		}

		public void ChangeSignBackgroundColor(int index)
		{
		}

		public void ChangeSignBackgroundColor(int index, bool isFinalized)
		{
		}

		public Material GetCurrentMaterial(bool isBackground)
		{
			return null;
		}

		private void SwitchBackgroundMaterialData(MeshRenderer categorySignRenderer, Material material, int materialIndex)
		{
		}

		public ColorData GetColorDataFromList(int colorIndex, bool isBackground)
		{
			return default;
		}

		public void PlayShopNameSound()
		{
		}
	}
}
