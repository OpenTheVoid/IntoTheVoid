// Decompiled with JetBrains decompiler
// Type: LookAtEffector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class LookAtEffector : MonoBehaviour
{
  [Range(0.0f, 1f)]
  public float eyesWeight;
  [Range(0.0f, 1f)]
  public float headWeight;
  [Range(0.0f, 1f)]
  public float bodyWeight;
  [Range(0.0f, 1f)]
  public float clampWeight;

  private void Update()
  {
    float weight = (float) (((double) this.eyesWeight + (double) this.headWeight + (double) this.bodyWeight + (double) this.clampWeight) / 4.0);
    this.GetComponent<Renderer>().material.color = SampleUtility.FadeEffectorColorByWeight(Color.magenta, weight);
  }
}
