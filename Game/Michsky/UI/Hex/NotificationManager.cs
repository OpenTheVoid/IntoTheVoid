// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.NotificationManager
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
public class NotificationManager : MonoBehaviour
{
  public Sprite icon;
  [TextArea]
  public string notificationText = "Notification Text";
  public string localizationKey;
  public AudioClip customSFX;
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
  public NotificationManager.DefaultState defaultState;
  public NotificationManager.AfterMinimize afterMinimize;
  public UnityEvent onDestroy = new UnityEvent();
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
    if (this.defaultState == NotificationManager.DefaultState.Minimized)
      this.gameObject.SetActive(false);
    else if (this.defaultState == NotificationManager.DefaultState.Expanded)
      this.ExpandNotification();
    this.UpdateUI();
  }

  public void UpdateUI()
  {
    if ((Object) this.iconObj != (Object) null)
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
    yield return (object) new WaitForSeconds(HexUIInternalTools.GetAnimatorClipLength(this.itemAnimator, "Notification_In"));
    this.itemAnimator.enabled = false;
  }

  private IEnumerator DisableItem()
  {
    NotificationManager notificationManager = this;
    yield return (object) new WaitForSeconds(HexUIInternalTools.GetAnimatorClipLength(notificationManager.itemAnimator, "Notification_Out"));
    notificationManager.isOn = false;
    if (notificationManager.afterMinimize == NotificationManager.AfterMinimize.Disable)
      notificationManager.gameObject.SetActive(false);
    else if (notificationManager.afterMinimize == NotificationManager.AfterMinimize.Destroy)
      notificationManager.DestroyNotification();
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
