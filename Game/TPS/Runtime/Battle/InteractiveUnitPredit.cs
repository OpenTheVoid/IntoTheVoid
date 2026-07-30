// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.InteractiveUnitPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class InteractiveUnitPredit : IBeUnitPredict
{
  protected override bool _invoke(BeUnit unit) => unit is InteractiveUnit;

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    InteractiveUnitPredit interactiveUnitPredit = ReferencePool.Acquire<InteractiveUnitPredit>();
    interactiveUnitPredit.m_Reverse = this.m_Reverse;
    return (IBeUnitPredict) interactiveUnitPredit;
  }
}
