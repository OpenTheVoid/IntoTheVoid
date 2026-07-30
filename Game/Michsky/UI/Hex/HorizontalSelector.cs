// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HorizontalSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
public class HorizontalSelector : MonoBehaviour
{
  public TextMeshProUGUI label;
  [SerializeField]
  private TextMeshProUGUI labelHelper;
  public Image labelIcon;
  [SerializeField]
  private Image labelIconHelper;
  public Transform indicatorParent;
  public GameObject indicatorObject;
  [SerializeField]
  private Animator selectorAnimator;
  [SerializeField]
  private HorizontalLayoutGroup contentLayout;
  [SerializeField]
  private HorizontalLayoutGroup contentLayoutHelper;
  private string newItemTitle;
  public bool saveSelected;
  public string saveKey = "Horizontal Selector";
  public bool enableIndicator = true;
  public bool enableIcon;
  public bool invokeOnAwake = true;
  public bool invertAnimation;
  public bool loopSelection;
  public bool useLocalization = true;
  [Range(0.25f, 2.5f)]
  public float iconScale = 1f;
  [Range(1f, 50f)]
  public int contentSpacing = 15;
  public int defaultIndex;
  [HideInInspector]
  public int index;
  public List<HorizontalSelector.Item> items = new List<HorizontalSelector.Item>();
  public HorizontalSelector.HorizontalSelectorEvent onValueChanged = new HorizontalSelector.HorizontalSelectorEvent();
  private LocalizedObject localizedObject;
  private float cachedStateLength;

  private void Awake()
  {
    if ((UnityEngine.Object) this.selectorAnimator == (UnityEngine.Object) null)
      this.selectorAnimator = this.gameObject.GetComponent<Animator>();
    if ((UnityEngine.Object) this.label == (UnityEngine.Object) null || (UnityEngine.Object) this.labelHelper == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "<b>[Horizontal Selector]</b> Cannot initalize the object due to missing resources.", (UnityEngine.Object) this);
    }
    else
    {
      this.InitializeSelector();
      this.UpdateContentLayout();
      if (this.invokeOnAwake)
      {
        this.items[this.index].onItemSelect.Invoke();
        this.onValueChanged.Invoke(this.index);
      }
      this.cachedStateLength = HexUIInternalTools.GetAnimatorClipLength(this.selectorAnimator, "HorizontalSelector_Next");
    }
  }

  private void OnEnable()
  {
    if (this.gameObject.activeInHierarchy)
      this.StartCoroutine("DisableAnimator");
    if (!this.useLocalization || string.IsNullOrEmpty(this.items[this.index].localizationKey) || !this.localizedObject.CheckLocalizationStatus())
      return;
    this.label.text = this.localizedObject.GetKeyOutput(this.items[this.index].localizationKey);
  }

  public void InitializeSelector()
  {
    if (this.items.Count == 0)
      return;
    if (this.saveSelected)
    {
      if (PlayerPrefs.HasKey("HorizontalSelector_" + this.saveKey))
        this.defaultIndex = PlayerPrefs.GetInt("HorizontalSelector_" + this.saveKey);
      else
        PlayerPrefs.SetInt("HorizontalSelector_" + this.saveKey, this.defaultIndex);
    }
    this.label.text = this.items[this.defaultIndex].itemTitle;
    this.labelHelper.text = this.label.text;
    if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
    {
      this.labelIcon.sprite = this.items[this.defaultIndex].itemIcon;
      this.labelIconHelper.sprite = this.labelIcon.sprite;
    }
    else if (!this.enableIcon)
    {
      if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null)
        this.labelIcon.gameObject.SetActive(false);
      if ((UnityEngine.Object) this.labelIconHelper != (UnityEngine.Object) null)
        this.labelIconHelper.gameObject.SetActive(false);
    }
    this.index = this.defaultIndex;
    if (this.enableIndicator)
      this.UpdateIndicators();
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.indicatorParent.gameObject);
    if (!this.useLocalization)
      return;
    this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
    if ((UnityEngine.Object) this.localizedObject == (UnityEngine.Object) null || !this.localizedObject.CheckLocalizationStatus())
    {
      this.useLocalization = false;
    }
    else
    {
      if (!this.useLocalization)
        return;
      this.localizedObject.onLanguageChanged.AddListener((UnityAction<string>) (_param1 => this.UpdateUI()));
    }
  }

  public void PreviousItem()
  {
    if (this.items.Count == 0)
      return;
    this.StopCoroutine("DisableAnimator");
    this.selectorAnimator.enabled = true;
    if (!this.loopSelection)
    {
      if (this.index != 0)
      {
        this.labelHelper.text = this.label.text;
        if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
          this.labelIconHelper.sprite = this.labelIcon.sprite;
        if (this.index == 0)
          this.index = this.items.Count - 1;
        else
          --this.index;
        if (this.useLocalization && !string.IsNullOrEmpty(this.items[this.index].localizationKey))
          this.label.text = this.localizedObject.GetKeyOutput(this.items[this.index].localizationKey);
        else
          this.label.text = this.items[this.index].itemTitle;
        if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
          this.labelIcon.sprite = this.items[this.index].itemIcon;
        this.items[this.index].onItemSelect.Invoke();
        this.onValueChanged.Invoke(this.index);
        this.selectorAnimator.Play((string) null);
        this.selectorAnimator.StopPlayback();
        if (this.invertAnimation)
          this.selectorAnimator.Play("Next");
        else
          this.selectorAnimator.Play("Prev");
      }
    }
    else
    {
      this.labelHelper.text = this.label.text;
      if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
        this.labelIconHelper.sprite = this.labelIcon.sprite;
      if (this.index == 0)
        this.index = this.items.Count - 1;
      else
        --this.index;
      if (this.useLocalization && !string.IsNullOrEmpty(this.items[this.index].localizationKey))
        this.label.text = this.localizedObject.GetKeyOutput(this.items[this.index].localizationKey);
      else
        this.label.text = this.items[this.index].itemTitle;
      if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
        this.labelIcon.sprite = this.items[this.index].itemIcon;
      this.items[this.index].onItemSelect.Invoke();
      this.onValueChanged.Invoke(this.index);
      this.selectorAnimator.Play((string) null);
      this.selectorAnimator.StopPlayback();
      if (this.invertAnimation)
        this.selectorAnimator.Play("Next");
      else
        this.selectorAnimator.Play("Prev");
    }
    if (this.saveSelected)
      PlayerPrefs.SetInt("HorizontalSelector_" + this.saveKey, this.index);
    if (this.enableIndicator)
    {
      for (int index = 0; index < this.items.Count; ++index)
      {
        GameObject gameObject = this.indicatorParent.GetChild(index).gameObject;
        Transform transform1 = gameObject.transform.Find("On");
        Transform transform2 = gameObject.transform.Find("Off");
        if (index == this.index)
        {
          transform1.gameObject.SetActive(true);
          transform2.gameObject.SetActive(false);
        }
        else
        {
          transform1.gameObject.SetActive(false);
          transform2.gameObject.SetActive(true);
        }
      }
    }
    if (!this.gameObject.activeInHierarchy)
      return;
    this.StartCoroutine("DisableAnimator");
  }

  public void NextItem()
  {
    if (this.items.Count == 0)
      return;
    this.StopCoroutine("DisableAnimator");
    this.selectorAnimator.enabled = true;
    if (!this.loopSelection)
    {
      if (this.index != this.items.Count - 1)
      {
        this.labelHelper.text = this.label.text;
        if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
          this.labelIconHelper.sprite = this.labelIcon.sprite;
        if (this.index + 1 >= this.items.Count)
          this.index = 0;
        else
          ++this.index;
        if (this.useLocalization && !string.IsNullOrEmpty(this.items[this.index].localizationKey))
          this.label.text = this.localizedObject.GetKeyOutput(this.items[this.index].localizationKey);
        else
          this.label.text = this.items[this.index].itemTitle;
        if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
          this.labelIcon.sprite = this.items[this.index].itemIcon;
        this.items[this.index].onItemSelect.Invoke();
        this.onValueChanged.Invoke(this.index);
        this.selectorAnimator.Play((string) null);
        this.selectorAnimator.StopPlayback();
        if (this.invertAnimation)
          this.selectorAnimator.Play("Prev");
        else
          this.selectorAnimator.Play("Next");
      }
    }
    else
    {
      this.labelHelper.text = this.label.text;
      if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
        this.labelIconHelper.sprite = this.labelIcon.sprite;
      if (this.index + 1 >= this.items.Count)
        this.index = 0;
      else
        ++this.index;
      if (this.useLocalization && !string.IsNullOrEmpty(this.items[this.index].localizationKey))
        this.label.text = this.localizedObject.GetKeyOutput(this.items[this.index].localizationKey);
      else
        this.label.text = this.items[this.index].itemTitle;
      if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
        this.labelIcon.sprite = this.items[this.index].itemIcon;
      this.items[this.index].onItemSelect.Invoke();
      this.onValueChanged.Invoke(this.index);
      this.selectorAnimator.Play((string) null);
      this.selectorAnimator.StopPlayback();
      if (this.invertAnimation)
        this.selectorAnimator.Play("Prev");
      else
        this.selectorAnimator.Play("Next");
    }
    if (this.saveSelected)
      PlayerPrefs.SetInt("HorizontalSelector_" + this.saveKey, this.index);
    if (this.enableIndicator)
    {
      for (int index = 0; index < this.items.Count; ++index)
      {
        GameObject gameObject = this.indicatorParent.GetChild(index).gameObject;
        Transform transform1 = gameObject.transform.Find("On");
        Transform transform2 = gameObject.transform.Find("Off");
        if (index == this.index)
        {
          transform1.gameObject.SetActive(true);
          transform2.gameObject.SetActive(false);
        }
        else
        {
          transform1.gameObject.SetActive(false);
          transform2.gameObject.SetActive(true);
        }
      }
    }
    if (!this.gameObject.activeInHierarchy)
      return;
    this.StartCoroutine("DisableAnimator");
  }

  public void UpdateUI()
  {
    this.selectorAnimator.enabled = true;
    if (this.useLocalization && !string.IsNullOrEmpty(this.items[this.index].localizationKey))
      this.label.text = this.localizedObject.GetKeyOutput(this.items[this.index].localizationKey);
    else
      this.label.text = this.items[this.index].itemTitle;
    if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null && this.enableIcon)
      this.labelIcon.sprite = this.items[this.index].itemIcon;
    this.UpdateContentLayout();
    this.UpdateIndicators();
    if (!this.gameObject.activeInHierarchy)
      return;
    this.StartCoroutine("DisableAnimator");
  }

  public void UpdateIndicators()
  {
    if (!this.enableIndicator)
      return;
    foreach (Component component in this.indicatorParent)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
    for (int index = 0; index < this.items.Count; ++index)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.indicatorObject, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      gameObject.transform.SetParent(this.indicatorParent, false);
      gameObject.name = this.items[index].itemTitle;
      Transform transform1 = gameObject.transform.Find("On");
      Transform transform2 = gameObject.transform.Find("Off");
      if (index == this.index)
      {
        transform1.gameObject.SetActive(true);
        transform2.gameObject.SetActive(false);
      }
      else
      {
        transform1.gameObject.SetActive(false);
        transform2.gameObject.SetActive(true);
      }
    }
  }

  public void UpdateContentLayout()
  {
    if ((UnityEngine.Object) this.contentLayout != (UnityEngine.Object) null)
      this.contentLayout.spacing = (float) this.contentSpacing;
    if ((UnityEngine.Object) this.contentLayoutHelper != (UnityEngine.Object) null)
      this.contentLayoutHelper.spacing = (float) this.contentSpacing;
    if ((UnityEngine.Object) this.labelIcon != (UnityEngine.Object) null)
    {
      this.labelIcon.transform.localScale = new Vector3(this.iconScale, this.iconScale, this.iconScale);
      this.labelIconHelper.transform.localScale = new Vector3(this.iconScale, this.iconScale, this.iconScale);
    }
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.label.transform.parent.GetComponent<RectTransform>());
  }

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSeconds(this.cachedStateLength + 0.1f);
    this.selectorAnimator.enabled = false;
  }

  public void CreateNewItem(string title)
  {
    HorizontalSelector.Item obj = new HorizontalSelector.Item();
    this.newItemTitle = title;
    obj.itemTitle = this.newItemTitle;
    this.items.Add(obj);
  }

  public void RemoveItem(string itemTitle)
  {
    this.items.Remove(this.items.Find((Predicate<HorizontalSelector.Item>) (x => x.itemTitle == itemTitle)));
    this.InitializeSelector();
  }

  public void AddNewItem() => this.items.Add(new HorizontalSelector.Item());

  [Serializable]
  public class Item
  {
    public string itemTitle = "Item Title";
    public string localizationKey;
    public Sprite itemIcon;
    public UnityEvent onItemSelect = new UnityEvent();
  }

  [Serializable]
  public class HorizontalSelectorEvent : UnityEvent<int>
  {
  }
}
