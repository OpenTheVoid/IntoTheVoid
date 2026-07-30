// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.StackedAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Allows multiple action tasks to be added to a single node.")]
[TaskIcon("{SkinColor}StackedActionIcon.png")]
public class StackedAction : Action
{
  [InspectTask]
  public Action[] actions;
  [Tooltip("Specifies if the tasks should be traversed with an AND (Sequence) or an OR (Selector).")]
  public StackedAction.ComparisonType comparisonType;
  [Tooltip("Should the tasks be labeled within the graph?")]
  public bool graphLabel;

  public override void OnAwake()
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
      {
        this.actions[index].GameObject = this.gameObject;
        this.actions[index].Transform = this.transform;
        this.actions[index].Owner = this.Owner;
        this.actions[index].OnAwake();
      }
    }
  }

  public override void OnStart()
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnStart();
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (this.actions == null)
      return TaskStatus.Failure;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
      {
        TaskStatus taskStatus = this.actions[index].OnUpdate();
        if (this.comparisonType == StackedAction.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
          return TaskStatus.Failure;
        if (this.comparisonType == StackedAction.ComparisonType.Selector && taskStatus == TaskStatus.Success)
          return TaskStatus.Success;
      }
    }
    return this.comparisonType != StackedAction.ComparisonType.Sequence ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnFixedUpdate()
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnFixedUpdate();
    }
  }

  public override void OnLateUpdate()
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnLateUpdate();
    }
  }

  public override void OnEnd()
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnEnd();
    }
  }

  public override void OnTriggerEnter(Collider other)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnTriggerEnter(other);
    }
  }

  public override void OnTriggerEnter2D(Collider2D other)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnTriggerEnter2D(other);
    }
  }

  public override void OnTriggerExit(Collider other)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnTriggerExit(other);
    }
  }

  public override void OnTriggerExit2D(Collider2D other)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnTriggerExit2D(other);
    }
  }

  public override void OnCollisionEnter(Collision collision)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnCollisionEnter(collision);
    }
  }

  public override void OnCollisionEnter2D(Collision2D collision)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnCollisionEnter2D(collision);
    }
  }

  public override void OnCollisionExit(Collision collision)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnCollisionExit(collision);
    }
  }

  public override void OnCollisionExit2D(Collision2D collision)
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnCollisionExit2D(collision);
    }
  }

  public override string OnDrawNodeText()
  {
    if (this.actions == null || !this.graphLabel)
      return string.Empty;
    string empty = string.Empty;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
      {
        if (!string.IsNullOrEmpty(empty))
          empty += "\n";
        empty += this.actions[index].GetType().Name;
      }
    }
    return empty;
  }

  public override void OnReset()
  {
    if (this.actions == null)
      return;
    for (int index = 0; index < this.actions.Length; ++index)
    {
      if (this.actions[index] != null)
        this.actions[index].OnReset();
    }
  }

  public enum ComparisonType
  {
    Sequence,
    Selector,
  }
}
