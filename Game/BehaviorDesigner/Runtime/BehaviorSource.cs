// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.BehaviorSource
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
public class BehaviorSource : IVariableSource
{
  public string behaviorName = "Behavior";
  public string behaviorDescription = "";
  private int behaviorID = -1;
  private Task mEntryTask;
  private Task mRootTask;
  private List<Task> mDetachedTasks;
  private List<SharedVariable> mVariables;
  private Dictionary<string, int> mSharedVariableIndex;
  [NonSerialized]
  private bool mHasSerialized;
  [SerializeField]
  private TaskSerializationData mTaskData;
  [SerializeField]
  private IBehavior mOwner;

  public int BehaviorID
  {
    get => this.behaviorID;
    set => this.behaviorID = value;
  }

  public Task EntryTask
  {
    get => this.mEntryTask;
    set => this.mEntryTask = value;
  }

  public Task RootTask
  {
    get => this.mRootTask;
    set => this.mRootTask = value;
  }

  public List<Task> DetachedTasks
  {
    get => this.mDetachedTasks;
    set => this.mDetachedTasks = value;
  }

  public List<SharedVariable> Variables
  {
    get => this.mVariables;
    set
    {
      this.mVariables = value;
      this.UpdateVariablesIndex();
    }
  }

  public bool HasSerialized
  {
    get => this.mHasSerialized;
    set => this.mHasSerialized = value;
  }

  public TaskSerializationData TaskData
  {
    get => this.mTaskData;
    set => this.mTaskData = value;
  }

  public IBehavior Owner
  {
    get => this.mOwner;
    set => this.mOwner = value;
  }

  public BehaviorSource()
  {
  }

  public BehaviorSource(IBehavior owner) => this.Initialize(owner);

  public void Initialize(IBehavior owner) => this.mOwner = owner;

  public void Save(Task entryTask, Task rootTask, List<Task> detachedTasks)
  {
    this.mEntryTask = entryTask;
    this.mRootTask = rootTask;
    this.mDetachedTasks = detachedTasks;
  }

  public void Load(out Task entryTask, out Task rootTask, out List<Task> detachedTasks)
  {
    entryTask = this.mEntryTask;
    rootTask = this.mRootTask;
    detachedTasks = this.mDetachedTasks;
  }

  public bool CheckForSerialization(bool force, BehaviorSource behaviorSource = null)
  {
    bool flag = behaviorSource != null ? behaviorSource.HasSerialized : this.HasSerialized;
    if (this.mTaskData == null || !(!flag | force))
      return false;
    if (behaviorSource != null)
      behaviorSource.HasSerialized = true;
    else
      this.HasSerialized = true;
    if (!string.IsNullOrEmpty(this.mTaskData.JSONSerialization))
      JSONDeserialization.Load(this.mTaskData, behaviorSource == null ? this : behaviorSource);
    else
      BinaryDeserialization.Load(this.mTaskData, behaviorSource == null ? this : behaviorSource);
    return true;
  }

  public SharedVariable GetVariable(string name)
  {
    if (name == null)
      return (SharedVariable) null;
    this.CheckForSerialization(false);
    if (this.mVariables != null)
    {
      if (this.mSharedVariableIndex == null || this.mSharedVariableIndex.Count != this.mVariables.Count)
        this.UpdateVariablesIndex();
      int index;
      if (this.mSharedVariableIndex.TryGetValue(name, out index))
        return this.mVariables[index];
    }
    return (SharedVariable) null;
  }

  public List<SharedVariable> GetAllVariables()
  {
    this.CheckForSerialization(false);
    return this.mVariables;
  }

  public void SetVariable(string name, SharedVariable sharedVariable)
  {
    if (this.mVariables == null)
      this.mVariables = new List<SharedVariable>();
    else if (this.mSharedVariableIndex == null)
      this.UpdateVariablesIndex();
    sharedVariable.Name = name;
    int index;
    if (this.mSharedVariableIndex != null && this.mSharedVariableIndex.TryGetValue(name, out index))
    {
      SharedVariable mVariable = this.mVariables[index];
      if (!mVariable.GetType().Equals(typeof (SharedVariable)) && !mVariable.GetType().Equals(sharedVariable.GetType()))
        Debug.LogError((object) $"Error: Unable to set SharedVariable {name} - the variable type {mVariable.GetType()} does not match the existing type {sharedVariable.GetType()}");
      else if (!string.IsNullOrEmpty(sharedVariable.PropertyMapping))
      {
        mVariable.PropertyMappingOwner = sharedVariable.PropertyMappingOwner;
        mVariable.PropertyMapping = sharedVariable.PropertyMapping;
        mVariable.InitializePropertyMapping(this);
      }
      else
        mVariable.SetValue(sharedVariable.GetValue());
    }
    else
    {
      this.mVariables.Add(sharedVariable);
      this.UpdateVariablesIndex();
    }
  }

  public void UpdateVariableName(SharedVariable sharedVariable, string name)
  {
    this.CheckForSerialization(false);
    sharedVariable.Name = name;
    this.UpdateVariablesIndex();
  }

  public void SetAllVariables(List<SharedVariable> variables)
  {
    this.mVariables = variables;
    this.UpdateVariablesIndex();
  }

  private void UpdateVariablesIndex()
  {
    if (this.mVariables == null)
    {
      if (this.mSharedVariableIndex == null)
        return;
      this.mSharedVariableIndex = (Dictionary<string, int>) null;
    }
    else
    {
      if (this.mSharedVariableIndex == null)
        this.mSharedVariableIndex = new Dictionary<string, int>(this.mVariables.Count);
      else
        this.mSharedVariableIndex.Clear();
      for (int index = 0; index < this.mVariables.Count; ++index)
      {
        if (this.mVariables[index] != null)
          this.mSharedVariableIndex.Add(this.mVariables[index].Name, index);
      }
    }
  }

  public override string ToString()
  {
    if (this.mOwner == null || this.mOwner.GetObject() == (UnityEngine.Object) null)
      return this.behaviorName;
    return string.IsNullOrEmpty(this.behaviorName) ? this.Owner.GetOwnerName() : $"{this.Owner.GetOwnerName()} - {this.behaviorName}";
  }
}
