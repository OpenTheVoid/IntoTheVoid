// Decompiled with JetBrains decompiler
// Type: RootCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Canvas))]
[RequireComponent(typeof (GraphicRaycaster))]
public class RootCanvas : MonoBehaviour
{
  private Canvas m_Canvas;

  public Canvas canvas
  {
    get
    {
      if ((Object) this.m_Canvas == (Object) null)
        this.m_Canvas = this.GetComponent<Canvas>();
      return this.m_Canvas;
    }
  }
}
