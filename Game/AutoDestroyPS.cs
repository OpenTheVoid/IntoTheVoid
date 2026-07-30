// Decompiled with JetBrains decompiler
// Type: AutoDestroyPS
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class AutoDestroyPS : MonoBehaviour
{
  private float timeLeft;

  private void Awake()
  {
    ParticleSystem.MainModule main = this.GetComponent<ParticleSystem>().main;
    this.timeLeft = (main).startLifetimeMultiplier + (main).duration;
    Object.Destroy((Object) this.gameObject, this.timeLeft);
  }
}
