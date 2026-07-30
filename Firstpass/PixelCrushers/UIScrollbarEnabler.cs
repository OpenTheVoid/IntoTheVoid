// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UIScrollbarEnabler
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class UIScrollbarEnabler : MonoBehaviour
{
  [Tooltip("The scroll rect.")]
  [FormerlySerializedAs("container")]
  public ScrollRect scrollRect;
  [Tooltip("The content inside the scroll rect. The scrollbar will be enabled if the content is taller than the scroll rect.")]
  [FormerlySerializedAs("content")]
  public RectTransform scrollContent;
  [Tooltip("The scrollbar to enable or disable.")]
  public Scrollbar scrollbar;
  private bool m_started;
  private bool m_checking;

  private void Start()
  {
    this.m_started = true;
    this.CheckScrollbar();
  }

  public void OnEnable()
  {
    if (!this.m_started)
      return;
    this.CheckScrollbar();
  }

  public void OnDisable() => this.m_checking = false;

  public void CheckScrollbar()
  {
    if (this.m_checking || (Object) this.scrollRect == (Object) null || (Object) this.scrollContent == (Object) null || (Object) this.scrollbar == (Object) null || !this.gameObject.activeInHierarchy || !this.enabled)
      return;
    this.StartCoroutine(this.CheckScrollbarAfterUIUpdate(false, 0.0f));
  }

  public void CheckScrollbarWithResetValue(float value)
  {
    if (this.m_checking || (Object) this.scrollRect == (Object) null || (Object) this.scrollContent == (Object) null || (Object) this.scrollbar == (Object) null || !this.gameObject.activeInHierarchy || !this.enabled)
      return;
    this.StartCoroutine(this.CheckScrollbarAfterUIUpdate(true, value));
  }

  private IEnumerator CheckScrollbarAfterUIUpdate(bool useResetValue, float resetValue)
  {
    this.m_checking = true;
    yield return (object) null;
    this.scrollbar.gameObject.SetActive((double) this.scrollContent.rect.height > (double) this.scrollRect.GetComponent<RectTransform>().rect.height);
    this.m_checking = false;
    yield return (object) null;
    if (useResetValue)
    {
      this.scrollbar.value = resetValue;
      this.scrollRect.verticalNormalizedPosition = resetValue;
    }
  }
}
