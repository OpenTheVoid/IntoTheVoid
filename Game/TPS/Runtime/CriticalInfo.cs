// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CriticalInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public struct CriticalInfo
{
  public int critLevel;
  public float critRate;
  public float critMult;
  public float critMultfix;

  public void AddcritRate(float value) => this.critRate += value;

  public void AddcritMultfix(float value) => this.critMultfix += value;
}
