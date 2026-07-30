// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.IntParameterCase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.GameCheat.Runtime;

public class IntParameterCase : ICommandParameter
{
  public int Value;

  public IntParameterCase(int value) => this.Value = value;

  public string Parameter => " " + this.Value.ToString();
}
