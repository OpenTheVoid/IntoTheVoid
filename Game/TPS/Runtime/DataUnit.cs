// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DataUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class DataUnit : BaseUnit
{
  public DamageMult Mult;

  public DataUnit()
  {
    this.Mult = new DamageMult();
    this.Mult.ComMult = 1f;
    this.Mult.SkillMult = 1f;
  }
}
