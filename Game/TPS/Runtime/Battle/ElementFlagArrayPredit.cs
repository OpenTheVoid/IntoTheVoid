// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ElementFlagArrayPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class ElementFlagArrayPredit : IBeUnitPredict
{
  public ElementFlag emyFlag;

  protected override bool _invoke(BeUnit unit)
  {
    if (this.emyFlag == ElementFlag.Null || !(unit is CharacterUnit characterUnit) || characterUnit.characterSht == null || !(characterUnit.Attr is CharacterAttr attr) || attr.elFlagArray.Length == 0)
      return false;
    foreach (ElementFlag elFlag in attr.elFlagArray)
    {
      if (elFlag == this.emyFlag)
        return true;
    }
    return false;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    ElementFlagArrayPredit elementFlagArrayPredit = ReferencePool.Acquire<ElementFlagArrayPredit>();
    elementFlagArrayPredit.m_Reverse = this.m_Reverse;
    elementFlagArrayPredit.emyFlag = this.emyFlag;
    return (IBeUnitPredict) elementFlagArrayPredit;
  }
}
