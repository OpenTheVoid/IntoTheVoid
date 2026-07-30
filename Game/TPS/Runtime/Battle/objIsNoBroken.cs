// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.objIsNoBroken
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class objIsNoBroken : IGameObjectPredict
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    objIsNoBroken objIsNoBroken = ReferencePool.Acquire<objIsNoBroken>();
    objIsNoBroken.m_Reverse = this.m_Reverse;
    return (IGameObjectPredict) objIsNoBroken;
  }

  protected override bool _invoke(GameObject obj)
  {
    HurtBox component = obj.GetComponent<HurtBox>();
    if ((Object) component == (Object) null || component.AttachPointUnit == null)
      return false;
    AttachPointType? attachPointType = component.AttachPointUnit.attachPointSht?.AttachPointType;
    if (attachPointType.HasValue)
    {
      switch (attachPointType ?? default)
      {
        case AttachPointType.Independent:
        case AttachPointType.Limb:
        case AttachPointType.TriesLimit:
          return !component.AttachPointUnit.IsBroken;
      }
    }
    return false;
  }

  public override void Clear()
  {
  }
}
