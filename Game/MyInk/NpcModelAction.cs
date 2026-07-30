// Decompiled with JetBrains decompiler
// Type: MyInk.NpcModelAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants.Dialogue;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace MyInk;

internal class NpcModelAction : ModelActionBase
{
  private readonly Dictionary<ModelPart, string> partAniStrList = new Dictionary<ModelPart, string>();
  private const string BIdle = "BIdle";
  private const string FIdle = "FIdle";
  private const string ENeutral = "ENeutral";
  private const string ExitTalk = "Exit";

  public override void ChangeAction(int id, string posNodeName, string[] actionPars = null)
  {
    if (actionPars == null)
      return;
    this.SetPartAnimation(NpcDialogueManager.CurrentTriggerUnit.beObject.gameObject, actionPars[1], actionPars[0], true);
  }

  public override void Exit()
  {
    InteractiveUnit currentTriggerUnit = NpcDialogueManager.CurrentTriggerUnit;
    if (currentTriggerUnit == null || !(bool) (Object) currentTriggerUnit.beObject)
      return;
    this.SetPartAnimation(currentTriggerUnit.beObject.gameObject, nameof (Exit), nameof (Exit));
    if (!(GameEntry.Procedure.CurrentProcedure is ProcedureBattle) || currentTriggerUnit.InteractionSht.InteractorType != InteractorType.Npc)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("NpcTalk", currentTriggerUnit.LevelID, 0);
  }

  private void SetPartAnimation(
    GameObject obj,
    string bodyValue,
    string facialValue,
    bool isSetMouth = false)
  {
    ModelAnimatorHandle.SetPartAnimator(obj, bodyValue, facialValue, isSetMouth);
  }

  public override void StopTalking()
  {
  }
}
