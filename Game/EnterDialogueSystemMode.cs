// Decompiled with JetBrains decompiler
// Type: EnterDialogueSystemMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants.Dialogue;
using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class EnterDialogueSystemMode : 
  INpcModifier,
  IDynamicEditorInit,
  IDynamicReference,
  IDynamicCopy<INpcModifier>,
  IReference
{
  public SharedPInt FungusID;
  public SharedPBool NpcTurnToPlayer;
  public InteractionChoice[] ChoiceList;

  public void EditorInit()
  {
    this.FungusID = SharedPInt.Acquire();
    this.NpcTurnToPlayer = SharedPBool.Acquire();
    this.ChoiceList = new InteractionChoice[1];
    this.ChoiceList[0] = new InteractionChoice();
    this.ChoiceList[0].EditorInit();
  }

  public void SafeSetReferenceID(int uid)
  {
    this.FungusID?.SafeSetReferenceID(uid);
    this.NpcTurnToPlayer?.SafeSetReferenceID(uid);
    for (int index = 0; index < this.ChoiceList.Length; ++index)
      this.ChoiceList[index]?.SafeSetReferenceID(uid);
  }

  public INpcModifier Copy()
  {
    EnterDialogueSystemMode dialogueSystemMode = ReferencePool.Acquire<EnterDialogueSystemMode>();
    dialogueSystemMode.FungusID = this.FungusID?.Copy();
    dialogueSystemMode.NpcTurnToPlayer = this.NpcTurnToPlayer?.Copy();
    dialogueSystemMode.ChoiceList = new InteractionChoice[this.ChoiceList.Length];
    for (int index = 0; index < this.ChoiceList.Length; ++index)
    {
      InteractionChoice interactionChoice = this.ChoiceList[index]?.Copy();
      dialogueSystemMode.ChoiceList[index] = interactionChoice;
    }
    return (INpcModifier) dialogueSystemMode;
  }

  public void Clear()
  {
    SharedPInt fungusId = this.FungusID;
    if (fungusId != null)
      ((IReference) fungusId).Release();
    SharedPBool npcTurnToPlayer = this.NpcTurnToPlayer;
    if (npcTurnToPlayer != null)
      ((IReference) npcTurnToPlayer).Release();
    for (int index = 0; index < this.ChoiceList.Length; ++index)
    {
      InteractionChoice choice = this.ChoiceList[index];
      if (choice != null)
        ((IReference) choice).Release();
    }
  }

  public void Modifier(BeUnit unit)
  {
    if (this.FungusID.Value <= 0)
    {
      LogManager.LogError($"@策划 对话ID配置错误 index={this.FungusID.Value}");
    }
    else
    {
      FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(this.FungusID.Value);
      if (fungusSht == null)
        return;
      SharedPBool npcTurnToPlayer = this.NpcTurnToPlayer;
      bool isTurnToPlayer = npcTurnToPlayer != null && npcTurnToPlayer.Value;
      if (!(unit is InteractiveUnit unit1))
        return;
      NpcDialogueManager.TriggerInteractionBubble(unit1, fungusSht, this.ChoiceList, isTurnToPlayer);
    }
  }
}
