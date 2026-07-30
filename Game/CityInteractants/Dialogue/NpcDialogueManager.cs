// Decompiled with JetBrains decompiler
// Type: CityInteractants.Dialogue.NpcDialogueManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;



#nullable disable
namespace CityInteractants.Dialogue;

public static class NpcDialogueManager
{
  private static Dictionary<int, List<int>> _interactionInKList = new Dictionary<int, List<int>>();
  private static readonly int[] bubbleIconResList2 = new int[7]
  {
    61219950,
    61219951,
    61219954,
    61219955,
    61219952,
    61219953,
    61219956
  };

  public static InteractiveUnit CurrentTriggerUnit { get; set; }

  public static void Refresh(int interactionLevel, List<int> fungusIDs)
  {
    NpcDialogueManager._interactionInKList[interactionLevel] = fungusIDs;
  }

  public static void Clear() => NpcDialogueManager._interactionInKList.Clear();

  public static void Clear(int interactionLevel)
  {
    List<int> intList;
    if (!NpcDialogueManager._interactionInKList.TryGetValue(interactionLevel, out intList) || intList == null)
      return;
    intList.Clear();
  }

  public static void RefreshInteractionBubble(InteractiveUnit beUnit)
  {
    if (beUnit.InteractionSht.InteractorType != InteractorType.Npc)
      return;
    if ((UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@城镇环境, 需要设置气泡的交互物 {beUnit.LevelID} beObject不存在)");
    }
    else
    {
      (NpcDialogueManager.BubbleType, int) interactiveBubbleType = NpcDialogueManager.GetInteractiveBubbleType(beUnit.InteractionLevelSht);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<(NpcDialogueManager.BubbleType, int)>((object) beUnit, "InteractiveBubbleType", interactiveBubbleType);
    }
  }

  public static void AddNPCDialogue(int interactionLevel, int fungusID)
  {
    List<int> intList;
    if (!NpcDialogueManager._interactionInKList.TryGetValue(interactionLevel, out intList))
    {
      intList = new List<int>();
      NpcDialogueManager._interactionInKList.Add(interactionLevel, intList);
    }
    intList.Add(fungusID);
    NpcDialogueManager.RefreshInteractionBubble(Singleton<InteractiveManager>.instance.GetUnitByLevelID(interactionLevel));
  }

  public static void RemoveNPCDialogue(int interactionLevel, int fungusID)
  {
    List<int> intList;
    if (!NpcDialogueManager._interactionInKList.TryGetValue(interactionLevel, out intList))
      return;
    intList.Remove(fungusID);
    NpcDialogueManager.RefreshInteractionBubble(Singleton<InteractiveManager>.instance.GetUnitByLevelID(interactionLevel));
  }

  public static List<int> GetInteractionBubbleList(int interLevelShtID)
  {
    List<int> intList;
    return NpcDialogueManager._interactionInKList.TryGetValue(interLevelShtID, out intList) ? intList : (List<int>) null;
  }

  public static (NpcDialogueManager.BubbleType, int) GetInteractiveBubbleType(
    InteractionLevelSht interLevelSht)
  {
    List<int> intList;
    if (!NpcDialogueManager._interactionInKList.TryGetValue(interLevelSht.ID, out intList))
      return (NpcDialogueManager.BubbleType.None, interLevelSht.NormalInteractiveIcon);
    int num = 0;
    for (int index = 0; index < intList.Count; ++index)
    {
      int npcBubbleType = Singleton<ExcelDataLoader>.GetInstance().Get<FungusSht>(intList[index]).NpcBubbleType;
      if (num == 0)
        num = npcBubbleType;
      if (num > npcBubbleType)
        num = npcBubbleType;
    }
    if (num == 0)
      return (NpcDialogueManager.BubbleType.Normal, interLevelSht.NormalInteractiveIcon);
    if (num > NpcDialogueManager.bubbleIconResList2.Length)
      num = NpcDialogueManager.bubbleIconResList2.Length;
    return (num >= NpcDialogueManager.bubbleIconResList2.Length - 1 ? NpcDialogueManager.BubbleType.Normal : NpcDialogueManager.BubbleType.Quest, NpcDialogueManager.bubbleIconResList2[num - 1]);
  }

  public static void TriggerInteractionBubble(
    InteractiveUnit unit,
    FungusSht fungusSht,
    InteractionChoice[] choiceList,
    bool isTurnToPlayer)
  {
    List<InteractionChoice> interactionChoiceList = NpcDialogueManager.OnTriggerInteractionBubble(unit, choiceList);
    MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) null, (object) interactionChoiceList, null, (object) unit, (object) isTurnToPlayer);
  }

  private static List<InteractionChoice> OnTriggerInteractionBubble(
    InteractiveUnit unit,
    InteractionChoice[] choiceList)
  {
    NpcDialogueManager.CurrentTriggerUnit = unit;
    List<InteractionChoice> list = ((IEnumerable<InteractionChoice>) choiceList).ToList<InteractionChoice>();
    List<int> interactionBubbleList = NpcDialogueManager.GetInteractionBubbleList(unit.LevelID);
    if (interactionBubbleList != null && interactionBubbleList.Count > 0)
    {
      for (int index = 0; index < interactionBubbleList.Count; ++index)
      {
        InteractionChoice interactionChoice = new InteractionChoice();
        interactionChoice.ChoiceType = InteractionChoiceType.Quest;
        interactionChoice.LinkFungusID = new SharedPInt();
        interactionChoice.LinkFungusID.Value = interactionBubbleList[index];
        FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(interactionBubbleList[index]);
        interactionChoice.IconID = new SharedPInt();
        interactionChoice.IconID.Value = DialogueChoiceConfig.ChoiceResList[fungusSht.ChoiceIconIndex];
        interactionChoice.LanguagesID = new SharedPInt();
        interactionChoice.LanguagesID.Value = fungusSht.ChoiceTitle;
        list.Insert(0, interactionChoice);
      }
    }
    return list;
  }

  public enum BubbleType
  {
    None,
    Quest,
    Normal,
  }
}
