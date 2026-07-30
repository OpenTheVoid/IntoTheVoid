// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.AttributeTypeParameterCase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.GameCheat.Runtime;

public class AttributeTypeParameterCase : ICommandParameter
{
  public AttributeType AttributeType;
  public float Value;

  public AttributeTypeParameterCase(AttributeType attributeType, float value)
  {
    this.AttributeType = attributeType;
    this.Value = value;
  }

  public string Parameter => $" {this.AttributeType.ToString()} {this.Value.ToString()}";
}
