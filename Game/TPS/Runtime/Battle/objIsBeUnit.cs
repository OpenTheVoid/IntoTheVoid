// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.objIsBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class objIsBeUnit : IGameObjectPredict
{
  public SharedPBeUnit beUnit;

  public override void SafeSetReferenceID(int uid) => this.beUnit?.SafeSetReferenceID(uid);

  public override IGameObjectPredict Copy()
  {
    objIsBeUnit objIsBeUnit = ReferencePool.Acquire<objIsBeUnit>();
    objIsBeUnit.m_Reverse = this.m_Reverse;
    objIsBeUnit.beUnit = this.beUnit?.Copy();
    return (IGameObjectPredict) objIsBeUnit;
  }

  protected override bool _invoke(GameObject obj)
  {
    if (this.beUnit == null)
      return false;
    HurtBox component = obj.GetComponent<HurtBox>();
    if ((bool) (Object) component)
    {
      BeObject ownerBeObject = component.TryGetOwnerBeObject();
      if ((ownerBeObject != null ? (ownerBeObject.beUnit.Invalid() ? 1 : 0) : 1) == 0 && this.beUnit.Value == component.TryGetOwnerBeObject()?.beUnit)
        return true;
    }
    return false;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.beUnit;
    if (beUnit == null)
      return;
    ((IReference) beUnit).Release();
  }
}
