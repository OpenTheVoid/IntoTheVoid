// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PoseData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class PoseData : IReference
{
  public string PoseCondition;
  public PoseState PoseState;

  public static PoseData Acquire() => ReferencePool.Acquire<PoseData>();

  public void Clear()
  {
    this.PoseState = PoseState.None;
    this.PoseCondition = (string) null;
  }
}
