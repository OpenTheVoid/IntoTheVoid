// Decompiled with JetBrains decompiler
// Type: MagicalFX.FX_EmissionScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MagicalFX;

public class FX_EmissionScale : MonoBehaviour
{
  private Vector3 position;
  public Transform parentObj;
  public float emissionRate = 1f;
  public bool scaleX = true;
  public bool scaleY = true;
  public bool scaleZ = true;

  private void LateUpdate()
  {
    float num1 = this.scaleX ? this.parentObj.transform.localScale.x : 1f;
    float num2 = this.scaleY ? this.parentObj.transform.localScale.y : 1f;
    float num3 = this.scaleZ ? this.parentObj.transform.localScale.z : 1f;
    ParticleSystem.EmissionModule emission = this.GetComponent<ParticleSystem>().emission;
    (emission).enabled = true;
    (emission).rateOverTime = (this.emissionRate * num1 * num2 * num3);
  }
}
