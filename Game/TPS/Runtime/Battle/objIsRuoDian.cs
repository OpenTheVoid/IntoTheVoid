// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.objIsRuoDian
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class objIsRuoDian : IGameObjectPredict
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    objIsRuoDian objIsRuoDian = ReferencePool.Acquire<objIsRuoDian>();
    objIsRuoDian.m_Reverse = this.m_Reverse;
    return (IGameObjectPredict) objIsRuoDian;
  }

  protected override bool _invoke(GameObject obj)
  {
    HurtBox component = obj.GetComponent<HurtBox>();
    return !((Object) component == (Object) null) && component.AttachPointUnit != null && (double) component.AttachPointUnit.attachPointSht.AttachFix >= 1.5;
  }

  public override void Clear()
  {
  }
}
