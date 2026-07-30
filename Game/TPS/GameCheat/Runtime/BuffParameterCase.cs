// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.BuffParameterCase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace TPS.GameCheat.Runtime;

public class BuffParameterCase : ICommandParameter
{
  public int buffID;
  public IBuffTarget target;

  public BuffParameterCase(IBuffTarget target, int buffID)
  {
    this.target = target;
    this.buffID = buffID;
  }

  public string Parameter => $" {this.target.GetBeUnit().UID.ToString()} {this.buffID.ToString()}";
}
