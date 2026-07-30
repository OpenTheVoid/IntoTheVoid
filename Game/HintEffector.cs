// Decompiled with JetBrains decompiler
// Type: HintEffector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class HintEffector : MonoBehaviour
{
  [Range(0.0f, 1f)]
  public float weight;

  private void Update()
  {
    this.GetComponent<Renderer>().material.color = SampleUtility.FadeEffectorColorByWeight(Color.magenta, this.weight);
  }
}
