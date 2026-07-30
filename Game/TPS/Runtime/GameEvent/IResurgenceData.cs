// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.IResurgenceData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.GameEvent;

public interface IResurgenceData
{
  int LockHp { get; set; }

  float ResurgenceTimer { get; set; }

  int IntervalCount { get; set; }

  float ResurgenceHp { get; set; }

  ResurgenceState State { get; set; }
}
