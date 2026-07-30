// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.CanvasManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Canvas))]
[RequireComponent(typeof (CanvasScaler))]
public class CanvasManager : MonoBehaviour
{
  private CanvasScaler canvasScaler;

  public void SetScale(int scale = 1080)
  {
    if ((Object) this.canvasScaler == (Object) null)
      this.canvasScaler = this.gameObject.GetComponent<CanvasScaler>();
    this.canvasScaler.referenceResolution = new Vector2(this.canvasScaler.referenceResolution.x, (float) scale);
  }
}
