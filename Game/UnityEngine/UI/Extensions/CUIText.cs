// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CUIText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[RequireComponent(typeof (Text))]
[AddComponentMenu("UI/Effects/Extensions/Curly UI Text")]
public class CUIText : CUIGraphic
{
  public override void ReportSet()
  {
    if ((Object) this.uiGraphic == (Object) null)
      this.uiGraphic = (Graphic) this.GetComponent<Text>();
    base.ReportSet();
  }
}
