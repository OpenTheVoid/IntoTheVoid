// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.CreditsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (CanvasGroup))]
public class CreditsManager : MonoBehaviour
{
  [SerializeField]
  private CreditsPreset creditsPreset;
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private Image backgroundImage;
  [SerializeField]
  private VerticalLayoutGroup creditsListParent;
  [SerializeField]
  private Scrollbar scrollHelper;
  [SerializeField]
  private GameObject creditsSectionPreset;
  [SerializeField]
  private GameObject creditsMentionPreset;
  [SerializeField]
  private bool closeAutomatically = true;
  [SerializeField]
  [Range(1f, 15f)]
  private float fadingMultiplier = 4f;
  [SerializeField]
  [Range(0.0f, 10f)]
  private float scrollDelay = 1.25f;
  [Range(0.0f, 0.5f)]
  public float scrollSpeed = 0.05f;
  [Range(1.1f, 15f)]
  public float boostValue = 3f;
  [SerializeField]
  private InputAction boostHotkey;
  public UnityEvent onOpen = new UnityEvent();
  public UnityEvent onClose = new UnityEvent();
  public UnityEvent onCreditsEnd = new UnityEvent();
  private bool isOpen;
  private bool enableScrolling;
  private bool invokedEndEvents;

  private void Awake()
  {
    this.InitCredits();
    this.boostHotkey.Enable();
    this.gameObject.SetActive(false);
    if (!this.closeAutomatically)
      return;
    this.onCreditsEnd.AddListener((UnityAction) (() => this.ClosePanel()));
  }

  private void OnEnable() => this.StartScrolling();

  private void OnDisable()
  {
    this.invokedEndEvents = false;
    this.enableScrolling = false;
  }

  private void Update()
  {
    if (!this.enableScrolling)
      return;
    if (this.boostHotkey.IsInProgress())
      this.scrollHelper.value -= this.scrollSpeed * this.boostValue * Time.deltaTime;
    else
      this.scrollHelper.value -= this.scrollSpeed * Time.deltaTime;
    if ((double) this.scrollHelper.value <= 0.004999999888241291 && !this.invokedEndEvents)
    {
      this.onCreditsEnd.Invoke();
      this.invokedEndEvents = true;
    }
    if ((double) this.scrollHelper.value > 0.0)
      return;
    this.enableScrolling = false;
    this.onCreditsEnd.Invoke();
  }

  private void InitCredits()
  {
    if ((Object) this.creditsPreset == (Object) null)
    {
      Debug.LogWarning((object) "'Credits Preset' is missing.", (Object) this);
    }
    else
    {
      this.backgroundImage.sprite = this.creditsPreset.backgroundSprite;
      foreach (Transform transform in this.creditsListParent.transform)
      {
        if ((Object) transform.GetComponent<CreditsSectionItem>() != (Object) null || (Object) transform.GetComponent<CreditsMentionItem>() != (Object) null)
          Object.Destroy((Object) transform.gameObject);
      }
      for (int index = 0; index < this.creditsPreset.credits.Count; ++index)
      {
        GameObject gameObject = Object.Instantiate<GameObject>(this.creditsSectionPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        gameObject.transform.SetParent(this.creditsListParent.transform, false);
        gameObject.name = this.creditsPreset.credits[index].headerTitle;
        CreditsSectionItem component = gameObject.GetComponent<CreditsSectionItem>();
        component.preset = this.creditsPreset;
        component.SetHeader(this.creditsPreset.credits[index].headerTitle);
        if (this.creditsPreset.credits[index].items.Count < 2)
          component.headerLayout.padding.bottom = 0;
        if (!string.IsNullOrEmpty(this.creditsPreset.credits[index].headerTitleKey))
          component.CheckForLocalization(this.creditsPreset.credits[index].headerTitleKey);
        foreach (string name in this.creditsPreset.credits[index].items)
          component.AddNameToList(name);
        Object.Destroy((Object) component.namePreset);
        component.UpdateLayout();
      }
      for (int index = 0; index < this.creditsPreset.mentions.Count; ++index)
      {
        GameObject gameObject = Object.Instantiate<GameObject>(this.creditsMentionPreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        gameObject.transform.SetParent(this.creditsListParent.transform, false);
        gameObject.name = this.creditsPreset.mentions[index].ID;
        CreditsMentionItem component = gameObject.GetComponent<CreditsMentionItem>();
        component.preset = this.creditsPreset;
        component.UpdateLayout(this.creditsPreset.mentions[index].layoutSpacing, this.creditsPreset.mentions[index].descriptionSpacing);
        if (index == 0)
          component.listLayout.padding.top *= 2;
        component.SetIcon(this.creditsPreset.mentions[index].icon);
        component.SetDescription(this.creditsPreset.mentions[index].description);
        if (!string.IsNullOrEmpty(this.creditsPreset.mentions[index].descriptionKey))
          component.CheckForLocalization(this.creditsPreset.mentions[index].descriptionKey);
      }
      this.creditsListParent.padding.bottom = (int) ((double) Screen.currentResolution.height / 1.2599999904632568);
      this.StartCoroutine("FixListLayout");
    }
  }

  private void StartScrolling()
  {
    if (this.enableScrolling)
      return;
    this.StopCoroutine("StartTimer");
    this.enableScrolling = false;
    this.scrollHelper.value = 1f;
    if ((double) this.scrollDelay != 0.0)
      this.StartCoroutine("StartTimer");
    else
      this.enableScrolling = true;
  }

  public void OpenPanel()
  {
    if (this.isOpen)
      return;
    this.canvasGroup.alpha = 0.0f;
    this.gameObject.SetActive(true);
    this.isOpen = true;
    this.onOpen.Invoke();
    this.StopCoroutine("SetInvisible");
    this.StartCoroutine("SetVisible");
  }

  public void ClosePanel()
  {
    if (!this.isOpen)
      return;
    this.onClose.Invoke();
    this.isOpen = false;
    this.StopCoroutine("SetVisible");
    this.StartCoroutine("SetInvisible");
  }

  public void EnableScrolling(bool state)
  {
    if (!state)
      this.enableScrolling = false;
    else
      this.enableScrolling = true;
  }

  private IEnumerator StartTimer()
  {
    yield return (object) new WaitForSeconds(this.scrollDelay);
    this.enableScrolling = true;
  }

  private IEnumerator FixListLayout()
  {
    yield return (object) new WaitForSecondsRealtime(0.025f);
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.creditsListParent.GetComponent<RectTransform>());
  }

  private IEnumerator SetVisible()
  {
    CreditsManager creditsManager = this;
    creditsManager.StopCoroutine("SetInvisible");
    while ((double) creditsManager.canvasGroup.alpha < 0.99000000953674316)
    {
      creditsManager.canvasGroup.alpha += Time.unscaledDeltaTime * creditsManager.fadingMultiplier;
      yield return (object) null;
    }
    creditsManager.canvasGroup.alpha = 1f;
  }

  private IEnumerator SetInvisible()
  {
    CreditsManager creditsManager = this;
    creditsManager.StopCoroutine("SetVisible");
    while ((double) creditsManager.canvasGroup.alpha > 0.0099999997764825821)
    {
      creditsManager.canvasGroup.alpha -= Time.unscaledDeltaTime * creditsManager.fadingMultiplier;
      yield return (object) null;
    }
    creditsManager.canvasGroup.alpha = 0.0f;
    creditsManager.scrollHelper.value = 1f;
    creditsManager.gameObject.SetActive(false);
  }
}
