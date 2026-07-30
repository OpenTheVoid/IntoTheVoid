// Decompiled with JetBrains decompiler
// Type: EpicToonFX.ETFXPitchRandomizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EpicToonFX;

public class ETFXPitchRandomizer : MonoBehaviour
{
  public float randomPercent = 10f;

  private void Start()
  {
    this.transform.GetComponent<AudioSource>().pitch *= 1f + Random.Range((float) (-(double) this.randomPercent / 100.0), this.randomPercent / 100f);
  }
}
