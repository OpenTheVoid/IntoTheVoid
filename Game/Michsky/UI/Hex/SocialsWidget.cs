// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SocialsWidget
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

public class SocialsWidget : MonoBehaviour
{
  public List<SocialsWidget.Item> socials = new List<SocialsWidget.Item>();
  private List<ButtonManager> buttons = new List<ButtonManager>();
  [SerializeField]
  private GameObject itemPreset;
  [SerializeField]
  private Transform itemParent;
  [SerializeField]
  private GameObject buttonPreset;
  [SerializeField]
  private Transform buttonParent;
  [SerializeField]
  private Image background;
  public bool allowTransition = true;
  public bool useLocalization = true;
  [Range(1f, 30f)]
  public float timer = 4f;
  [Range(0.1f, 3f)]
  public float tintSpeed = 0.5f;
  [SerializeField]
  private AnimationCurve tintCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [SerializeField]
  private SocialsWidget.UpdateMode updateMode;
  private int currentSliderIndex;
  private float timerCount;
  private bool isInitialized;
  private bool updateTimer;
  private bool isTransitionInProgress;
  private Animator currentItemObject;
  private LocalizedObject localizedObject;
  private Image raycastImg;

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.InitializeItems();
    else
      this.StartCoroutine(this.InitCurrentItem());
  }

  private void Update()
  {
    if (!this.isInitialized || !this.updateTimer || !this.allowTransition)
      return;
    if (this.updateMode == SocialsWidget.UpdateMode.UnscaledTime)
      this.timerCount += Time.unscaledDeltaTime;
    else
      this.timerCount += Time.deltaTime;
    if ((double) this.timerCount <= (double) this.timer)
      return;
    this.SetSocialByTimer();
    this.timerCount = 0.0f;
  }

  public void InitializeItems()
  {
    if (this.useLocalization)
    {
      this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) this.localizedObject == (UnityEngine.Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
    }
    foreach (Component component in this.itemParent)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
    foreach (Component component in this.buttonParent)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
    for (int index = 0; index < this.socials.Count; ++index)
    {
      int tempIndex = index;
      GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(this.itemPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      gameObject1.transform.SetParent(this.itemParent, false);
      gameObject1.gameObject.name = this.socials[index].socialID;
      gameObject1.SetActive(false);
      TextMeshProUGUI itemDescription = gameObject1.transform.GetComponentInChildren<TextMeshProUGUI>();
      if (!this.useLocalization || string.IsNullOrEmpty(this.socials[index].descriptionKey))
      {
        itemDescription.text = this.socials[index].description;
      }
      else
      {
        LocalizedObject tempLoc = itemDescription.GetComponent<LocalizedObject>();
        if ((UnityEngine.Object) tempLoc != (UnityEngine.Object) null)
        {
          tempLoc.tableIndex = this.localizedObject.tableIndex;
          tempLoc.localizationKey = this.socials[index].descriptionKey;
          tempLoc.onLanguageChanged.AddListener((UnityAction<string>) (_param1 => itemDescription.text = tempLoc.GetKeyOutput(tempLoc.localizationKey)));
          tempLoc.InitializeItem();
          tempLoc.UpdateItem();
        }
      }
      GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.buttonPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      gameObject2.transform.SetParent(this.buttonParent, false);
      gameObject2.gameObject.name = this.socials[index].socialID;
      ButtonManager btn = gameObject2.GetComponent<ButtonManager>();
      this.buttons.Add(btn);
      btn.SetIcon(this.socials[index].icon);
      btn.onClick.AddListener((UnityAction) (() =>
      {
        this.socials[tempIndex].onClick.Invoke();
        if (string.IsNullOrEmpty(this.socials[tempIndex].link))
          return;
        Application.OpenURL(this.socials[tempIndex].link);
      }));
      btn.onHover.AddListener((UnityAction) (() =>
      {
        foreach (ButtonManager button in this.buttons)
        {
          if (!((UnityEngine.Object) button == (UnityEngine.Object) btn))
          {
            button.Interactable(false);
            button.UpdateState();
            this.StopCoroutine("SetSocialByHover");
            this.StartCoroutine("SetSocialByHover", (object) tempIndex);
          }
        }
      }));
      btn.onLeave.AddListener((UnityAction) (() =>
      {
        this.updateTimer = true;
        foreach (ButtonManager button in this.buttons)
        {
          if ((UnityEngine.Object) button == (UnityEngine.Object) btn)
          {
            button.StartCoroutine("SetHighlight");
          }
          else
          {
            button.Interactable(true);
            button.UpdateState();
          }
        }
      }));
    }
    this.StartCoroutine(this.InitCurrentItem());
    this.isInitialized = true;
    if (!((UnityEngine.Object) this.raycastImg == (UnityEngine.Object) null))
      return;
    this.raycastImg = this.gameObject.AddComponent<Image>();
    this.raycastImg.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
  }

  public void SetSocialByTimer()
  {
    if (this.socials.Count <= 1 || !((UnityEngine.Object) this.currentItemObject != (UnityEngine.Object) null))
      return;
    this.currentItemObject.enabled = true;
    this.currentItemObject.Play("Out");
    this.buttons[this.currentSliderIndex].UpdateState();
    if (this.currentSliderIndex == this.socials.Count - 1)
      this.currentSliderIndex = 0;
    else
      ++this.currentSliderIndex;
    this.currentItemObject = this.itemParent.GetChild(this.currentSliderIndex).GetComponent<Animator>();
    this.currentItemObject.gameObject.SetActive(true);
    this.currentItemObject.enabled = true;
    this.currentItemObject.Play("In");
    this.buttons[this.currentSliderIndex].StartCoroutine("SetHighlight");
    this.StopCoroutine("DisableItemAnimators");
    this.StartCoroutine("DisableItemAnimators");
    if (!((UnityEngine.Object) this.background != (UnityEngine.Object) null))
      return;
    this.StopCoroutine("DoBackgroundColorLerp");
    this.StartCoroutine("DoBackgroundColorLerp");
  }

  public void AllowTransition(bool canSwitch) => this.allowTransition = canSwitch;

  private IEnumerator InitCurrentItem()
  {
    SocialsWidget socialsWidget = this;
    if (socialsWidget.updateMode == SocialsWidget.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(0.02f);
    else
      yield return (object) new WaitForSeconds(0.02f);
    socialsWidget.currentItemObject = socialsWidget.itemParent.GetChild(socialsWidget.currentSliderIndex).GetComponent<Animator>();
    socialsWidget.currentItemObject.gameObject.SetActive(true);
    socialsWidget.currentItemObject.enabled = true;
    socialsWidget.currentItemObject.Play("In");
    socialsWidget.buttons[socialsWidget.currentSliderIndex].StartCoroutine("SetHighlight");
    socialsWidget.StopCoroutine("DisableItemAnimators");
    socialsWidget.StartCoroutine("DisableItemAnimators");
    if ((UnityEngine.Object) socialsWidget.background != (UnityEngine.Object) null)
    {
      socialsWidget.StopCoroutine("DoBackgroundColorLerp");
      socialsWidget.StartCoroutine("DoBackgroundColorLerp");
    }
    socialsWidget.timerCount = 0.0f;
    socialsWidget.updateTimer = true;
  }

  private IEnumerator SetSocialByHover(int index)
  {
    SocialsWidget socialsWidget = this;
    socialsWidget.updateTimer = false;
    socialsWidget.timerCount = 0.0f;
    if (socialsWidget.currentSliderIndex != index)
    {
      if (socialsWidget.isTransitionInProgress)
      {
        if (socialsWidget.updateMode == SocialsWidget.UpdateMode.UnscaledTime)
          yield return (object) new WaitForSecondsRealtime(0.15f);
        else
          yield return (object) new WaitForSeconds(0.15f);
        socialsWidget.isTransitionInProgress = false;
      }
      socialsWidget.isTransitionInProgress = true;
      socialsWidget.currentItemObject.enabled = true;
      socialsWidget.currentItemObject.Play("Out");
      socialsWidget.currentSliderIndex = index;
      socialsWidget.currentItemObject = socialsWidget.itemParent.GetChild(socialsWidget.currentSliderIndex).GetComponent<Animator>();
      socialsWidget.currentItemObject.gameObject.SetActive(true);
      socialsWidget.currentItemObject.enabled = true;
      socialsWidget.currentItemObject.Play("In");
      socialsWidget.StopCoroutine("DisableItemAnimators");
      socialsWidget.StartCoroutine("DisableItemAnimators");
      if ((UnityEngine.Object) socialsWidget.background != (UnityEngine.Object) null)
      {
        socialsWidget.StopCoroutine("DoBackgroundColorLerp");
        socialsWidget.StartCoroutine("DoBackgroundColorLerp");
      }
    }
  }

  private IEnumerator DoBackgroundColorLerp()
  {
    float elapsedTime = 0.0f;
    while (this.background.color != this.socials[this.currentSliderIndex].backgroundTint)
    {
      if (this.updateMode == SocialsWidget.UpdateMode.UnscaledTime)
        elapsedTime += Time.unscaledDeltaTime;
      else
        elapsedTime += Time.deltaTime;
      this.background.color = Color.Lerp(this.background.color, this.socials[this.currentSliderIndex].backgroundTint, this.tintCurve.Evaluate(elapsedTime * this.tintSpeed));
      yield return (object) null;
    }
    this.background.color = this.socials[this.currentSliderIndex].backgroundTint;
  }

  private IEnumerator DisableItemAnimators()
  {
    if (this.updateMode == SocialsWidget.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(0.6f);
    else
      yield return (object) new WaitForSeconds(0.6f);
    for (int index = 0; index < this.socials.Count; ++index)
    {
      if (index != this.currentSliderIndex)
        this.itemParent.GetChild(index).gameObject.SetActive(false);
      this.itemParent.GetChild(index).GetComponent<Animator>().enabled = false;
    }
  }

  public enum UpdateMode
  {
    DeltaTime,
    UnscaledTime,
  }

  [Serializable]
  public class Item
  {
    public string socialID = "News title";
    public Sprite icon;
    public Color backgroundTint = new Color((float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue);
    [TextArea]
    public string description = "News description";
    public string link;
    public UnityEvent onClick = new UnityEvent();
    [Header("Localization")]
    public string descriptionKey = "DescriptionKey";
  }
}
