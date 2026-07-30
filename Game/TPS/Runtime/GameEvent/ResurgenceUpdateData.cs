// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.ResurgenceUpdateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.GameEvent;

public struct ResurgenceUpdateData : IResurgenceData
{
  public int LockHp { get; set; }

  public float ResurgenceTimer { get; set; }

  public int IntervalCount { get; set; }

  public ResurgenceState State { get; set; }

  public float ResurgenceHp
  {
    get => this.Shared_ResurgenceHp.Value;
    set => this.Shared_ResurgenceHp.Value = value;
  }

  public SharedPFloat Shared_ResurgenceHp { get; set; }
}
