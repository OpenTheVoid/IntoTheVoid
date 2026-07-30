// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueBaseHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Quest;
using TPSData;



#nullable disable
namespace MyInk;

public static class DialogueBaseHelper
{
  private static readonly Dictionary<DialogueType, Type> DIALOGUE_TYPE = new Dictionary<DialogueType, Type>()
  {
    {
      DialogueType.Out,
      typeof (ComicDialogue)
    },
    {
      DialogueType.Inside,
      typeof (InsideDialogue)
    },
    {
      DialogueType.MaskGuide,
      typeof (MaskDialogue)
    },
    {
      DialogueType.NPC,
      typeof (NpcDialogue)
    },
    {
      DialogueType.MapChat,
      typeof (MapDialogue)
    },
    {
      DialogueType.Bubble,
      typeof (BubbleDialogue)
    }
  };

  public static DialogueBase GetDialogue(DialogueType dialogueType)
  {
    Type type;
    return !DialogueBaseHelper.DIALOGUE_TYPE.TryGetValue(dialogueType, out type) ? (DialogueBase) ReferencePool.Acquire<DefaultDialogue>() : (DialogueBase) ReferencePool.Acquire(type);
  }

  public static void DispatchEndEvent(FungusSht sht)
  {
    QuestEvent.DialogueEndEvent(sht.ID);
    foreach (DialogueEvent index in sht.DialogueEvent)
    {
      switch (index)
      {
        case DialogueEvent.Spawn:
          Opsive.Shared.Events.EventHandler.ExecuteEvent<SpawnerIncident>("SpawnerStartNextWave", SpawnerIncident.DialogueEnd);
          break;
        case DialogueEvent.DialogueEvent1:
        case DialogueEvent.DialogueEvent2:
        case DialogueEvent.DialogueEvent3:
          QuestEvent.DialogueEvent((int) index);
          break;
      }
    }
  }
}
