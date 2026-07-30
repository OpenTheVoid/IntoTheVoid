// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.FeedNotification
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Animator))]
public class FeedNotification : MonoBehaviour
{
  public Sprite icon;
  [TextArea]
  public string notificationText = "Quest text here";
  public string localizationKey;
  [SerializeField]
  private Animator itemAnimator;
  [SerializeField]
  private Image iconObj;
  [SerializeField]
  private TextMeshProUGUI textObj;
  public bool useLocalization = true;
  [SerializeField]
  private bool updateOnAnimate = true;
  [Range(0.0f, 10f)]
  public float minimizeAfter = 3f;
  public FeedNotification.DefaultState defaultState;
  public FeedNotification.AfterMinimize afterMinimize;
  public UnityEvent onDestroy;
  private bool isOn;
  private LocalizedObject localizedObject;

  private void Start()
  {
    if ((Object) this.itemAnimator == (Object) null)
      this.itemAnimator = this.GetComponent<Animator>();
    if (this.useLocalization)
    {
      this.localizedObject = this.textObj.GetComponent<LocalizedObject>();
      if ((Object) this.localizedObject == (Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
      else if ((Object) this.localizedObject != (Object) null && !string.IsNullOrEmpty(this.localizationKey))
      {
        this.notificationText = this.localizedObject.GetKeyOutput(this.localizationKey);
        this.localizedObject.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
        {
          this.notificationText = this.localizedObject.GetKeyOutput(this.localizationKey);
          this.UpdateUI();
        }));
      }
    }
    if (this.defaultState == FeedNotification.DefaultState.Minimized)
      this.gameObject.SetActive(false);
    else if (this.defaultState == FeedNotification.DefaultState.Expanded)
      this.ExpandNotification();
    this.UpdateUI();
  }

  public void UpdateUI()
  {
    this.iconObj.sprite = this.icon;
    this.textObj.text = this.notificationText;
  }

  public void AnimateNotification() => this.ExpandNotification();

  public void ExpandNotification()
  {
    if (this.isOn)
    {
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
      if ((double) this.minimizeAfter == 0.0)
        return;
      this.StopCoroutine("MinimizeItem");
      this.StartCoroutine("MinimizeItem");
    }
    else
    {
      this.isOn = true;
      this.gameObject.SetActive(true);
      this.itemAnimator.enabled = true;
      this.itemAnimator.Play("In");
      if (this.updateOnAnimate)
        this.UpdateUI();
      if ((double) this.minimizeAfter != 0.0)
      {
        this.StopCoroutine("MinimizeItem");
        this.StartCoroutine("MinimizeItem");
      }
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableAnimator");
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
    }
  }

  public void MinimizeNotification()
  {
    if (!this.isOn)
      return;
    this.StopCoroutine("DisableAnimator");
    this.itemAnimator.enabled = true;
    this.itemAnimator.Play("Out");
    this.StopCoroutine("DisableItem");
    this.StartCoroutine("DisableItem");
  }

  public void DestroyNotification()
  {
    this.onDestroy.Invoke();
    Object.Destroy((Object) this.gameObject);
  }

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSeconds(ReachInternalTools.GetAnimatorClipLength(this.itemAnimator, "FeedNotification_In"));
    this.itemAnimator.enabled = false;
  }

  private IEnumerator DisableItem()
  {
    FeedNotification feedNotification = this;
    yield return (object) new WaitForSeconds(ReachInternalTools.GetAnimatorClipLength(feedNotification.itemAnimator, "FeedNotification_Out"));
    feedNotification.isOn = false;
    if (feedNotification.afterMinimize == FeedNotification.AfterMinimize.Disable)
      feedNotification.gameObject.SetActive(false);
    else if (feedNotification.afterMinimize == FeedNotification.AfterMinimize.Destroy)
      feedNotification.DestroyNotification();
  }

  private IEnumerator MinimizeItem()
  {
    yield return (object) new WaitForSeconds(this.minimizeAfter);
    this.MinimizeNotification();
  }

  public enum DefaultState
  {
    Minimized,
    Expanded,
  }

  public enum AfterMinimize
  {
    Disable,
    Destroy,
  }
}
