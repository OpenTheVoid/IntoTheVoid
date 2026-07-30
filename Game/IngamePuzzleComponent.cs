// Decompiled with JetBrains decompiler
// Type: IngamePuzzleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
public class IngamePuzzleComponent : EntityComponentBase
{
  public SharedPInt Id;
  public SharedPInt Index;
  private bool solved;

  public override void OnAwake(int uid)
  {
    this.Id?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.solved = false;
  }

  public override IComponent Copy()
  {
    IngamePuzzleComponent ingamePuzzleComponent = ReferencePool.Acquire<IngamePuzzleComponent>();
    ingamePuzzleComponent.Id = this.Id?.Copy();
    ingamePuzzleComponent.Index = this.Index?.Copy();
    return (IComponent) ingamePuzzleComponent;
  }

  public override void Clear()
  {
    SharedPInt id = this.Id;
    if (id != null)
      ((IReference) id).Release();
    SharedPInt index = this.Index;
    if (index == null)
      return;
    ((IReference) index).Release();
  }

  public void OnInteract()
  {
    if (this.solved)
      return;
    bool flag = false;
    int num = this.Id.Value;
    if (this.Id.Value > 0)
    {
      if (Singleton<ExcelDataLoader>.instance.Get<PuzzleLevelSht>(this.Id.Value) == null)
        flag = true;
    }
    else
      flag = true;
    if (flag)
    {
      int[] puzzleLevel = Singleton<LevelManager>.instance.levelSht.PuzzleLevel;
      if (this.Index.Value > puzzleLevel.Length - 1 || this.Index.Value < 0)
      {
        LogManager.LogError($"@策划 局内解谜配置有误 levelId = {Singleton<LevelManager>.instance.levelID}  puzzleid = {this.Id.Value} Index={this.Index.Value}");
        return;
      }
      num = puzzleLevel[this.Index.Value];
      if (Singleton<ExcelDataLoader>.instance.Get<PuzzleLevelSht>(num) == null)
      {
        LogManager.LogError($"@策划 局内解谜配置有误 levelId = {Singleton<LevelManager>.instance.levelID} 局内解谜找不到puzzleid为 {num} 的配置");
        return;
      }
    }
    GameEntry.Lua.OpenPuzzleUIWindow(num, new Action(this.OnSuccess), new Action(this.OnFail));
  }

  private void OnSuccess()
  {
    this.solved = true;
    QuestEvent.PuzzleSolved(this.Id.Value);
    if (this.m_Entity == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Entity.beObject.gameObject, "OnIngamePuzzleSolved");
  }

  private void OnFail()
  {
  }

  public override bool OnEnter()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    return this.Id != null;
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    return true;
  }
}
