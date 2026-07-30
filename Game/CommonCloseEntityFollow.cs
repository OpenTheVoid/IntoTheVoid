// Decompiled with JetBrains decompiler
// Type: CommonCloseEntityFollow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class CommonCloseEntityFollow : CommonComponentBase
{
  public SharedPInt EntityID;
  public SharedPInt Count;
  public IControlComponent Control;

  public override void OnAwake(int uid)
  {
    this.EntityID?.SafeSetReferenceID(uid);
    this.Count?.SafeSetReferenceID(uid);
    this.Control?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCloseEntityFollow closeEntityFollow = ReferencePool.Acquire<CommonCloseEntityFollow>();
    closeEntityFollow.EntityID = this.EntityID?.Copy();
    closeEntityFollow.Count = this.Count?.Copy();
    closeEntityFollow.Control = this.Control?.Copy();
    return (IComponent) closeEntityFollow;
  }

  public override void Clear()
  {
    SharedPInt entityId = this.EntityID;
    if (entityId != null)
      ((IReference) entityId).Release();
    SharedPInt count = this.Count;
    if (count != null)
      ((IReference) count).Release();
    IControlComponent control = this.Control;
    if (control == null)
      return;
    ((IReference) control).Release();
  }

  public override bool OnEnter()
  {
    if (this.EntityID == null || this.EntityID.Value == 0)
      return false;
    if (this.Count == null || this.Count.Value == 0 || this.Count.Value == -1)
    {
      List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(this.EntityID.Value);
      if (LinqExtensions.IsNullOrEmpty<EntityUnit>((IList<EntityUnit>) unitListByExcelId))
        return false;
      foreach (EntityUnit entityUnit in unitListByExcelId)
      {
        if (entityUnit != null)
          this.Control?.Invoke(entityUnit);
      }
    }
    else
    {
      EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(this.EntityID.Value);
      if (unit == null)
        return false;
      this.Control?.Invoke(unit);
    }
    return true;
  }

  public override bool OnExit() => true;
}
