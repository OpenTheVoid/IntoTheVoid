// Decompiled with JetBrains decompiler
// Type: TPSData.ExplorationTaskSht
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class ExplorationTaskSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ExplorationTaskType _ExplorationTaskType;
  [SerializeField]
  private int _InteractionStateAmount;
  [SerializeField]
  private int[] _LinkInteractionState;
  [SerializeField]
  private int _LinkQuestPool;
  [SerializeField]
  private int _LinkLevel;
  [SerializeField]
  private int _ExplorationPointReward;
  [SerializeField]
  private int _QuestDescription;

  public int ID => this._ID;

  public string Name => this._Name;

  public ExplorationTaskType ExplorationTaskType => this._ExplorationTaskType;

  public int InteractionStateAmount => this._InteractionStateAmount;

  public int[] LinkInteractionState => this._LinkInteractionState;

  public int LinkQuestPool => this._LinkQuestPool;

  public int LinkLevel => this._LinkLevel;

  public int ExplorationPointReward => this._ExplorationPointReward;

  public string QuestDescription => LanguageManager.GetText(this._QuestDescription);

  public string GetQuestDescriptionLg(params string[] strs)
  {
    return LanguageManager.GetText(this._QuestDescription, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
