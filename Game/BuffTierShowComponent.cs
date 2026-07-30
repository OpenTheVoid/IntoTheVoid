// Decompiled with JetBrains decompiler
// Type: BuffTierShowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;

#nullable disable
public class BuffTierShowComponent : EntityComponentBase
{
  public SharedPInt buffID;
  public BuffTierShowComponent.Tier[] tiers;
  public SharedPInt layerNameLanguageID;
  public SharedPInt intensifyLanguageID;
  public SharedPBool IsExtraShow;
  public TextDestroyType destroyType = TextDestroyType.OnCharacterEnter;
  private int lastBonusForValue;
  private int buffLayer;
  private ITextDestroyHandler _destroyHandler;
  private int layerID;
  private int intensifyID;
  private bool isExtra;

  public override void EditorInit()
  {
    this.tiers = new BuffTierShowComponent.Tier[1];
    this.tiers[0] = new BuffTierShowComponent.Tier();
    this.tiers[0].EditorInit();
    base.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    BuffTierShowComponent.Tier[] tiers = this.tiers;
    if (tiers != null)
      tiers.SafeSetReferenceID(uid);
    this.buffID?.SafeSetReferenceID(uid);
    this.layerNameLanguageID.SafeSetReferenceID(uid);
    this.intensifyLanguageID.SafeSetReferenceID(uid);
    this.IsExtraShow.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffTierShowComponent tierShowComponent = ReferencePool.Acquire<BuffTierShowComponent>();
    BuffTierShowComponent.Tier[] tiers = this.tiers;
    tierShowComponent.tiers = tiers != null ? tiers.Copy() : (BuffTierShowComponent.Tier[]) null;
    tierShowComponent.buffID = this.buffID?.Copy();
    tierShowComponent.layerNameLanguageID = this.layerNameLanguageID?.Copy();
    tierShowComponent.intensifyLanguageID = this.intensifyLanguageID?.Copy();
    tierShowComponent.IsExtraShow = this.IsExtraShow?.Copy();
    tierShowComponent.destroyType = this.destroyType;
    return (IComponent) tierShowComponent;
  }

  public override void Clear()
  {
    BuffTierShowComponent.Tier[] tiers = this.tiers;
    if (tiers != null)
      tiers.Release();
    SharedPInt buffId = this.buffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPInt layerNameLanguageId = this.layerNameLanguageID;
    if (layerNameLanguageId != null)
      ((IReference) layerNameLanguageId).Release();
    SharedPInt intensifyLanguageId = this.intensifyLanguageID;
    if (intensifyLanguageId != null)
      ((IReference) intensifyLanguageId).Release();
    SharedPBool isExtraShow = this.IsExtraShow;
    if (isExtraShow == null)
      return;
    ((IReference) isExtraShow).Release();
  }

  public override bool OnEnter()
  {
    this.Register();
    SharedPInt layerNameLanguageId = this.layerNameLanguageID;
    this.layerID = layerNameLanguageId != null ? layerNameLanguageId.GetValue() : 0;
    SharedPInt intensifyLanguageId = this.intensifyLanguageID;
    this.intensifyID = intensifyLanguageId != null ? intensifyLanguageId.GetValue() : 0;
    SharedPBool isExtraShow = this.IsExtraShow;
    this.isExtra = isExtraShow != null && isExtraShow.GetValue();
    this.ShowUI();
    return true;
  }

  private void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>("BuffIDLayerChange", new Action<BuffUnit>(this.BuffLayerChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>("OnRemoveBuff", new Action<BuffUnit>(this.BuffLayerChange));
    if (this._destroyHandler == null)
      this._destroyHandler = (ITextDestroyHandler) new TextDestroyHandler();
    this._destroyHandler.RegisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnAnyTriggerEvent += new Action(this.RemoveUI);
  }

  private void UnRegister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>("BuffIDLayerChange", new Action<BuffUnit>(this.BuffLayerChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>("OnRemoveBuff", new Action<BuffUnit>(this.BuffLayerChange));
    if (this._destroyHandler == null)
      return;
    this._destroyHandler.UnregisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnAnyTriggerEvent -= new Action(this.RemoveUI);
    this._destroyHandler = (ITextDestroyHandler) null;
  }

  private void BuffLayerChange(BuffUnit unit)
  {
    if (unit.Target is PlayerUnit)
      return;
    int excelId = unit.ExcelID;
    this.buffLayer = unit.buffLayer;
    int num = this.buffID.Value;
    if (excelId != num)
      return;
    this.lastBonusForValue = this.GetBonusForValue((float) this.buffLayer);
    this.ShowUI();
  }

  private int GetBonusForValue(float value)
  {
    if (this.tiers == null || this.tiers.Length == 0 || (double) value <= 0.0)
      return 0;
    for (int index = 0; index < this.tiers.Length - 1; ++index)
    {
      if ((double) value <= (double) this.tiers[index].upperBound.Value)
        return this.tiers[index].bonus.Value;
    }
    BuffTierShowComponent.Tier[] tiers = this.tiers;
    return tiers[tiers.Length - 1].bonus.Value;
  }

  private void ShowUI()
  {
    GlobalEvent.DispatchEvent("BattleUIBuffTierShow", (object) this.layerID, (object) this.buffLayer, (object) this.intensifyID, (object) this.lastBonusForValue, (object) this.isExtra, (object) this);
  }

  private void RemoveUI()
  {
    GlobalEvent.DispatchEvent("BattleUIBuffTierRemove", (object) this);
    this.lastBonusForValue = 0;
    this.buffLayer = 0;
  }

  public override bool OnExit()
  {
    this.UnRegister();
    this.RemoveUI();
    return true;
  }

  [Serializable]
  public class Tier : IReference, IDynamicEditorInit
  {
    public SharedPFloat upperBound;
    public SharedPInt bonus;

    public void EditorInit()
    {
      this.upperBound = SharedPFloat.Acquire();
      this.bonus = SharedPInt.Acquire();
    }

    public void OnAwake(int uid)
    {
      this.upperBound?.SafeSetReferenceID(uid);
      this.bonus?.SafeSetReferenceID(uid);
    }

    public BuffTierShowComponent.Tier Copy()
    {
      BuffTierShowComponent.Tier tier = ReferencePool.Acquire<BuffTierShowComponent.Tier>();
      tier.upperBound = this.upperBound?.Copy();
      tier.bonus = this.bonus?.Copy();
      return tier;
    }

    public void Clear()
    {
      SharedPFloat upperBound = this.upperBound;
      if (upperBound != null)
        ((IReference) upperBound).Release();
      SharedPInt bonus = this.bonus;
      if (bonus == null)
        return;
      ((IReference) bonus).Release();
    }
  }
}
