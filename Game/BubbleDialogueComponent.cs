// Decompiled with JetBrains decompiler
// Type: BubbleDialogueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using JahroConsole;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BubbleDialogueComponent : EntityComponentBase
{
  public SharedPBool isFungusID;
  public SharedPInt FungusID;
  public SharedPInt LevelDialogueBubbleIndex;

  public override void OnAwake(int uid)
  {
    this.isFungusID?.SafeSetReferenceID(uid);
    this.FungusID?.SafeSetReferenceID(uid);
    this.LevelDialogueBubbleIndex?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BubbleDialogueComponent dialogueComponent = ReferencePool.Acquire<BubbleDialogueComponent>();
    dialogueComponent.isFungusID = this.isFungusID?.Copy();
    dialogueComponent.FungusID = this.FungusID?.Copy();
    dialogueComponent.LevelDialogueBubbleIndex = this.LevelDialogueBubbleIndex?.Copy();
    return (IComponent) dialogueComponent;
  }

  public override void Clear()
  {
    SharedPBool isFungusId = this.isFungusID;
    if (isFungusId != null)
      ((IReference) isFungusId).Release();
    SharedPInt fungusId = this.FungusID;
    if (fungusId != null)
      ((IReference) fungusId).Release();
    SharedPInt dialogueBubbleIndex = this.LevelDialogueBubbleIndex;
    if (dialogueBubbleIndex == null)
      return;
    ((IReference) dialogueBubbleIndex).Release();
  }

  public override bool OnEnter()
  {
    int num;
    if (this.isFungusID.Value)
    {
      num = this.FungusID.Value;
    }
    else
    {
      LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
      if (levelSht.DialogueBubblePool.Length == 1 && levelSht.DialogueBubblePool[0] == 0)
      {
        LogManager.LogError($"[BubbleDialogueComponent] NPC添加气泡对话 配置错误, 实体ID:{this.m_Entity.ExcelID}; LevelShtID:{levelSht.ID} 的 DialogueBubblePool 只有一个元素且为0>>>>>>>>>>>>>>");
        return false;
      }
      if (levelSht.DialogueBubblePool.Length < this.LevelDialogueBubbleIndex.Value + 1)
      {
        LogManager.LogError($"[BubbleDialogueComponent] NPC添加气泡对话 配置错误, 实体ID:{this.m_Entity.ExcelID}; LevelShtID::{levelSht.ID} 的 DialogueBubblePool 长度不足>>>>>>>>>>>>>>");
        return false;
      }
      num = levelSht.DialogueBubblePool[this.LevelDialogueBubbleIndex.Value];
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_Entity.linkInteractiveUnit, "EnterBubbleDialogue", num);
    return base.OnEnter();
  }

  [JahroCommand("测试桃宫气泡对话", "", "系统")]
  public static void TestTaoBubbleDialogue(int fungusID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) Singleton<InteractiveManager>.GetInstance().GetUnitByLevelID(20101203), "EnterBubbleDialogue", fungusID);
  }

  public override bool OnExit() => base.OnExit();
}
