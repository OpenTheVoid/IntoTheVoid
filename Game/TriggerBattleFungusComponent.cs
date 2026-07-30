// Decompiled with JetBrains decompiler
// Type: TriggerBattleFungusComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MyInk;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class TriggerBattleFungusComponent : CommonComponentBase
{
  public SharedPInt index;

  public override void OnAwake(int uid) => this.index?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    TriggerBattleFungusComponent battleFungusComponent = ReferencePool.Acquire<TriggerBattleFungusComponent>();
    battleFungusComponent.index = this.index?.Copy();
    return (IComponent) battleFungusComponent;
  }

  public override void Clear()
  {
    SharedPInt index = this.index;
    if (index == null)
      return;
    ((IReference) index).Release();
  }

  public override bool OnEnter()
  {
    if (this.index == null)
      return false;
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if (levelSht == null || levelSht.ID <= 0)
      return false;
    if (this.index.Value < 0 || this.index.Value >= levelSht.BattleFunGus.Length)
    {
      LogManager.LogError($"@正康 TriggerBattleFungusComponent 对话索引配置越界 level:{levelSht.ID}, index={this.index.Value},allLength={levelSht.BattleFunGus.Length}");
      return false;
    }
    FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(levelSht.BattleFunGus[this.index.Value]);
    if (fungusSht == null || (UnityEngine.Object) MonoSingleton<DialogueManager>.Instance == (UnityEngine.Object) null)
      return false;
    MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) null);
    return true;
  }

  public override bool OnExit() => true;
}
