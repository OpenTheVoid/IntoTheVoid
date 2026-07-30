// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFromCharacterAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class ControlFromCharacterAttribute : ControlFromCharacter<float>
{
  public AttributeType AttributeType;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override ControlFrom<float> Copy()
  {
    ControlFromCharacterAttribute characterAttribute = ReferencePool.Acquire<ControlFromCharacterAttribute>();
    characterAttribute.AttributeType = this.AttributeType;
    return (ControlFrom<float>) characterAttribute;
  }

  public override void Clear()
  {
  }

  public override void Init()
  {
  }

  public override bool TryGetValue(out float value)
  {
    value = 0.0f;
    if (this._characterUnit == null)
      return false;
    value = this._characterUnit.GetAttrValue(this.AttributeType, AttributeStateType.Final, false);
    return true;
  }
}
