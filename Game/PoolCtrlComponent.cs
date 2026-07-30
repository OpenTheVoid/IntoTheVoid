// Decompiled with JetBrains decompiler
// Type: PoolCtrlComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.Spawner;
using TPSData;

#nullable disable
public class PoolCtrlComponent : EntityComponentBase
{
  public SharedPInt R_entityID;
  public SharedPInt entityIDcount;
  public SharedPInt R_relicID;
  public SharedPInt R_relicPerfabPath;
  public SharedPInt relicPerfabPathcount;
  public SharedPInt allCount;
  public SharedPInt singleCount;

  public override void OnAwake(int uid)
  {
    this.R_entityID?.SafeSetReferenceID(uid);
    this.entityIDcount?.SafeSetReferenceID(uid);
    this.R_relicID?.SafeSetReferenceID(uid);
    this.R_relicPerfabPath?.SafeSetReferenceID(uid);
    this.relicPerfabPathcount?.SafeSetReferenceID(uid);
    this.allCount?.SafeSetReferenceID(uid);
    this.singleCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    PoolCtrlComponent poolCtrlComponent = ReferencePool.Acquire<PoolCtrlComponent>();
    poolCtrlComponent.R_entityID = this.R_entityID?.Copy();
    poolCtrlComponent.entityIDcount = this.entityIDcount?.Copy();
    poolCtrlComponent.R_relicID = this.R_relicID?.Copy();
    poolCtrlComponent.R_relicPerfabPath = this.R_relicPerfabPath?.Copy();
    poolCtrlComponent.relicPerfabPathcount = this.relicPerfabPathcount?.Copy();
    poolCtrlComponent.allCount = this.allCount?.Copy();
    poolCtrlComponent.singleCount = this.singleCount?.Copy();
    return (IComponent) poolCtrlComponent;
  }

  public override void Clear()
  {
    SharedPInt rEntityId = this.R_entityID;
    if (rEntityId != null)
      ((IReference) rEntityId).Release();
    SharedPInt entityIdcount = this.entityIDcount;
    if (entityIdcount != null)
      ((IReference) entityIdcount).Release();
    SharedPInt rRelicId = this.R_relicID;
    if (rRelicId != null)
      ((IReference) rRelicId).Release();
    SharedPInt rRelicPerfabPath = this.R_relicPerfabPath;
    if (rRelicPerfabPath != null)
      ((IReference) rRelicPerfabPath).Release();
    SharedPInt relicPerfabPathcount = this.relicPerfabPathcount;
    if (relicPerfabPathcount != null)
      ((IReference) relicPerfabPathcount).Release();
    SharedPInt allCount = this.allCount;
    if (allCount != null)
      ((IReference) allCount).Release();
    SharedPInt singleCount = this.singleCount;
    if (singleCount == null)
      return;
    ((IReference) singleCount).Release();
  }

  public override bool OnEnter()
  {
    this.PoolCtrlComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<PoolCtrlComponent>("PoolCtrlComponent_OnExit", this);
    return base.OnExit();
  }

  private void PoolCtrlComponentOnEnter(PoolCtrlComponent com)
  {
    EntityObject mEntityObj = com.m_EntityObj;
    int num1 = com.allCount.Value;
    int num2 = com.singleCount.Value;
    int linkPool = LinkManager.GetLinkPool(mEntityObj.beUnit.EntitySht.ID, com.entityIDcount.Value);
    PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(linkPool);
    Dictionary<int, int> dictionary = new Dictionary<int, int>();
    ref Dictionary<int, int> local = ref dictionary;
    int allCount = num1;
    int singleCount = num2;
    RandomPool.PoolToItems<PoolSht>(poolSht, ref local, allCount, singleCount);
    int id = 0;
    using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator())
    {
      if (enumerator.MoveNext())
        id = enumerator.Current;
    }
    com.R_relicID.SetValue(id);
    int linkEntity = LinkManager.GetLinkEntity(id, com.entityIDcount.Value);
    if (linkEntity == 0)
      LogManager.ECLogError((EntityComponentBase) com, "[AllValue] 表缺少id:" + id.ToString());
    com.R_entityID.SetValue(linkEntity);
    int index = com.relicPerfabPathcount.Value;
    int linkPrefab = LinkManager.GetLinkPrefab(id, index);
    com.R_relicPerfabPath.SetValue(linkPrefab);
  }
}
