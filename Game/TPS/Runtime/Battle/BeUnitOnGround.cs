// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BeUnitOnGround
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class BeUnitOnGround : IBeUnitPredict
{
  protected override bool _invoke(BeUnit unit) => unit.beObject.GroundCheck();

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    BeUnitOnGround beUnitOnGround = ReferencePool.Acquire<BeUnitOnGround>();
    beUnitOnGround.m_Reverse = this.m_Reverse;
    return (IBeUnitPredict) beUnitOnGround;
  }
}
