// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SliderManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Slider))]
public class SliderManager : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler
{
  public Slider mainSlider;
  [SerializeField]
  private TextMeshProUGUI valueText;
  [SerializeField]
  private CanvasGroup highlightCG;
  public bool saveValue;
  public bool invokeOnEnable = true;
  public string saveKey = "My Slider";
  public bool isInteractable = true;
  public bool usePercent;
  public bool showValue = true;
  public bool showPopupValue = true;
  public bool useRoundValue;
  public bool useSounds = true;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  [SerializeField]
  public SliderManager.SliderEvent onValueChanged = new SliderManager.SliderEvent();

  private void Awake()
  {
    if ((UnityEngine.Object) this.highlightCG == (UnityEngine.Object) null)
    {
      this.highlightCG = new GameObject().AddComponent<CanvasGroup>();
      this.highlightCG.gameObject.AddComponent<RectTransform>();
      this.highlightCG.transform.SetParent(this.transform);
      this.highlightCG.gameObject.name = "Highlight";
    }
    if ((UnityEngine.Object) this.mainSlider == (UnityEngine.Object) null)
      this.mainSlider = this.gameObject.GetComponent<Slider>();
    if ((UnityEngine.Object) this.gameObject.GetComponent<Image>() == (UnityEngine.Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    this.highlightCG.alpha = 0.0f;
    this.highlightCG.gameObject.SetActive(false);
    float num = this.mainSlider.value;
    if (this.saveValue)
    {
      if (PlayerPrefs.HasKey("Slider_" + this.saveKey))
        num = PlayerPrefs.GetFloat("Slider_" + this.saveKey);
      else
        PlayerPrefs.SetFloat("Slider_" + this.saveKey, num);
      this.mainSlider.value = num;
      this.mainSlider.onValueChanged.AddListener((UnityAction<float>) (_param1 => PlayerPrefs.SetFloat("Slider_" + this.saveKey, this.mainSlider.value)));
    }
    this.mainSlider.onValueChanged.AddListener((UnityAction<float>) (_param1 =>
    {
      this.onValueChanged.Invoke(this.mainSlider.value);
      this.UpdateUI();
    }));
    if (this.invokeOnEnable)
      this.onValueChanged.Invoke(this.mainSlider.value);
    this.UpdateUI();
  }

  private void Start()
  {
    if (!((UnityEngine.Object) UIManagerAudio.instance == (UnityEngine.Object) null))
      return;
    this.useSounds = false;
  }

  public void Interactable(bool value)
  {
    this.isInteractable = value;
    this.mainSlider.interactable = this.isInteractable;
  }

  public void AddUINavigation()
  {
    this.mainSlider.navigation = new Navigation()
    {
      mode = Navigation.Mode.Automatic
    };
  }

  public void UpdateUI()
  {
    if ((UnityEngine.Object) this.valueText == (UnityEngine.Object) null)
      return;
    if (this.useRoundValue)
    {
      if (this.usePercent && (UnityEngine.Object) this.valueText != (UnityEngine.Object) null)
      {
        this.valueText.text = Mathf.Round(this.mainSlider.value * 1f).ToString() + "%";
      }
      else
      {
        if (!((UnityEngine.Object) this.valueText != (UnityEngine.Object) null))
          return;
        this.valueText.text = Mathf.Round(this.mainSlider.value * 1f).ToString();
      }
    }
    else if (this.usePercent && (UnityEngine.Object) this.valueText != (UnityEngine.Object) null)
    {
      this.valueText.text = this.mainSlider.value.ToString("F1") + "%";
    }
    else
    {
      if (!((UnityEngine.Object) this.valueText != (UnityEngine.Object) null))
        return;
      this.valueText.text = this.mainSlider.value.ToString("F1");
    }
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetHighlight");
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetNormal");
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetHighlight");
  }

  public void OnDeselect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetNormal");
  }

  private IEnumerator SetNormal()
  {
    SliderManager sliderManager = this;
    sliderManager.StopCoroutine("SetHighlight");
    while ((double) sliderManager.highlightCG.alpha > 0.0099999997764825821)
    {
      sliderManager.highlightCG.alpha -= Time.unscaledDeltaTime * sliderManager.fadingMultiplier;
      yield return (object) null;
    }
    sliderManager.highlightCG.alpha = 0.0f;
    sliderManager.highlightCG.gameObject.SetActive(false);
  }

  private IEnumerator SetHighlight()
  {
    SliderManager sliderManager = this;
    sliderManager.StopCoroutine("SetNormal");
    sliderManager.highlightCG.gameObject.SetActive(true);
    while ((double) sliderManager.highlightCG.alpha < 0.99000000953674316)
    {
      sliderManager.highlightCG.alpha += Time.unscaledDeltaTime * sliderManager.fadingMultiplier;
      yield return (object) null;
    }
    sliderManager.highlightCG.alpha = 1f;
  }

  [Serializable]
  public class SliderEvent : UnityEvent<float>
  {
  }
}
