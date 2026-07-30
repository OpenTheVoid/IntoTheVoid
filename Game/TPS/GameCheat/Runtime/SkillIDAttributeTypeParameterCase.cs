// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.SkillIDAttributeTypeParameterCase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace TPS.GameCheat.Runtime;

public class SkillIDAttributeTypeParameterCase : ICommandParameter
{
  public int SkillID;
  public SkillAttr.AttrType Type;
  public float Value;

  public SkillIDAttributeTypeParameterCase(int skillID, SkillAttr.AttrType type, float value)
  {
    this.SkillID = skillID;
    this.Type = type;
    this.Value = value;
  }

  public string Parameter
  {
    get => $" {this.SkillID.ToString()} {this.Type.ToString()} {this.Value.ToString()}";
  }
}
