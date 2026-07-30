// Decompiled with JetBrains decompiler
// Type: PolygonBtnImg
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class PolygonBtnImg : MonoBehaviour
{
  private void OnEnable()
  {
    this.transform.GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f;
  }
}
