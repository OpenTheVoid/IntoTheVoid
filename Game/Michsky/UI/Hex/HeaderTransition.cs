// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HeaderTransition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class HeaderTransition : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private Animator animator;
  [SerializeField]
  private RectTransform fillerParent;
  [SerializeField]
  private Slider filler;
  [SerializeField]
  private RectTransform content;
  [SerializeField]
  private RectTransform contentHelper;
  [SerializeField]
  private TextMeshProUGUI helperText;
  [SerializeField]
  private TextMeshProUGUI contentText;
  [Header("Settings")]
  [SerializeField]
  private HeaderTransition.UpdateMode updateMode = HeaderTransition.UpdateMode.UnscaledTime;
  private float cachedStateLength = 0.5f;

  private void Awake()
  {
    this.cachedStateLength = HexUIInternalTools.GetAnimatorClipLength(this.animator, "PanelHeader_Go") + 0.01f;
  }

  private void OnEnable()
  {
    this.animator.enabled = false;
    this.fillerParent.gameObject.SetActive(false);
    this.contentHelper.gameObject.SetActive(false);
  }

  public void DoTransition(string newText)
  {
    if ((double) this.filler.value < 0.25)
    {
      this.helperText.text = this.contentText.text;
      this.contentText.text = newText;
      this.animator.enabled = true;
      this.animator.Play("Init");
      this.StopCoroutine("SetFillerWidth");
      this.StartCoroutine("SetFillerWidth");
    }
    else if (this.helperText.text.Length < newText.Length)
    {
      this.contentText.text = newText;
      this.StopCoroutine("SetFillerWidtWhilePlaying");
      this.StartCoroutine("SetFillerWidtWhilePlaying");
    }
    else
      this.contentText.text = newText;
  }

  private IEnumerator SetFillerWidth()
  {
    HeaderTransition headerTransition = this;
    headerTransition.StopCoroutine("DisableAnimator");
    headerTransition.StopCoroutine("SetFillerWidtWhilePlaying");
    if (headerTransition.updateMode == HeaderTransition.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(0.01f);
    else
      yield return (object) new WaitForSeconds(0.01f);
    headerTransition.fillerParent.sizeDelta = (double) headerTransition.content.sizeDelta.x <= (double) headerTransition.contentHelper.sizeDelta.x ? new Vector2(headerTransition.contentHelper.sizeDelta.x, headerTransition.fillerParent.sizeDelta.y) : new Vector2(headerTransition.content.sizeDelta.x, headerTransition.fillerParent.sizeDelta.y);
    headerTransition.animator.Play("Go");
    headerTransition.StartCoroutine("DisableAnimator");
  }

  private IEnumerator SetFillerWidtWhilePlaying()
  {
    HeaderTransition headerTransition = this;
    headerTransition.StopCoroutine("DisableAnimator");
    headerTransition.StopCoroutine("SetFillerWidth");
    if (headerTransition.updateMode == HeaderTransition.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(0.01f);
    else
      yield return (object) new WaitForSeconds(0.01f);
    headerTransition.fillerParent.sizeDelta = new Vector2(headerTransition.content.sizeDelta.x, headerTransition.fillerParent.sizeDelta.y);
  }

  private IEnumerator DisableAnimator()
  {
    if (this.updateMode == HeaderTransition.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(this.cachedStateLength);
    else
      yield return (object) new WaitForSeconds(this.cachedStateLength);
    this.animator.enabled = false;
  }

  public enum UpdateMode
  {
    DeltaTime,
    UnscaledTime,
  }
}
