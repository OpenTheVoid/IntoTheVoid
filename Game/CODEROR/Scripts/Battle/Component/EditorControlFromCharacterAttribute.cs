// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromCharacterAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromCharacterAttribute : EditorControlFromCharacter<float>
{
  public AttributeType AttributeType;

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
