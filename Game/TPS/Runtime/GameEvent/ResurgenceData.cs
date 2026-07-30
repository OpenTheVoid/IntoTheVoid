// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.ResurgenceData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.GameEvent;

public struct ResurgenceData : IResurgenceData
{
  public int LockHp { get; set; }

  public float ResurgenceTimer { get; set; }

  public int IntervalCount { get; set; }

  public float ResurgenceHp { get; set; }

  public ResurgenceState State { get; set; }
}
