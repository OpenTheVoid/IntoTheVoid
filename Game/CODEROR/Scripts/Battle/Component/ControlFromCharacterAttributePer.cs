// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFromCharacterAttributePer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class ControlFromCharacterAttributePer : ControlFromCharacter<float>
{
  public AttributeType AttributeType;
  public SharedPBool Reverse;

  public override void SafeSetReferenceID(int uid) => this.Reverse?.SafeSetReferenceID(uid);

  public override ControlFrom<float> Copy()
  {
    ControlFromCharacterAttributePer characterAttributePer = ReferencePool.Acquire<ControlFromCharacterAttributePer>();
    characterAttributePer.AttributeType = this.AttributeType;
    characterAttributePer.Reverse = this.Reverse?.Copy();
    return (ControlFrom<float>) characterAttributePer;
  }

  public override void Clear()
  {
    SharedPBool reverse = this.Reverse;
    if (reverse == null)
      return;
    ((IReference) reverse).Release();
  }

  public override void Init()
  {
  }

  public override bool TryGetValue(out float value)
  {
    value = 0.0f;
    if (this._characterUnit == null)
      return false;
    double attrValue = (double) this._characterUnit.GetAttrValue(this.AttributeType, AttributeStateType.Final, false);
    AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr((int) this.AttributeType);
    float num1 = relatedMaxAttr == AttributeType.Null ? 100f : this._characterUnit.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
    SharedPBool reverse = this.Reverse;
    bool flag = reverse != null && reverse.GetValue();
    double num2 = (double) num1;
    float num3 = Mathf.Max((float) (attrValue / num2), 1f);
    value = flag ? 1f - num3 : num3;
    return true;
  }
}
