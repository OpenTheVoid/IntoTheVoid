// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.ExternalBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public abstract class ExternalBehavior : ScriptableObject, IBehavior
{
  [SerializeField]
  private BehaviorSource mBehaviorSource;
  private bool mInitialized;

  public BehaviorSource BehaviorSource
  {
    get => this.mBehaviorSource;
    set => this.mBehaviorSource = value;
  }

  public BehaviorSource GetBehaviorSource() => this.mBehaviorSource;

  public void SetBehaviorSource(BehaviorSource behaviorSource)
  {
    this.mBehaviorSource = behaviorSource;
  }

  public UnityEngine.Object GetObject() => (UnityEngine.Object) this;

  public string GetOwnerName() => this.name;

  public bool Initialized => this.mInitialized;

  public void Init()
  {
    this.CheckForSerialization();
    this.mInitialized = true;
  }

  public SharedVariable GetVariable(string name)
  {
    this.CheckForSerialization();
    return this.mBehaviorSource.GetVariable(name);
  }

  public void SetVariable(string name, SharedVariable item)
  {
    this.CheckForSerialization();
    this.mBehaviorSource.SetVariable(name, item);
  }

  public void SetVariableValue(string name, object value)
  {
    this.GetVariable(name)?.SetValue(value);
  }

  public T FindTask<T>() where T : Task
  {
    this.CheckForSerialization();
    return this.FindTask<T>(this.mBehaviorSource.RootTask);
  }

  private T FindTask<T>(Task task) where T : Task
  {
    if (task.GetType().Equals(typeof (T)))
      return (T) task;
    if (task is ParentTask parentTask && parentTask.Children != null)
    {
      for (int index = 0; index < parentTask.Children.Count; ++index)
      {
        T obj = default (T);
        T task1;
        if ((object) (task1 = this.FindTask<T>(parentTask.Children[index])) != null)
          return task1;
      }
    }
    return default (T);
  }

  public List<T> FindTasks<T>() where T : Task
  {
    this.CheckForSerialization();
    List<T> taskList = new List<T>();
    this.FindTasks<T>(this.mBehaviorSource.RootTask, ref taskList);
    return taskList;
  }

  private void FindTasks<T>(Task task, ref List<T> taskList) where T : Task
  {
    if (typeof (T).IsAssignableFrom(task.GetType()))
      taskList.Add((T) task);
    if (!(task is ParentTask parentTask) || parentTask.Children == null)
      return;
    for (int index = 0; index < parentTask.Children.Count; ++index)
      this.FindTasks<T>(parentTask.Children[index], ref taskList);
  }

  public Task FindTaskWithName(string taskName)
  {
    this.CheckForSerialization();
    return this.FindTaskWithName(taskName, this.mBehaviorSource.RootTask);
  }

  private void CheckForSerialization()
  {
    this.mBehaviorSource.Owner = (IBehavior) this;
    this.mBehaviorSource.CheckForSerialization(false);
  }

  private Task FindTaskWithName(string taskName, Task task)
  {
    if (task.FriendlyName.Equals(taskName))
      return task;
    if (task is ParentTask parentTask && parentTask.Children != null)
    {
      for (int index = 0; index < parentTask.Children.Count; ++index)
      {
        Task taskWithName;
        if ((taskWithName = this.FindTaskWithName(taskName, parentTask.Children[index])) != null)
          return taskWithName;
      }
    }
    return (Task) null;
  }

  public List<Task> FindTasksWithName(string taskName)
  {
    this.CheckForSerialization();
    List<Task> taskList = new List<Task>();
    this.FindTasksWithName(taskName, this.mBehaviorSource.RootTask, ref taskList);
    return taskList;
  }

  private void FindTasksWithName(string taskName, Task task, ref List<Task> taskList)
  {
    if (task.FriendlyName.Equals(taskName))
      taskList.Add(task);
    if (!(task is ParentTask parentTask) || parentTask.Children == null)
      return;
    for (int index = 0; index < parentTask.Children.Count; ++index)
      this.FindTasksWithName(taskName, parentTask.Children[index], ref taskList);
  }

  int IBehavior.GetInstanceID() => this.GetInstanceID();
}
