// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AgentGetCurCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("获取当前上场角色")]
[TaskCategory("Movement")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}RotateTowardsIcon.png")]
public class AgentGetCurCharacter : Action
{
  [Tooltip("The GameObject that the agent is rotating towards")]
  public SharedGameObject target;
  private BeAIUnit aiUnit;

  public override void OnStart()
  {
    this.aiUnit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
    if (this.aiUnit == null || this.aiUnit.Invalid())
      return;
    Singleton<ThreatManager>.instance.GetHatredUnit((BeUnit) this.aiUnit, out float _);
  }

  public override TaskStatus OnUpdate()
  {
    if (!(bool) (Object) this.target.Value && (Singleton<CharacterManager>.instance.Character == null || (Object) Singleton<CharacterManager>.instance.Character.beObject == (Object) null || (Object) Singleton<CharacterManager>.instance.Character.beObject.gameObject == (Object) null))
      return TaskStatus.Failure;
    if (RoomManagerDemo.IsInRoom && this.aiUnit?.OriginalCreator is CharacterUnit originalCreator && (Object) originalCreator.beObject != (Object) null)
      this.target.Value = this.aiUnit.OriginalCreator.beObject.gameObject;
    else
      this.target.Value = Singleton<CharacterManager>.instance.Character?.beObject?.gameObject;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.aiUnit = (BeAIUnit) null;
  }
}
