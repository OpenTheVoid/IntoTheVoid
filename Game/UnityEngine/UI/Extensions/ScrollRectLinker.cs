// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollRectLinker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("UI/Extensions/ScrollRectLinker")]
public class ScrollRectLinker : MonoBehaviour
{
  public bool clamp = true;
  [SerializeField]
  private ScrollRect controllingScrollRect;
  private ScrollRect scrollRect;

  private void Awake()
  {
    this.scrollRect = this.GetComponent<ScrollRect>();
    if (!((Object) this.controllingScrollRect != (Object) null))
      return;
    this.controllingScrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.MirrorPos));
  }

  private void MirrorPos(Vector2 scrollPos)
  {
    if (this.clamp)
      this.scrollRect.normalizedPosition = new Vector2(Mathf.Clamp01(scrollPos.x), Mathf.Clamp01(scrollPos.y));
    else
      this.scrollRect.normalizedPosition = scrollPos;
  }
}
