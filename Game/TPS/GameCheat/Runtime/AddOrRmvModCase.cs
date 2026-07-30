// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.AddOrRmvModCase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.GameCheat.Runtime;

public class AddOrRmvModCase : ICommandParameter
{
  public int modID;
  public int modLv;

  public AddOrRmvModCase(int modID, int modLv)
  {
    this.modID = modID;
    this.modLv = modLv;
  }

  public string Parameter => $" {this.modID.ToString()} {this.modLv.ToString()}";
}
