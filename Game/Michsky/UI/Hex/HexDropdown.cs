// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HexDropdown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class HexDropdown : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler
{
  public GameObject triggerObject;
  public TextMeshProUGUI headerText;
  public Image headerImage;
  public Transform itemParent;
  [SerializeField]
  private GameObject itemPreset;
  public Scrollbar scrollbar;
  public VerticalLayoutGroup itemList;
  [SerializeField]
  private CanvasGroup highlightCG;
  public CanvasGroup contentCG;
  [SerializeField]
  private CanvasGroup listCG;
  [SerializeField]
  private RectTransform listRect;
  public bool isInteractable = true;
  public bool enableIcon = true;
  public bool enableTrigger = true;
  public bool enableScrollbar = true;
  [SerializeField]
  private bool startAtBottom;
  [SerializeField]
  private bool useGamepadInput;
  public bool setHighPriority = true;
  public bool updateOnEnable = true;
  public bool outOnPointerExit;
  public bool invokeOnEnable;
  public bool initOnEnable = true;
  public bool useSounds = true;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  [Range(1f, 50f)]
  public int itemPaddingTop = 8;
  [Range(1f, 50f)]
  public int itemPaddingBottom = 8;
  [Range(1f, 50f)]
  public int itemPaddingLeft = 8;
  [Range(1f, 50f)]
  public int itemPaddingRight = 25;
  [Range(1f, 50f)]
  public int itemSpacing = 8;
  public int selectedItemIndex;
  public bool useUINavigation;
  public Navigation.Mode navigationMode = Navigation.Mode.Automatic;
  public GameObject selectOnUp;
  public GameObject selectOnDown;
  public GameObject selectOnLeft;
  public GameObject selectOnRight;
  public bool wrapAround;
  public HexDropdown.PanelDirection panelDirection;
  [Range(25f, 1000f)]
  public float panelSize = 200f;
  [Range(0.5f, 10f)]
  public float curveSpeed = 2f;
  public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public bool saveSelected;
  public string saveKey = "My Dropdown";
  [SerializeField]
  public List<HexDropdown.Item> items = new List<HexDropdown.Item>();
  public HexDropdown.DropdownEvent onValueChanged;
  [HideInInspector]
  public bool isOn;
  [HideInInspector]
  public int index;
  [HideInInspector]
  public int siblingIndex;
  private EventTrigger triggerEvent;
  private Button targetButton;

  private void Awake()
  {
    if (this.initOnEnable)
      this.Initialize();
    if (this.useUINavigation)
      this.AddUINavigation();
    if (this.enableTrigger && (UnityEngine.Object) this.triggerObject != (UnityEngine.Object) null)
    {
      this.triggerEvent = this.triggerObject.AddComponent<EventTrigger>();
      EventTrigger.Entry entry = new EventTrigger.Entry();
      entry.eventID = EventTriggerType.PointerClick;
      entry.callback.AddListener((UnityAction<BaseEventData>) (eventData => this.Animate()));
      this.triggerEvent.GetComponent<EventTrigger>().triggers.Add(entry);
    }
    if ((UnityEngine.Object) this.highlightCG == (UnityEngine.Object) null)
    {
      this.highlightCG = new GameObject().AddComponent<CanvasGroup>();
      this.highlightCG.gameObject.AddComponent<RectTransform>();
      this.highlightCG.transform.SetParent(this.transform);
      this.highlightCG.gameObject.name = "Highlight";
    }
    if ((UnityEngine.Object) this.gameObject.GetComponent<Image>() == (UnityEngine.Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    if (!this.setHighPriority)
      return;
    if ((UnityEngine.Object) this.contentCG == (UnityEngine.Object) null)
      this.contentCG = this.transform.Find("Content/Item List").GetComponent<CanvasGroup>();
    this.contentCG.alpha = 1f;
    Canvas canvas = this.contentCG.gameObject.AddComponent<Canvas>();
    canvas.overrideSorting = true;
    canvas.sortingOrder = 30000;
    this.contentCG.gameObject.AddComponent<GraphicRaycaster>();
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) this.listCG == (UnityEngine.Object) null)
      this.listCG = this.gameObject.GetComponentInChildren<CanvasGroup>();
    if ((UnityEngine.Object) this.listRect == (UnityEngine.Object) null)
      this.listRect = this.listCG.GetComponent<RectTransform>();
    if (this.updateOnEnable && this.index < this.items.Count)
      this.SetDropdownIndex(this.selectedItemIndex);
    if ((UnityEngine.Object) this.contentCG != (UnityEngine.Object) null)
      this.contentCG.alpha = 1f;
    if ((UnityEngine.Object) UIManagerAudio.instance == (UnityEngine.Object) null)
      this.useSounds = false;
    this.listCG.alpha = 0.0f;
    this.listCG.interactable = false;
    this.listCG.blocksRaycasts = false;
    this.listRect.sizeDelta = new Vector2(this.listRect.sizeDelta.x, 0.0f);
    this.isOn = false;
  }

  private void Update()
  {
    if (!this.useGamepadInput || !this.isOn || this.items.Count <= 0 || !((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null) || !((UnityEngine.Object) EventSystem.current.currentSelectedGameObject.transform.parent != (UnityEngine.Object) this.itemParent))
      return;
    if (!this.startAtBottom)
      ControllerManager.instance.SelectUIObject(this.itemParent.GetChild(0).gameObject);
    else
      ControllerManager.instance.SelectUIObject(this.itemParent.GetChild(this.items.Count - 1).gameObject);
  }

  public void Initialize()
  {
    if (this.items.Count == 0)
      return;
    if (!this.enableScrollbar && (UnityEngine.Object) this.scrollbar != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.scrollbar);
    if ((UnityEngine.Object) this.itemList == (UnityEngine.Object) null)
      this.itemList = this.itemParent.GetComponent<VerticalLayoutGroup>();
    this.UpdateItemLayout();
    this.index = 0;
    foreach (Component component in this.itemParent)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
    for (int index = 0; index < this.items.Count; ++index)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      gameObject.transform.SetParent(this.itemParent, false);
      gameObject.name = this.items[index].itemName;
      ButtonManager goBtn = gameObject.GetComponent<ButtonManager>();
      goBtn.buttonText = this.items[index].itemName;
      goBtn.bypassUpdateOnEnable = true;
      this.items[index].itemButton = goBtn;
      if (this.items[index].isInvisible)
      {
        gameObject.SetActive(false);
      }
      else
      {
        LocalizedObject loc = goBtn.GetComponent<LocalizedObject>();
        if (string.IsNullOrEmpty(this.items[index].localizationKey) && (UnityEngine.Object) loc != (UnityEngine.Object) null)
          UnityEngine.Object.Destroy((UnityEngine.Object) loc);
        else if (!string.IsNullOrEmpty(this.items[index].localizationKey) && (UnityEngine.Object) loc != (UnityEngine.Object) null)
        {
          loc.localizationKey = this.items[index].localizationKey;
          loc.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
          {
            goBtn.buttonText = loc.GetKeyOutput(loc.localizationKey);
            goBtn.UpdateUI();
          }));
          loc.InitializeItem();
          loc.UpdateItem();
        }
        if ((UnityEngine.Object) this.items[index].itemIcon == (UnityEngine.Object) null)
        {
          goBtn.enableIcon = false;
        }
        else
        {
          goBtn.enableIcon = true;
          goBtn.buttonIcon = this.items[index].itemIcon;
        }
        goBtn.UpdateUI();
        this.items[index].itemIndex = index;
        HexDropdown.Item mainItem = this.items[index];
        goBtn.onClick.AddListener(new UnityAction(this.Animate));
        goBtn.onClick.AddListener(new UnityAction(this.items[this.index = mainItem.itemIndex].onItemSelection.Invoke));
        goBtn.onClick.AddListener((UnityAction) (() =>
        {
          this.SetDropdownIndex(this.index = mainItem.itemIndex);
          this.onValueChanged.Invoke(this.index = mainItem.itemIndex);
          if (!this.saveSelected)
            return;
          PlayerPrefs.SetInt("Dropdown_" + this.saveKey, mainItem.itemIndex);
        }));
      }
    }
    if ((UnityEngine.Object) this.headerImage != (UnityEngine.Object) null && !this.enableIcon)
      this.headerImage.gameObject.SetActive(false);
    else if ((UnityEngine.Object) this.headerImage != (UnityEngine.Object) null)
      this.headerImage.sprite = this.items[this.selectedItemIndex].itemIcon;
    if ((UnityEngine.Object) this.headerText != (UnityEngine.Object) null)
      this.headerText.text = this.items[this.selectedItemIndex].itemName;
    if (this.saveSelected)
    {
      if (this.invokeOnEnable)
        this.items[PlayerPrefs.GetInt("Dropdown_" + this.saveKey)].onItemSelection.Invoke();
      else
        this.SetDropdownIndex(PlayerPrefs.GetInt("Dropdown_" + this.saveKey));
    }
    else
    {
      if (!this.invokeOnEnable)
        return;
      this.items[this.selectedItemIndex].onItemSelection.Invoke();
    }
  }

  public void SetDropdownIndex(int itemIndex)
  {
    this.selectedItemIndex = itemIndex;
    if ((UnityEngine.Object) this.headerText != (UnityEngine.Object) null)
      this.headerText.text = this.items[itemIndex].itemButton.buttonText;
    if (this.items[itemIndex].isInvisible)
      return;
    if ((UnityEngine.Object) this.headerImage != (UnityEngine.Object) null && this.enableIcon && this.items[itemIndex].itemButton.enableIcon)
    {
      this.headerImage.gameObject.SetActive(true);
      this.headerImage.sprite = this.items[itemIndex].itemButton.buttonIcon;
    }
    else
    {
      if (!((UnityEngine.Object) this.headerImage != (UnityEngine.Object) null) || !this.enableIcon || this.items[itemIndex].itemButton.enableIcon)
        return;
      this.headerImage.gameObject.SetActive(false);
    }
  }

  public void Animate()
  {
    if (!this.isOn)
    {
      if (this.enableScrollbar && (UnityEngine.Object) this.scrollbar != (UnityEngine.Object) null && this.startAtBottom)
        this.scrollbar.value = 0.0f;
      this.isOn = true;
      this.listCG.blocksRaycasts = true;
      this.listCG.interactable = true;
      this.listCG.gameObject.SetActive(true);
      this.StopCoroutine("StartMinimize");
      this.StopCoroutine("StartExpand");
      this.StartCoroutine("StartExpand");
    }
    else if (this.isOn)
    {
      this.isOn = false;
      this.listCG.blocksRaycasts = false;
      this.listCG.interactable = false;
      this.StopCoroutine("StartMinimize");
      this.StopCoroutine("StartExpand");
      this.StartCoroutine("StartMinimize");
    }
    if (this.enableTrigger && (UnityEngine.Object) this.triggerObject != (UnityEngine.Object) null && !this.isOn)
      this.triggerObject.SetActive(false);
    else if (this.enableTrigger && (UnityEngine.Object) this.triggerObject != (UnityEngine.Object) null && this.isOn)
      this.triggerObject.SetActive(true);
    if (!this.enableTrigger || !this.outOnPointerExit || !((UnityEngine.Object) this.triggerObject != (UnityEngine.Object) null))
      return;
    this.triggerObject.SetActive(false);
  }

  public void AddUINavigation()
  {
    if ((UnityEngine.Object) this.targetButton == (UnityEngine.Object) null)
    {
      this.targetButton = this.gameObject.AddComponent<Button>();
      this.targetButton.transition = Selectable.Transition.None;
    }
    Navigation navigation = new Navigation();
    navigation.mode = this.navigationMode;
    if (this.navigationMode == Navigation.Mode.Vertical || this.navigationMode == Navigation.Mode.Horizontal)
      navigation.wrapAround = this.wrapAround;
    else if (this.navigationMode == Navigation.Mode.Explicit)
    {
      this.StartCoroutine("InitUINavigation", (object) navigation);
      return;
    }
    this.targetButton.navigation = navigation;
  }

  public void DisableUINavigation()
  {
    if (!((UnityEngine.Object) this.targetButton != (UnityEngine.Object) null))
      return;
    this.targetButton.navigation = new Navigation()
    {
      mode = Navigation.Mode.None
    };
  }

  public void Interactable(bool value)
  {
    this.isInteractable = value;
    if (!this.gameObject.activeInHierarchy)
      return;
    this.StartCoroutine("SetNormal");
  }

  public void CreateNewItem(string title, Sprite icon, bool notify)
  {
    this.items.Add(new HexDropdown.Item()
    {
      itemName = title,
      itemIcon = icon
    });
    if (!notify)
      return;
    this.Initialize();
  }

  public void CreateNewItem(string title, bool notify)
  {
    this.items.Add(new HexDropdown.Item()
    {
      itemName = title
    });
    if (!notify)
      return;
    this.Initialize();
  }

  public void CreateNewItem(string title)
  {
    this.items.Add(new HexDropdown.Item()
    {
      itemName = title
    });
    this.Initialize();
  }

  public void RemoveItem(string itemTitle, bool notify)
  {
    this.items.Remove(this.items.Find((Predicate<HexDropdown.Item>) (x => x.itemName == itemTitle)));
    if (!notify)
      return;
    this.Initialize();
  }

  public void RemoveItem(string itemTitle)
  {
    this.items.Remove(this.items.Find((Predicate<HexDropdown.Item>) (x => x.itemName == itemTitle)));
    this.Initialize();
  }

  public void UpdateItemLayout()
  {
    if ((UnityEngine.Object) this.itemList == (UnityEngine.Object) null)
      return;
    this.itemList.spacing = (float) this.itemSpacing;
    this.itemList.padding.top = this.itemPaddingTop;
    this.itemList.padding.bottom = this.itemPaddingBottom;
    this.itemList.padding.left = this.itemPaddingLeft;
    this.itemList.padding.right = this.itemPaddingRight;
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    this.Animate();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.StartCoroutine("SetHighlight");
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.outOnPointerExit && this.isOn)
      this.Animate();
    this.StartCoroutine("SetNormal");
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.StartCoroutine("SetHighlight");
  }

  public void OnDeselect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetNormal");
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    if (!((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) this.gameObject))
      return;
    this.StartCoroutine("SetNormal");
  }

  private IEnumerator StartExpand()
  {
    float elapsedTime = 0.0f;
    Vector2 startPos = this.listRect.sizeDelta;
    Vector2 endPos = new Vector2(this.listRect.sizeDelta.x, this.panelSize);
    while ((double) this.listRect.sizeDelta.y <= (double) this.panelSize - 0.10000000149011612)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.listCG.alpha += Time.unscaledDeltaTime * (this.curveSpeed * 2f);
      this.listRect.sizeDelta = Vector2.Lerp(startPos, endPos, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed));
      yield return (object) null;
    }
    this.listCG.alpha = 1f;
    this.listRect.sizeDelta = endPos;
  }

  private IEnumerator StartMinimize()
  {
    float elapsedTime = 0.0f;
    Vector2 startPos = this.listRect.sizeDelta;
    Vector2 endPos = new Vector2(this.listRect.sizeDelta.x, 0.0f);
    while ((double) this.listRect.sizeDelta.y >= 0.10000000149011612)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.listCG.alpha -= Time.unscaledDeltaTime * (this.curveSpeed * 2f);
      this.listRect.sizeDelta = Vector2.Lerp(startPos, endPos, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed));
      yield return (object) null;
    }
    this.listCG.alpha = 0.0f;
    this.listRect.sizeDelta = endPos;
    this.listCG.gameObject.SetActive(false);
  }

  private IEnumerator SetNormal()
  {
    HexDropdown hexDropdown = this;
    hexDropdown.StopCoroutine("SetHighlight");
    while ((double) hexDropdown.highlightCG.alpha > 0.0099999997764825821)
    {
      hexDropdown.highlightCG.alpha -= Time.unscaledDeltaTime * hexDropdown.fadingMultiplier;
      yield return (object) null;
    }
    hexDropdown.highlightCG.alpha = 0.0f;
  }

  private IEnumerator SetHighlight()
  {
    HexDropdown hexDropdown = this;
    hexDropdown.StopCoroutine("SetNormal");
    while ((double) hexDropdown.highlightCG.alpha < 0.99000000953674316)
    {
      hexDropdown.highlightCG.alpha += Time.unscaledDeltaTime * hexDropdown.fadingMultiplier;
      yield return (object) null;
    }
    hexDropdown.highlightCG.alpha = 1f;
  }

  [Serializable]
  public class DropdownEvent : UnityEvent<int>
  {
  }

  public enum PanelDirection
  {
    Bottom,
    Top,
  }

  [Serializable]
  public class Item
  {
    public string itemName = "Dropdown Item";
    public string localizationKey;
    public Sprite itemIcon;
    [HideInInspector]
    public int itemIndex;
    [HideInInspector]
    public bool isInvisible;
    [HideInInspector]
    public ButtonManager itemButton;
    public UnityEvent onItemSelection = new UnityEvent();
  }
}
