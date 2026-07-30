// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.DefaultCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Guirao.UltimateTextDamage;

public class DefaultCanvas : UITextDamageCanvasBase
{
  public override void InitCanvas(Transform parent)
  {
    this.Canvas = parent.Find(nameof (DefaultCanvas)).GetComponent<Canvas>();
    this.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
    this.Canvas.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
  }
}
