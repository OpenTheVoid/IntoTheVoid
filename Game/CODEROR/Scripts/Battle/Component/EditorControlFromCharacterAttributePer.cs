// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromCharacterAttributePer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromCharacterAttributePer : EditorControlFromCharacter<float>
{
  public AttributeType AttributeType;
  public bool Reverse;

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
    double num1 = relatedMaxAttr == AttributeType.Null ? 100.0 : (double) this._characterUnit.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
    float num2 = Mathf.Min((float) (attrValue / num1), 1f);
    value = this.Reverse ? 1f - num2 : num2;
    return true;
  }
}
