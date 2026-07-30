// Decompiled with JetBrains decompiler
// Type: CommonGetFrameLinkComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonGetFrameLinkComponent : CommonComponentBase
{
  public SharedPBeUnit InputUnit;
  public LinkPrefabType LinkPrefabType;
  [Tooltip("需要获取的表格数值索引（从1开始）")]
  public List<int> SourceIndexes = new List<int>() { 1 };
  [SerializeField]
  private SharedPInt[] EffectSlots = new SharedPInt[3];
  private static readonly Dictionary<LinkPrefabType, Func<FrameSuitSht, int[]>> _linkGetters = new Dictionary<LinkPrefabType, Func<FrameSuitSht, int[]>>()
  {
    {
      LinkPrefabType.Link_A,
      (Func<FrameSuitSht, int[]>) (s => s.Link_A)
    },
    {
      LinkPrefabType.Link_R,
      (Func<FrameSuitSht, int[]>) (s => s.Link_R)
    },
    {
      LinkPrefabType.Link_P,
      (Func<FrameSuitSht, int[]>) (s => s.Link_P)
    },
    {
      LinkPrefabType.Link_A5,
      (Func<FrameSuitSht, int[]>) (s => s.Link_A5)
    },
    {
      LinkPrefabType.Link_A4,
      (Func<FrameSuitSht, int[]>) (s => s.Link_A4)
    },
    {
      LinkPrefabType.Link_QTE,
      (Func<FrameSuitSht, int[]>) (s => s.Link_QTE)
    },
    {
      LinkPrefabType.Link_SkillSummoner,
      (Func<FrameSuitSht, int[]>) (s => s.Link_SkillSummoner)
    }
  };

  public override void EditorInit()
  {
    this.InputUnit = SharedPBeUnit.Acquire();
    for (int index1 = 0; index1 < this.EffectSlots.Length; ++index1)
    {
      SharedPInt[] effectSlots = this.EffectSlots;
      int index2 = index1;
      if (effectSlots[index2] == null)
        effectSlots[index2] = SharedPInt.Acquire();
    }
  }

  public override void OnAwake(int uid)
  {
    this.InputUnit?.SafeSetReferenceID(uid);
    foreach (SharedPInt effectSlot in this.EffectSlots)
      effectSlot?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetFrameLinkComponent frameLinkComponent = ReferencePool.Acquire<CommonGetFrameLinkComponent>();
    frameLinkComponent.LinkPrefabType = this.LinkPrefabType;
    frameLinkComponent.InputUnit = this.InputUnit?.Copy();
    frameLinkComponent.SourceIndexes = new List<int>((IEnumerable<int>) this.SourceIndexes);
    frameLinkComponent.EffectSlots = ((IEnumerable<SharedPInt>) this.EffectSlots).Select<SharedPInt, SharedPInt>((Func<SharedPInt, SharedPInt>) (s => s?.Copy())).ToArray<SharedPInt>();
    return (IComponent) frameLinkComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit inputUnit = this.InputUnit;
    if (inputUnit != null)
      ((IReference) inputUnit).Release();
    foreach (SharedPInt effectSlot in this.EffectSlots)
    {
      if (effectSlot != null)
        ((IReference) effectSlot).Release();
    }
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.InputUnit?.GetValue() ?? this.Caster;
    if (!(beUnit is CharacterUnit characterUnit))
    {
      LogManager.LogError($"@策划 [通用获取具装Link特效] {beUnit.ExcelID}指定单位或创建者不是角色, 请检查配置 {this.OwnerExcelID}");
      return false;
    }
    int characterFrameSuitId = characterUnit.GetCharacterFrameSuitID();
    FrameSuitSht frameSuitSht = this.getFrameSuitSht(characterFrameSuitId);
    if (frameSuitSht == null)
      return true;
    Func<FrameSuitSht, int[]> func;
    if (!CommonGetFrameLinkComponent._linkGetters.TryGetValue(this.LinkPrefabType, out func))
    {
      LogManager.LogError($"未定义的Link类型: {this.LinkPrefabType} [通用获取具装Link特效]+{this.OwnerExcelID}");
      return true;
    }
    int[] numArray = func(frameSuitSht);
    if (numArray == null || numArray.Length == 0)
    {
      LogManager.LogError($"空数据源: {this.LinkPrefabType} [通用获取具装Link特效]+{this.OwnerExcelID}");
      return true;
    }
    for (int index = 0; index < Mathf.Min(this.SourceIndexes.Count, this.EffectSlots.Length); ++index)
    {
      int sourceIndex = this.SourceIndexes[index];
      if (sourceIndex >= numArray.Length + 1)
        LogManager.LogError($"索引越界: {this.LinkPrefabType}[{sourceIndex}]/最大[{numArray.Length}] [通用获取具装Link特效]+{this.OwnerExcelID} [frameID:]+{characterFrameSuitId}");
      else if (this.EffectSlots[index] != null)
        this.EffectSlots[index].SetValue(numArray[sourceIndex - 1]);
    }
    return true;
  }

  private FrameSuitSht getFrameSuitSht(int frameID)
  {
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSuitSht>(frameID);
    if (frameSuitSht != null)
      return frameSuitSht;
    LogManager.LogError($"缺失Frame配置: ID[{frameID}] [通用获取具装Link特效]+{this.OwnerExcelID}");
    return frameSuitSht;
  }
}
