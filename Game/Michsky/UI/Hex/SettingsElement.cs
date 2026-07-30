// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SettingsElement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
public class SettingsElement : 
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
  private CanvasGroup highlightCG;
  public bool isInteractable = true;
  public bool useSounds = true;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  public bool useUINavigation;
  public Navigation.Mode navigationMode = Navigation.Mode.Automatic;
  public GameObject selectOnUp;
  public GameObject selectOnDown;
  public GameObject selectOnLeft;
  public GameObject selectOnRight;
  public bool wrapAround;
  public UnityEvent onClick = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  private Button targetButton;

  private void Start()
  {
    if ((Object) ControllerManager.instance != (Object) null)
      ControllerManager.instance.settingsElements.Add(this);
    if ((Object) UIManagerAudio.instance == (Object) null)
      this.useSounds = false;
    if ((Object) this.highlightCG == (Object) null)
    {
      this.highlightCG = new GameObject().AddComponent<CanvasGroup>();
      this.highlightCG.gameObject.AddComponent<RectTransform>();
      this.highlightCG.transform.SetParent(this.transform);
      this.highlightCG.gameObject.name = "Highlight";
    }
    if (!((Object) this.GetComponent<Image>() == (Object) null))
      return;
    Image image = this.gameObject.AddComponent<Image>();
    image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    image.raycastTarget = true;
  }

  private void OnEnable()
  {
    if ((Object) this.highlightCG != (Object) null)
      this.highlightCG.alpha = 0.0f;
    if (Application.isPlaying && this.useUINavigation)
    {
      this.AddUINavigation();
    }
    else
    {
      if (!Application.isPlaying || this.useUINavigation || !((Object) this.targetButton == (Object) null))
        return;
      this.targetButton = !((Object) this.gameObject.GetComponent<Button>() == (Object) null) ? this.GetComponent<Button>() : this.gameObject.AddComponent<Button>();
      this.targetButton.transition = Selectable.Transition.None;
    }
  }

  public void Interactable(bool value)
  {
    this.isInteractable = value;
    if (!this.gameObject.activeInHierarchy)
      return;
    this.StartCoroutine("SetNormal");
  }

  public void AddUINavigation()
  {
    if ((Object) this.targetButton == (Object) null)
    {
      this.targetButton = !((Object) this.gameObject.GetComponent<Button>() == (Object) null) ? this.GetComponent<Button>() : this.gameObject.AddComponent<Button>();
      this.targetButton.transition = Selectable.Transition.None;
    }
    if (this.targetButton.navigation.mode == this.navigationMode)
      return;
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
    if (!((Object) this.targetButton != (Object) null))
      return;
    this.targetButton.navigation = new Navigation()
    {
      mode = Navigation.Mode.None
    };
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.isInteractable || eventData.button != PointerEventData.InputButton.Left)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    this.onClick.Invoke();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.onHover.Invoke();
    this.StartCoroutine("SetHighlight");
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.onLeave.Invoke();
    this.StartCoroutine("SetNormal");
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.onHover.Invoke();
    this.StartCoroutine("SetHighlight");
  }

  public void OnDeselect(BaseEventData eventData)
  {
    if (!this.isInteractable || (Object) this.highlightCG == (Object) null)
      return;
    this.onLeave.Invoke();
    this.StartCoroutine("SetNormal");
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    this.onClick.Invoke();
  }

  private IEnumerator SetNormal()
  {
    SettingsElement settingsElement = this;
    settingsElement.StopCoroutine("SetHighlight");
    while ((double) settingsElement.highlightCG.alpha > 0.0099999997764825821)
    {
      settingsElement.highlightCG.alpha -= Time.unscaledDeltaTime * settingsElement.fadingMultiplier;
      yield return (object) null;
    }
    settingsElement.highlightCG.alpha = 0.0f;
  }

  private IEnumerator SetHighlight()
  {
    SettingsElement settingsElement = this;
    settingsElement.StopCoroutine("SetNormal");
    while ((double) settingsElement.highlightCG.alpha < 0.99000000953674316)
    {
      settingsElement.highlightCG.alpha += Time.unscaledDeltaTime * settingsElement.fadingMultiplier;
      yield return (object) null;
    }
    settingsElement.highlightCG.alpha = 1f;
  }

  private IEnumerator InitUINavigation(Navigation nav)
  {
    yield return (object) new WaitForSecondsRealtime(0.1f);
    if ((Object) this.selectOnUp != (Object) null)
      nav.selectOnUp = this.selectOnUp.GetComponent<Selectable>();
    if ((Object) this.selectOnDown != (Object) null)
      nav.selectOnDown = this.selectOnDown.GetComponent<Selectable>();
    if ((Object) this.selectOnLeft != (Object) null)
      nav.selectOnLeft = this.selectOnLeft.GetComponent<Selectable>();
    if ((Object) this.selectOnRight != (Object) null)
      nav.selectOnRight = this.selectOnRight.GetComponent<Selectable>();
    this.targetButton.navigation = nav;
  }
}
