// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ParentTask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

public abstract class ParentTask : Task
{
  [SerializeField]
  protected List<Task> children;

  public List<Task> Children
  {
    get => this.children;
    private set => this.children = value;
  }

  public virtual int MaxChildren() => int.MaxValue;

  public virtual bool CanRunParallelChildren() => false;

  public virtual int CurrentChildIndex() => 0;

  public virtual bool CanExecute() => true;

  public virtual TaskStatus Decorate(TaskStatus status) => status;

  public virtual bool CanReevaluate() => false;

  public virtual void OnChildExecuted(TaskStatus childStatus)
  {
  }

  public virtual void OnChildExecuted(int childIndex, TaskStatus childStatus)
  {
  }

  public virtual void OnChildStarted()
  {
  }

  public virtual void OnChildStarted(int childIndex)
  {
  }

  public virtual TaskStatus OverrideStatus(TaskStatus status) => status;

  public virtual TaskStatus OverrideStatus() => TaskStatus.Running;

  public virtual void OnConditionalAbort(int childIndex)
  {
  }

  public override float GetUtility(bool ignoreRefreshRate, out bool inRefreshRate)
  {
    float utility = 0.0f;
    inRefreshRate = false;
    if (this.children != null)
    {
      for (int index = 0; index < this.children.Count; ++index)
      {
        if (this.children[index] != null && !this.children[index].Disabled)
          utility += this.children[index].GetUtility(false, out bool _);
      }
    }
    return utility;
  }

  public override void OnDrawGizmos()
  {
    if (this.children == null)
      return;
    for (int index = 0; index < this.children.Count; ++index)
    {
      if (this.children[index] != null && !this.children[index].Disabled)
        this.children[index].OnDrawGizmos();
    }
  }

  public void AddChild(Task child, int index)
  {
    if (this.children == null)
      this.children = new List<Task>();
    this.children.Insert(index, child);
  }

  public void ReplaceAddChild(Task child, int index)
  {
    if (this.children != null && index < this.children.Count)
      this.children[index] = child;
    else
      this.AddChild(child, index);
  }
}
