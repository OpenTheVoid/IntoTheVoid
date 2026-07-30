// Decompiled with JetBrains decompiler
// Type: EntityAudioTriggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System.Collections;
using TPS.RunTime;
using TPSData;

#nullable disable
public class EntityAudioTriggerComponent : EntityComponentBase
{
  public SharedPInt ResID;
  public int StaticResID;
  public SharedPInt IndexUnitID;
  public SharedPInt Index;

  private static IEnumerable GetAudioID()
  {
    ValueDropdownList<int> audioId = new ValueDropdownList<int>();
    foreach (ResourceSht resourceSht in Singleton<ExcelDataLoader>.instance.GetList<ResourceSht>())
    {
      if (resourceSht.ResourceType == ResourceType.Audio)
        audioId.Add($"{resourceSht.Name}_{resourceSht.ID}", resourceSht.ID);
    }
    return (IEnumerable) audioId;
  }

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.IndexUnitID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityAudioTriggerComponent triggerComponent = ReferencePool.Acquire<EntityAudioTriggerComponent>();
    triggerComponent.ResID = this.ResID?.Copy();
    triggerComponent.StaticResID = this.StaticResID;
    triggerComponent.Index = this.Index?.Copy();
    triggerComponent.IndexUnitID = this.IndexUnitID?.Copy();
    return (IComponent) triggerComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPInt indexUnitId = this.IndexUnitID;
    if (indexUnitId == null)
      return;
    ((IReference) indexUnitId).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt resId = this.ResID;
    this.m_Entity.AudioTriggerID = resId != null ? resId.Value : this.StaticResID;
    if (this.Index != null)
      this.m_Entity.AudioTriggerIndex = this.Index.Value;
    else
      this.m_Entity.AudioTriggerIndex = -1;
    EntityUnit mEntity = this.m_Entity;
    SharedPInt indexUnitId = this.IndexUnitID;
    int num = indexUnitId != null ? indexUnitId.Value : this.OwnerExcelID;
    mEntity.AudioTriggerIndexUnitID = num;
    return true;
  }

  public override bool OnExit() => true;
}
