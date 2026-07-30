// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.AddCardParameterCase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.GameCheat.Runtime;

public class AddCardParameterCase : ICommandParameter
{
  public int cardID;
  public int cardLevel;

  public AddCardParameterCase(int cardID, int cardLevel)
  {
    this.cardID = cardID;
    this.cardLevel = cardLevel;
  }

  public string Parameter => $" {this.cardID.ToString()} {this.cardLevel.ToString()}";
}
