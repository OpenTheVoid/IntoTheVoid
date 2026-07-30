// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SwitchManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class SwitchManager : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler
{
  [SerializeField]
  private Animator switchAnimator;
  [SerializeField]
  private CanvasGroup highlightCG;
  public bool saveValue;
  public string saveKey = "My Switch";
  public bool isOn = true;
  public bool isInteractable = true;
  public bool invokeOnEnable = true;
  public bool useSounds = true;
  public bool useUINavigation;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  [SerializeField]
  public SwitchManager.SwitchEvent onValueChanged = new SwitchManager.SwitchEvent();
  public UnityEvent onEvents;
  public UnityEvent offEvents;
  private bool isInitialized;

  private void Awake()
  {
    if (this.saveValue)
    {
      this.GetSavedData();
    }
    else
    {
      if (this.gameObject.activeInHierarchy)
      {
        this.StopCoroutine("DisableAnimator");
        this.StartCoroutine("DisableAnimator");
      }
      this.switchAnimator.enabled = true;
      if (this.isOn)
        this.switchAnimator.Play("On Instant");
      else
        this.switchAnimator.Play("Off Instant");
    }
    if ((UnityEngine.Object) this.gameObject.GetComponent<Image>() == (UnityEngine.Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    if (this.useUINavigation)
      this.AddUINavigation();
    if ((UnityEngine.Object) this.highlightCG == (UnityEngine.Object) null)
    {
      this.highlightCG = new GameObject().AddComponent<CanvasGroup>();
      this.highlightCG.transform.SetParent(this.transform);
      this.highlightCG.gameObject.name = "Highlighted";
    }
    if (this.invokeOnEnable && this.isOn)
    {
      this.onEvents.Invoke();
      this.onValueChanged.Invoke(this.isOn);
    }
    else if (this.invokeOnEnable && !this.isOn)
    {
      this.offEvents.Invoke();
      this.onValueChanged.Invoke(this.isOn);
    }
    this.isInitialized = true;
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) UIManagerAudio.instance == (UnityEngine.Object) null)
      this.useSounds = false;
    if (!this.isInitialized)
      return;
    this.UpdateUI();
  }

  private void GetSavedData()
  {
    if (this.gameObject.activeInHierarchy)
    {
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
    }
    this.switchAnimator.enabled = true;
    if (PlayerPrefs.GetString("Switch_" + this.saveKey) == "" || !PlayerPrefs.HasKey("Switch_" + this.saveKey))
    {
      if (this.isOn)
      {
        this.switchAnimator.Play("Off");
        PlayerPrefs.SetString("Switch_" + this.saveKey, "true");
      }
      else
      {
        this.switchAnimator.Play("Off");
        PlayerPrefs.SetString("Switch_" + this.saveKey, "false");
      }
    }
    else if (PlayerPrefs.GetString("Switch_" + this.saveKey) == "true")
    {
      this.switchAnimator.Play("Off");
      this.isOn = true;
    }
    else
    {
      if (!(PlayerPrefs.GetString("Switch_" + this.saveKey) == "false"))
        return;
      this.switchAnimator.Play("Off");
      this.isOn = false;
    }
  }

  public void AddUINavigation()
  {
    Button button = this.gameObject.AddComponent<Button>();
    button.transition = Selectable.Transition.None;
    button.navigation = new Navigation()
    {
      mode = Navigation.Mode.Automatic
    };
  }

  public void AnimateSwitch()
  {
    if (this.gameObject.activeInHierarchy)
    {
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
    }
    this.switchAnimator.enabled = true;
    if (this.isOn)
    {
      this.switchAnimator.Play("Off");
      this.isOn = false;
      this.offEvents.Invoke();
      if (this.saveValue)
        PlayerPrefs.SetString("Switch_" + this.saveKey, "false");
    }
    else
    {
      this.switchAnimator.Play("On");
      this.isOn = true;
      this.onEvents.Invoke();
      if (this.saveValue)
        PlayerPrefs.SetString("Switch_" + this.saveKey, "true");
    }
    this.onValueChanged.Invoke(this.isOn);
  }

  public void SetOn()
  {
    if (this.saveValue)
      PlayerPrefs.SetString("Switch_" + this.saveKey, "true");
    if (this.gameObject.activeInHierarchy)
    {
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
    }
    this.switchAnimator.enabled = true;
    this.switchAnimator.Play("On");
    this.isOn = true;
    this.onEvents.Invoke();
    this.onValueChanged.Invoke(true);
  }

  public void SetOff()
  {
    if (this.saveValue)
      PlayerPrefs.SetString("Switch_" + this.saveKey, "false");
    if (this.gameObject.activeInHierarchy)
    {
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
    }
    this.switchAnimator.enabled = true;
    this.switchAnimator.Play("Off");
    this.isOn = false;
    this.offEvents.Invoke();
    this.onValueChanged.Invoke(false);
  }

  public void UpdateUI()
  {
    if (this.gameObject.activeInHierarchy)
    {
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
    }
    this.switchAnimator.enabled = true;
    if (this.isOn && this.switchAnimator.gameObject.activeInHierarchy)
    {
      this.switchAnimator.Play("On Instant");
    }
    else
    {
      if (this.isOn || !this.switchAnimator.gameObject.activeInHierarchy)
        return;
      this.switchAnimator.Play("Off Instant");
    }
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.isInteractable || eventData.button != PointerEventData.InputButton.Left)
      return;
    if (this.useSounds)
      UIManagerAudio.instance.audioSource.PlayOneShot(UIManagerAudio.instance.UIManagerAsset.clickSound);
    this.AnimateSwitch();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      UIManagerAudio.instance.audioSource.PlayOneShot(UIManagerAudio.instance.UIManagerAsset.hoverSound);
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

  public void OnSubmit(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.AnimateSwitch();
    this.StartCoroutine("SetNormal");
  }

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSeconds(0.5f);
    this.switchAnimator.enabled = false;
  }

  private IEnumerator SetNormal()
  {
    SwitchManager switchManager = this;
    switchManager.StopCoroutine("SetHighlight");
    while ((double) switchManager.highlightCG.alpha > 0.0099999997764825821)
    {
      switchManager.highlightCG.alpha -= Time.unscaledDeltaTime * switchManager.fadingMultiplier;
      yield return (object) null;
    }
    switchManager.highlightCG.alpha = 0.0f;
  }

  private IEnumerator SetHighlight()
  {
    SwitchManager switchManager = this;
    switchManager.StopCoroutine("SetNormal");
    while ((double) switchManager.highlightCG.alpha < 0.99000000953674316)
    {
      switchManager.highlightCG.alpha += Time.unscaledDeltaTime * switchManager.fadingMultiplier;
      yield return (object) null;
    }
    switchManager.highlightCG.alpha = 1f;
  }

  [Serializable]
  public class SwitchEvent : UnityEvent<bool>
  {
  }
}
