// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.StackedConditional
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Allows multiple conditional tasks to be added to a single node.")]
[TaskIcon("{SkinColor}StackedConditionalIcon.png")]
public class StackedConditional : Conditional
{
  [InspectTask]
  public Conditional[] conditionals;
  [Tooltip("Specifies if the tasks should be traversed with an AND (Sequence) or an OR (Selector).")]
  public StackedConditional.ComparisonType comparisonType;
  [Tooltip("Should the tasks be labeled within the graph?")]
  public bool graphLabel;

  public override void OnAwake()
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
      {
        this.conditionals[index].GameObject = this.gameObject;
        this.conditionals[index].Transform = this.transform;
        this.conditionals[index].Owner = this.Owner;
        this.conditionals[index].OnAwake();
      }
    }
  }

  public override void OnStart()
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnStart();
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (this.conditionals == null)
      return TaskStatus.Failure;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
      {
        TaskStatus taskStatus = this.conditionals[index].OnUpdate();
        if (this.comparisonType == StackedConditional.ComparisonType.Sequence && taskStatus == TaskStatus.Failure)
          return TaskStatus.Failure;
        if (this.comparisonType == StackedConditional.ComparisonType.Selector && taskStatus == TaskStatus.Success)
          return TaskStatus.Success;
      }
    }
    return this.comparisonType != StackedConditional.ComparisonType.Sequence ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnFixedUpdate()
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnFixedUpdate();
    }
  }

  public override void OnLateUpdate()
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnLateUpdate();
    }
  }

  public override void OnEnd()
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnEnd();
    }
  }

  public override void OnTriggerEnter(Collider other)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnTriggerEnter(other);
    }
  }

  public override void OnTriggerEnter2D(Collider2D other)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnTriggerEnter2D(other);
    }
  }

  public override void OnTriggerExit(Collider other)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnTriggerExit(other);
    }
  }

  public override void OnTriggerExit2D(Collider2D other)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnTriggerExit2D(other);
    }
  }

  public override void OnCollisionEnter(Collision collision)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnCollisionEnter(collision);
    }
  }

  public override void OnCollisionEnter2D(Collision2D collision)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnCollisionEnter2D(collision);
    }
  }

  public override void OnCollisionExit(Collision collision)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnCollisionExit(collision);
    }
  }

  public override void OnCollisionExit2D(Collision2D collision)
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnCollisionExit2D(collision);
    }
  }

  public override string OnDrawNodeText()
  {
    if (this.conditionals == null || !this.graphLabel)
      return string.Empty;
    string empty = string.Empty;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
      {
        if (!string.IsNullOrEmpty(empty))
          empty += "\n";
        empty += this.conditionals[index].GetType().Name;
      }
    }
    return empty;
  }

  public override void OnReset()
  {
    if (this.conditionals == null)
      return;
    for (int index = 0; index < this.conditionals.Length; ++index)
    {
      if (this.conditionals[index] != null)
        this.conditionals[index].OnReset();
    }
  }

  public enum ComparisonType
  {
    Sequence,
    Selector,
  }
}
