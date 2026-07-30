// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Entity.DEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Entity;

[CreateAssetMenu(fileName = "Entity", menuName = "HuanMu/RORRelics/CreatEntity")]
[Serializable]
public class DEntityData : DDataBase
{
  public EntityEvents[] entityEventArray = new EntityEvents[0];

  private EntitySht _entitySht { get; set; }

  private AllValueSht _valueSht { get; set; }

  public int EntityID => this._entitySht.ID;

  public int ValueID => this._valueSht.ID;

  public int Prefab => this._entitySht.Prefab;

  public int IntervalTime => this._entitySht.IntervalTimer;

  public int DelayDead => this._entitySht.DelayDead;

  public float Val1 => this._valueSht.Val_1;

  public float Val2 => this._valueSht.Val_2;

  public float Val3 => this._valueSht.Val_3;

  public float Val4 => this._valueSht.Val_4;

  public float Val5 => this._valueSht.Val_5;

  public float Val6 => this._valueSht.Val_6;

  public float Val7 => this._valueSht.Val_7;

  public float Val8 => this._valueSht.Val_8;

  public float Val9 => this._valueSht.Val_9;

  public float Val10 => this._valueSht.Val_10;

  public DEntityData Copy()
  {
    DEntityData dentityData = ReferencePool.AcquireScriptableObject<DEntityData>();
    dentityData.entityEventArray = GameFramework.Pool.ArrayPool<EntityEvents>.Shared.Rent(this.entityEventArray.Length);
    for (int index = 0; index < this.entityEventArray.Length; ++index)
      dentityData.entityEventArray[index] = this.entityEventArray[index]?.Copy();
    return dentityData;
  }

  public override void Clear()
  {
    if (this.entityEventArray != null)
    {
      for (int index = 0; index < this.entityEventArray.Length; ++index)
      {
        EntityEvents entityEvent = this.entityEventArray[index];
        if (entityEvent != null)
          ((IReference) entityEvent).Release();
      }
      GameFramework.Pool.ArrayPool<EntityEvents>.Shared.Return(this.entityEventArray, true);
    }
    base.Clear();
  }

  public void Release() => ReferencePool.Release((IReference) this);

  public void ResetReferenceID()
  {
    for (int index = 0; index < this.entityEventArray.Length; ++index)
      this.entityEventArray[index]?.ResetReferenceID();
  }

  public override void LoadSheet()
  {
    this._entitySht = Singleton<ExcelDataLoader>.GetInstance().Get<EntitySht>(this.id) ?? Singleton<ExcelDataLoader>.GetInstance().Get<EntitySht>(9999999);
    this._valueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(this.id) ?? Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(9999999);
  }

  private void SetNewComponentByIndex(CoverageGroup coverageGroup, int creatorId)
  {
    if (coverageGroup?.com == null)
    {
      LogManager.LogError($"@EntityID{this.id} 套娃 error coverageGroup.com == null");
    }
    else
    {
      int index1 = coverageGroup.Index;
      bool flag = false;
      for (int index2 = 0; index2 < this.entityEventArray.Length; ++index2)
      {
        EntityTriggerType eType = this.entityEventArray[index2].eType;
        GroupBase[] groupArray = this.entityEventArray[index2].groupArray;
        if (groupArray != null && coverageGroup.eType == eType)
        {
          for (int index3 = 0; index3 < groupArray.Length; ++index3)
          {
            IComponent[] componentArray = groupArray[index3].componentArray;
            if (componentArray == null)
              LogManager.LogError($"@策划 组件替换配置错误, Creator: {creatorId}, EntityID: {this._entitySht?.ID}, Type:{eType} 的配置为空");
            else if (index1 >= componentArray.Length)
            {
              LogManager.LogError($"@策划 组件替换配置错误, Creator: {creatorId}, EntityID: {this._entitySht?.ID}, Type:{eType} 替换的组件数量{index1}超出配置{componentArray.Length}");
            }
            else
            {
              IComponent component = componentArray[index1];
              if (component != null && component.ToString() == coverageGroup.com.ToString())
              {
                this.entityEventArray[index2].groupArray[index3].componentArray[index1] = coverageGroup.com.Copy();
                flag = true;
              }
            }
          }
        }
      }
      int num = flag ? 1 : 0;
    }
  }

  public void SetNewComponent(Coverage coverage)
  {
    if (coverage == null || coverage.Group == null || coverage.Group.Length == 0)
      return;
    foreach (CoverageGroup coverageGroup in coverage.Group)
      this.SetNewComponentByIndex(coverageGroup, coverage.CreatorId);
  }
}
