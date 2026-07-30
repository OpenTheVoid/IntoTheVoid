// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.InteractiveTypePredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class InteractiveTypePredit : IBeUnitPredict
{
  public InteractorType InteractiveType;

  protected override bool _invoke(BeUnit unit)
  {
    return unit is InteractiveUnit interactiveUnit && interactiveUnit.InteractionSht != null && interactiveUnit.InteractionSht.InteractorType != InteractorType.Null && this.InteractiveType == interactiveUnit.InteractionSht.InteractorType;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    InteractiveTypePredit interactiveTypePredit = ReferencePool.Acquire<InteractiveTypePredit>();
    interactiveTypePredit.m_Reverse = this.m_Reverse;
    interactiveTypePredit.InteractiveType = this.InteractiveType;
    return (IBeUnitPredict) interactiveTypePredit;
  }
}
