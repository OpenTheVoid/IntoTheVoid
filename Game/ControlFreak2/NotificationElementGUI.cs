// Decompiled with JetBrains decompiler
// Type: ControlFreak2.NotificationElementGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2;

public class NotificationElementGUI : MonoBehaviour
{
  public Text targetText;
  public Image targetIcon;
  private float duration;
  private float elapsed;

  public void End() => this.gameObject.SetActive(false);

  public void Show(string msg, Sprite icon, RectTransform parent, float duration)
  {
    RectTransform transform = (RectTransform) this.transform;
    transform.SetParent((Transform) parent, false);
    transform.SetSiblingIndex(0);
    this.gameObject.SetActive(true);
    this.duration = duration;
    this.elapsed = 0.0f;
    this.targetText.text = msg;
    if (!((Object) this.targetIcon != (Object) null) || !(this.targetIcon.enabled = (Object) icon != (Object) null))
      return;
    this.targetIcon.sprite = icon;
  }

  public void UpdateNotification(float dt)
  {
    if (!this.IsActive())
      return;
    this.elapsed += dt;
    if ((double) this.elapsed > (double) this.duration)
      this.gameObject.SetActive(false);
    this.OnUpdate();
  }

  public float GetTimeElapsed() => this.elapsed;

  protected virtual void OnUpdate()
  {
    this.transform.localScale = Vector3.one * Mathf.Clamp01((float) ((1.0 - (double) (this.elapsed / this.duration)) * 8.0));
  }

  public bool IsActive() => this.gameObject.activeSelf;

  public static int Compare(NotificationElementGUI a, NotificationElementGUI b)
  {
    if ((Object) a == (Object) null || (Object) b == (Object) null)
      return 0;
    if (a.IsActive() != b.IsActive())
      return !a.IsActive() ? 1 : -1;
    if (!a.IsActive() || (double) a.elapsed == (double) b.elapsed)
      return 0;
    return (double) a.elapsed >= (double) b.elapsed ? 1 : -1;
  }
}
