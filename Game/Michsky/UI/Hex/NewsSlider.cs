// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.NewsSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using TPS.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

#nullable disable
namespace Michsky.UI.Hex;

public class NewsSlider : MonoBehaviour
{
  public List<NewsSlider.Item> items = new List<NewsSlider.Item>();
  private List<Animator> timers = new List<Animator>();
  [SerializeField]
  private GameObject itemPreset;
  [SerializeField]
  private Transform itemParent;
  [SerializeField]
  private GameObject timerPreset;
  [SerializeField]
  private Transform timerParent;
  public bool allowUpdate = true;
  public bool useLocalization = true;
  [Range(1f, 30f)]
  public float sliderTimer = 4f;
  [SerializeField]
  private NewsSlider.UpdateMode updateMode;
  private Animator currentItemObject;
  private Animator currentIndicatorObject;
  private Image currentIndicatorBar;
  private int currentSliderIndex;
  private float sliderTimerBar;
  private bool isInitialized;
  private LocalizedObject localizedObject;
  private Dictionary<int, Button> buttons = new Dictionary<int, Button>();
  public UnityEvent<int> itemClickEvent = new UnityEvent<int>();

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.Initialize();
    else
      this.StartCoroutine(this.PrepareSlider());
  }

  private void Update()
  {
    if (!this.isInitialized || !this.allowUpdate)
      return;
    this.CheckForTimer();
  }

  private void CheckForTimer()
  {
    if ((double) this.sliderTimerBar > (double) this.sliderTimer || !((UnityEngine.Object) this.currentIndicatorBar != (UnityEngine.Object) null))
      return;
    if (this.updateMode == NewsSlider.UpdateMode.UnscaledTime)
      this.sliderTimerBar += Time.unscaledDeltaTime;
    else
      this.sliderTimerBar += Time.deltaTime;
    this.currentIndicatorBar.fillAmount = this.sliderTimerBar / this.sliderTimer;
  }

  private void Initialize()
  {
    if (this.useLocalization)
    {
      this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) this.localizedObject == (UnityEngine.Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
    }
    this.isInitialized = true;
    int childCount = this.itemParent.childCount;
    for (int index = 0; index < this.items.Count; ++index)
    {
      int tempIndex = index;
      GameObject gameObject;
      if (index + 1 <= childCount)
      {
        gameObject = this.itemParent.GetChild(tempIndex).gameObject;
      }
      else
      {
        gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        gameObject.transform.SetParent(this.itemParent, false);
      }
      gameObject.gameObject.name = this.items[index].title;
      TextMeshProUGUI itemDescription = gameObject.transform.Find("Description").GetComponent<TextMeshProUGUI>();
      if (!this.useLocalization || string.IsNullOrEmpty(this.items[index].descriptionKey))
      {
        itemDescription.text = this.items[index].description;
      }
      else
      {
        LocalizedObject tempLoc = itemDescription.GetComponent<LocalizedObject>();
        if ((UnityEngine.Object) tempLoc != (UnityEngine.Object) null)
        {
          tempLoc.tableIndex = this.localizedObject.tableIndex;
          tempLoc.localizationKey = this.items[index].descriptionKey;
          tempLoc.onLanguageChanged.AddListener((UnityAction<string>) (_param1 => itemDescription.text = tempLoc.GetKeyOutput(tempLoc.localizationKey)));
          tempLoc.InitializeItem();
          tempLoc.UpdateItem();
        }
      }
      Image component1 = gameObject.transform.Find("Background").GetComponent<Image>();
      if (this.items[index].backgroundRes > 0)
      {
        int backgroundRes = this.items[index].backgroundRes;
        string path = "";
        if (ResourceSheetMananger.GetPath(backgroundRes, ref path) && !string.IsNullOrEmpty(path))
          Singleton<UIResManager>.instance.SetImgSprite(component1, path, (Action) (() => { }));
        else
          LogManager.LogError($"SetSprite resID={backgroundRes}未找到资源路径");
      }
      else if ((bool) (UnityEngine.Object) this.items[index].background)
        component1.sprite = this.items[index].background;
      Button component2 = gameObject.transform.Find("EventVisualItemButton").GetComponent<Button>();
      if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
        component2.onClick.AddListener((UnityAction) (() =>
        {
          UnityAction onButtonClick = this.items[tempIndex].onButtonClick;
          if (onButtonClick != null)
            onButtonClick();
          this.itemClickEvent?.Invoke(tempIndex);
          InputManager.Dispatch<InputUIOnClickEvent>(new InputUIOnClickEvent());
        }));
      this.SetTimerObj(this.items[tempIndex], tempIndex);
    }
    this.StartCoroutine(this.PrepareSlider());
  }

  private void SetTimerObj(NewsSlider.Item item, int index)
  {
    int childCount = this.timerParent.childCount;
    GameObject timerGO;
    if (index + 1 <= childCount)
    {
      timerGO = this.timerParent.GetChild(index).gameObject;
    }
    else
    {
      timerGO = UnityEngine.Object.Instantiate<GameObject>(this.timerPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      timerGO.transform.SetParent(this.timerParent, false);
    }
    timerGO.gameObject.name = item.title;
    this.timers.Add(timerGO.GetComponent<Animator>());
    Button component = timerGO.transform.Find("Dot").GetComponent<Button>();
    this.buttons[index] = component;
    component.onClick.AddListener((UnityAction) (() =>
    {
      this.StopCoroutine("WaitForSliderTimer");
      this.StopCoroutine("DisableItemAnimators");
      this.currentItemObject.gameObject.SetActive(true);
      this.currentItemObject.enabled = true;
      this.currentIndicatorObject.enabled = true;
      this.currentItemObject.Play("Out");
      this.currentIndicatorObject.Play("Out");
      this.currentSliderIndex = timerGO.transform.GetSiblingIndex();
      this.currentItemObject = this.itemParent.GetChild(this.currentSliderIndex).GetComponent<Animator>();
      this.currentIndicatorBar = this.timers[this.currentSliderIndex].transform.Find("Bar/Filled").GetComponent<Image>();
      this.currentIndicatorObject = this.timers[this.currentSliderIndex];
      this.currentItemObject.gameObject.SetActive(true);
      this.currentItemObject.enabled = true;
      this.currentIndicatorObject.enabled = true;
      this.currentItemObject.Play("In");
      this.currentIndicatorObject.Play("In");
      this.sliderTimerBar = 0.0f;
      this.currentIndicatorBar.fillAmount = this.sliderTimerBar;
      this.StartCoroutine("WaitForSliderTimer");
      this.StartCoroutine("DisableItemAnimators");
    }));
  }

  public void AllowUpdate(bool canUpdate)
  {
    this.allowUpdate = canUpdate;
    if (!this.gameObject.activeInHierarchy)
      return;
    if (!this.allowUpdate)
      this.StopCoroutine("WaitForSliderTimer");
    else
      this.StartCoroutine("WaitForSliderTimer");
  }

  private IEnumerator PrepareSlider()
  {
    NewsSlider newsSlider = this;
    if (newsSlider.updateMode == NewsSlider.UpdateMode.UnscaledTime)
    {
      yield return (object) new WaitForSecondsRealtime(0.02f);
    }
    else
    {
      if (newsSlider.timers.Count == 0)
        yield break;
      yield return (object) new WaitForSeconds(0.02f);
    }
    newsSlider.sliderTimerBar = 0.0f;
    newsSlider.currentItemObject = newsSlider.itemParent.GetChild(newsSlider.currentSliderIndex).GetComponent<Animator>();
    newsSlider.currentIndicatorBar = newsSlider.timers[newsSlider.currentSliderIndex].transform.Find("Bar/Filled").GetComponent<Image>();
    newsSlider.currentIndicatorObject = newsSlider.timers[newsSlider.currentSliderIndex];
    newsSlider.currentItemObject.enabled = true;
    newsSlider.currentIndicatorObject.enabled = true;
    newsSlider.currentItemObject.Play("In");
    newsSlider.currentIndicatorObject.Play("In");
    newsSlider.StopCoroutine("WaitForSliderTimer");
    newsSlider.StopCoroutine("DisableItemAnimators");
    newsSlider.StartCoroutine("WaitForSliderTimer");
    newsSlider.StartCoroutine("DisableItemAnimators");
  }

  private IEnumerator WaitForSliderTimer()
  {
    NewsSlider newsSlider = this;
    if (newsSlider.updateMode == NewsSlider.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(newsSlider.sliderTimer);
    else
      yield return (object) new WaitForSeconds(newsSlider.sliderTimer);
    if (!newsSlider.allowUpdate)
    {
      newsSlider.StartCoroutine(nameof (WaitForSliderTimer));
    }
    else
    {
      newsSlider.currentItemObject.enabled = true;
      newsSlider.currentIndicatorObject.enabled = true;
      newsSlider.currentItemObject.Play("Out");
      newsSlider.currentIndicatorObject.Play("Out");
      if (newsSlider.currentSliderIndex == newsSlider.items.Count - 1)
        newsSlider.currentSliderIndex = 0;
      else
        ++newsSlider.currentSliderIndex;
      newsSlider.sliderTimerBar = 0.0f;
      newsSlider.currentItemObject = newsSlider.itemParent.GetChild(newsSlider.currentSliderIndex).GetComponent<Animator>();
      newsSlider.currentIndicatorBar = newsSlider.timers[newsSlider.currentSliderIndex].transform.Find("Bar/Filled").GetComponent<Image>();
      newsSlider.currentIndicatorBar.fillAmount = newsSlider.sliderTimerBar;
      newsSlider.currentIndicatorObject = newsSlider.timers[newsSlider.currentSliderIndex];
      newsSlider.currentItemObject.gameObject.SetActive(true);
      newsSlider.currentItemObject.enabled = true;
      newsSlider.currentIndicatorObject.enabled = true;
      newsSlider.currentItemObject.Play("In");
      newsSlider.currentIndicatorObject.Play("In");
      newsSlider.StartCoroutine("DisableItemAnimators");
      newsSlider.StartCoroutine(nameof (WaitForSliderTimer));
    }
  }

  private IEnumerator DisableItemAnimators()
  {
    if (this.updateMode == NewsSlider.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(0.6f);
    else
      yield return (object) new WaitForSeconds(0.6f);
    for (int index = 0; index < this.items.Count; ++index)
    {
      if (index != this.currentSliderIndex)
        this.itemParent.GetChild(index).gameObject.SetActive(false);
      this.itemParent.GetChild(index).GetComponent<Animator>().enabled = false;
      this.timers[index].enabled = false;
    }
  }

  [LuaCallCSharp(GenFlag.No)]
  public void CloseItem(int index = -1)
  {
    if (LinqExtensions.IsNullOrEmpty<NewsSlider.Item>((IList<NewsSlider.Item>) this.items))
      return;
    int index1 = index == -1 ? this.items.Count - 1 : index;
    if (index1 < 0 || index1 > this.items.Count - 1)
    {
      LogManager.LogError("Index out of range");
    }
    else
    {
      this.items.RemoveAt(index1);
      if (!this.isInitialized)
        return;
      if (index1 < this.timers.Count)
        this.timers.RemoveAt(index);
      Transform child = this.itemParent.GetChild(index);
      if ((UnityEngine.Object) child == (UnityEngine.Object) null)
      {
        LogManager.LogError($"Child is nul index={index}l");
      }
      else
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) child);
        if (this.timers.Count <= 0)
          return;
        Animator timer = this.timers[0];
        if (!(bool) (UnityEngine.Object) timer)
          return;
        Button component = timer.transform.Find("Dot").GetComponent<Button>();
        if (!(bool) (UnityEngine.Object) component)
          return;
        component.onClick?.Invoke();
      }
    }
  }

  public void ItemClickOpenWindow(int windowID)
  {
    if (!IInputProxyBase.IsActive || !InputUIEventProxy.IsUIActive)
      return;
    GameEntry.Lua.OpenUIWindow(windowID);
  }

  [LuaCallCSharp(GenFlag.No)]
  public void InitItems(List<NewsSlider.Item> newItems)
  {
    this.items.Clear();
    this.items.AddRange((IEnumerable<NewsSlider.Item>) newItems);
    this.Initialize();
  }

  [LuaCallCSharp(GenFlag.No)]
  public void GoPrevious()
  {
    if (this.currentSliderIndex == 0)
      this.currentSliderIndex = this.items.Count - 1;
    else
      --this.currentSliderIndex;
    if (!(bool) (UnityEngine.Object) this.buttons[this.currentSliderIndex])
      return;
    this.buttons[this.currentSliderIndex].onClick?.Invoke();
  }

  [LuaCallCSharp(GenFlag.No)]
  public void GoNext()
  {
    if (this.currentSliderIndex == this.items.Count - 1)
      this.currentSliderIndex = 0;
    else
      ++this.currentSliderIndex;
    if (!(bool) (UnityEngine.Object) this.buttons[this.currentSliderIndex])
      return;
    this.buttons[this.currentSliderIndex].onClick?.Invoke();
  }

  public enum UpdateMode
  {
    DeltaTime,
    UnscaledTime,
  }

  [Serializable]
  public class Item
  {
    public string title = "News title";
    [TextArea]
    public string description = "News description";
    public Sprite background;
    public int backgroundRes = -1;
    public string buttonText = "Show More";
    [CSharpCallLua]
    public UnityAction onButtonClick;
    [Header("Localization")]
    public string titleKey = "TitleKey";
    public string descriptionKey = "DescriptionKey";
    public string buttonTextKey = "ButtonTextKey";
  }
}
