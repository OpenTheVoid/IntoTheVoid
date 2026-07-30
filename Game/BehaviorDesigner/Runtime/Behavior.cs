// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Behavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.CustomData;
using BehaviorDesigner.Runtime.Tasks;
using CODEROR.Scripts.Battle.Multiplayer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public abstract class Behavior : MonoBehaviour, IBehavior
{
  [SerializeField]
  [UnityEngine.Tooltip("If true, the behavior tree will start running when the component is enabled.")]
  private bool startWhenEnabled = true;
  [SerializeField]
  [UnityEngine.Tooltip("Specifies if the behavior tree should load in a separate thread.Because Unity does not allow for API calls to be made on worker threads this option should be disabled if you are using property mappingsfor the shared variables.")]
  private bool asynchronousLoad;
  [SerializeField]
  [UnityEngine.Tooltip("If true, the behavior tree will pause when the component is disabled. If false, the behavior tree will end.")]
  private bool pauseWhenDisabled;
  [SerializeField]
  [UnityEngine.Tooltip("If true, the behavior tree will restart from the beginning when it has completed execution. If false, the behavior tree will end.")]
  private bool restartWhenComplete;
  [SerializeField]
  [UnityEngine.Tooltip("Used for debugging. If enabled, the behavior tree will output any time a task status changes, such as it starting or stopping.")]
  private bool logTaskChanges;
  [SerializeField]
  [UnityEngine.Tooltip("A numerical grouping of behavior trees. Can be used to easily find behavior trees.")]
  private int group;
  [SerializeField]
  [UnityEngine.Tooltip("If true, the variables and task public variables will be reset to their original values when the tree restarts.")]
  private bool resetValuesOnRestart;
  [SerializeField]
  [UnityEngine.Tooltip("A field to specify the external behavior tree that should be run when this behavior tree starts.")]
  private ExternalBehavior externalBehavior;
  private bool hasInheritedVariables;
  [SerializeField]
  private BehaviorSource mBehaviorSource;
  private bool isPaused;
  private TaskStatus executionStatus;
  private bool initialized;
  private Dictionary<Task, Dictionary<string, object>> defaultValues;
  private Dictionary<SharedVariable, object> defaultVariableValues;
  private bool[] hasEvent = new bool[12];
  private Dictionary<string, List<TaskCoroutine>> activeTaskCoroutines;
  private Dictionary<System.Type, Dictionary<string, Delegate>> eventTable;
  private List<Task> _activeTasks = new List<Task>();
  private List<HMEvaluator> _activeHMEvaluator = new List<HMEvaluator>();
  private int _curFrame;
  private Dictionary<int, float> _DistancePerFrameCache = new Dictionary<int, float>();
  private Dictionary<Task, HashSet<Task>> _childrenCache = new Dictionary<Task, HashSet<Task>>();
  private Dictionary<Task, HMUtilitySelector> parentDic = new Dictionary<Task, HMUtilitySelector>();

  public bool StartWhenEnabled
  {
    get => this.startWhenEnabled;
    set => this.startWhenEnabled = value;
  }

  public bool AsynchronousLoad
  {
    get => this.asynchronousLoad;
    set => this.asynchronousLoad = value;
  }

  public bool PauseWhenDisabled
  {
    get => this.pauseWhenDisabled;
    set => this.pauseWhenDisabled = value;
  }

  public bool RestartWhenComplete
  {
    get => this.restartWhenComplete;
    set => this.restartWhenComplete = value;
  }

  public bool LogTaskChanges
  {
    get => this.logTaskChanges;
    set => this.logTaskChanges = value;
  }

  public int Group
  {
    get => this.group;
    set => this.group = value;
  }

  public bool ResetValuesOnRestart
  {
    get => this.resetValuesOnRestart;
    set => this.resetValuesOnRestart = value;
  }

  public ExternalBehavior ExternalBehavior
  {
    get => this.externalBehavior;
    set
    {
      if ((UnityEngine.Object) this.externalBehavior == (UnityEngine.Object) value)
        return;
      if ((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null)
        BehaviorManager.instance.DisableBehavior(this);
      if ((UnityEngine.Object) value != (UnityEngine.Object) null && value.Initialized)
      {
        List<SharedVariable> allVariables = this.mBehaviorSource.GetAllVariables();
        this.mBehaviorSource = value.BehaviorSource;
        this.mBehaviorSource.HasSerialized = true;
        if (allVariables != null)
        {
          for (int index = 0; index < allVariables.Count; ++index)
          {
            if (allVariables[index] != null)
              this.mBehaviorSource.SetVariable(allVariables[index].Name, allVariables[index]);
          }
        }
      }
      else
      {
        this.mBehaviorSource.HasSerialized = false;
        this.hasInheritedVariables = false;
      }
      this.initialized = false;
      this.externalBehavior = value;
      if (!this.startWhenEnabled)
        return;
      this.EnableBehavior();
    }
  }

  public bool HasInheritedVariables
  {
    get => this.hasInheritedVariables;
    set => this.hasInheritedVariables = value;
  }

  public string BehaviorName
  {
    get => this.mBehaviorSource.behaviorName;
    set => this.mBehaviorSource.behaviorName = value;
  }

  public string BehaviorDescription
  {
    get => this.mBehaviorSource.behaviorDescription;
    set => this.mBehaviorSource.behaviorDescription = value;
  }

  public BehaviorSource GetBehaviorSource() => this.mBehaviorSource;

  public void SetBehaviorSource(BehaviorSource behaviorSource)
  {
    this.mBehaviorSource = behaviorSource;
  }

  public UnityEngine.Object GetObject() => (UnityEngine.Object) this;

  public string GetOwnerName() => this.gameObject.name;

  public TaskStatus ExecutionStatus
  {
    get => this.executionStatus;
    set => this.executionStatus = value;
  }

  public bool[] HasEvent => this.hasEvent;

  public event Behavior.BehaviorHandler OnBehaviorStart;

  public event Behavior.BehaviorHandler OnBehaviorRestart;

  public event Behavior.BehaviorHandler OnBehaviorEnd;

  public Behavior() => this.mBehaviorSource = new BehaviorSource((IBehavior) this);

  public void Start()
  {
    if (!this.startWhenEnabled)
      return;
    this.EnableBehavior();
  }

  private bool TaskContainsMethod(string methodName, Task task)
  {
    if (task == null)
      return false;
    MethodInfo method = task.GetType().GetMethod(methodName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    if (method != (MethodInfo) null && method.DeclaringType.IsAssignableFrom(task.GetType()))
      return true;
    if (task is ParentTask)
    {
      ParentTask parentTask = task as ParentTask;
      if (parentTask.Children != null)
      {
        for (int index = 0; index < parentTask.Children.Count; ++index)
        {
          if (this.TaskContainsMethod(methodName, parentTask.Children[index]))
            return true;
        }
      }
    }
    return false;
  }

  public void EnableBehavior()
  {
    Behavior.CreateBehaviorManager();
    if (!((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.EnableBehavior(this);
  }

  public void DisableBehavior()
  {
    if (!((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.DisableBehavior(this, this.pauseWhenDisabled);
    this.isPaused = this.pauseWhenDisabled;
  }

  public void DisableBehavior(bool pause)
  {
    if (!((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.DisableBehavior(this, pause);
    this.isPaused = pause;
  }

  public void OnEnable()
  {
    if ((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null && this.isPaused)
    {
      BehaviorManager.instance.EnableBehavior(this);
      this.isPaused = false;
    }
    else
    {
      if (!this.startWhenEnabled || !this.initialized)
        return;
      this.EnableBehavior();
    }
  }

  public void OnDisable() => this.DisableBehavior();

  public void OnDestroy()
  {
    foreach (KeyValuePair<Task, HashSet<Task>> keyValuePair in this._childrenCache)
      IHashSetPool<Task>.Release(keyValuePair.Value);
    this._childrenCache.Clear();
    if (!((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.DestroyBehavior(this);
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
    SharedVariable variable = this.GetVariable(name);
    if (variable != null)
    {
      if (value is SharedVariable)
      {
        SharedVariable sharedVariable = value as SharedVariable;
        if (!string.IsNullOrEmpty(sharedVariable.PropertyMapping))
        {
          variable.PropertyMapping = sharedVariable.PropertyMapping;
          variable.PropertyMappingOwner = sharedVariable.PropertyMappingOwner;
          variable.InitializePropertyMapping(this.mBehaviorSource);
        }
        else
          variable.SetValue(sharedVariable.GetValue());
      }
      else
        variable.SetValue(value);
    }
    else
    {
      if (!(value is SharedVariable))
        return;
      SharedVariable sharedVariable = value as SharedVariable;
      SharedVariable instance = TaskUtility.CreateInstance(sharedVariable.GetType()) as SharedVariable;
      instance.Name = sharedVariable.Name;
      instance.IsShared = sharedVariable.IsShared;
      instance.IsGlobal = sharedVariable.IsGlobal;
      if (!string.IsNullOrEmpty(sharedVariable.PropertyMapping))
      {
        instance.PropertyMapping = sharedVariable.PropertyMapping;
        instance.PropertyMappingOwner = sharedVariable.PropertyMappingOwner;
        instance.InitializePropertyMapping(this.mBehaviorSource);
      }
      else
        instance.SetValue(sharedVariable.GetValue());
      this.mBehaviorSource.SetVariable(name, instance);
    }
  }

  public List<SharedVariable> GetAllVariables()
  {
    this.CheckForSerialization();
    return this.mBehaviorSource.GetAllVariables();
  }

  public void CheckForSerialization() => this.CheckForSerialization(false);

  public void CheckForSerialization(bool forceSerialization)
  {
    if ((UnityEngine.Object) this.externalBehavior != (UnityEngine.Object) null)
    {
      List<SharedVariable> sharedVariableList = (List<SharedVariable>) null;
      if (!this.hasInheritedVariables && !this.externalBehavior.Initialized)
      {
        this.mBehaviorSource.CheckForSerialization(false);
        sharedVariableList = this.mBehaviorSource.GetAllVariables();
        this.hasInheritedVariables = true;
        forceSerialization = true;
      }
      this.externalBehavior.BehaviorSource.Owner = (IBehavior) this.ExternalBehavior;
      this.externalBehavior.BehaviorSource.CheckForSerialization(forceSerialization, this.GetBehaviorSource());
      this.externalBehavior.BehaviorSource.EntryTask = this.mBehaviorSource.EntryTask;
      if (sharedVariableList == null)
        return;
      for (int index = 0; index < sharedVariableList.Count; ++index)
      {
        if (sharedVariableList[index] != null)
          this.mBehaviorSource.SetVariable(sharedVariableList[index].Name, sharedVariableList[index]);
      }
    }
    else
      this.mBehaviorSource.CheckForSerialization(false);
  }

  public void OnCollisionEnter(Collision collision)
  {
    if (!this.hasEvent[0] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnCollisionEnter(collision, this);
  }

  public void OnCollisionExit(Collision collision)
  {
    if (!this.hasEvent[1] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnCollisionExit(collision, this);
  }

  public void OnTriggerEnter(Collider other)
  {
    if (!this.hasEvent[2] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnTriggerEnter(other, this);
  }

  public void OnTriggerExit(Collider other)
  {
    if (!this.hasEvent[3] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnTriggerExit(other, this);
  }

  public void OnCollisionEnter2D(Collision2D collision)
  {
    if (!this.hasEvent[4] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnCollisionEnter2D(collision, this);
  }

  public void OnCollisionExit2D(Collision2D collision)
  {
    if (!this.hasEvent[5] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnCollisionExit2D(collision, this);
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    if (!this.hasEvent[6] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnTriggerEnter2D(other, this);
  }

  public void OnTriggerExit2D(Collider2D other)
  {
    if (!this.hasEvent[7] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnTriggerExit2D(other, this);
  }

  public void OnControllerColliderHit(ControllerColliderHit hit)
  {
    if (!this.hasEvent[8] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnControllerColliderHit(hit, this);
  }

  public void OnAnimatorIK()
  {
    if (!this.hasEvent[11] || !((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null))
      return;
    BehaviorManager.instance.BehaviorOnAnimatorIK(this);
  }

  public void Tick()
  {
    if (this._activeTasks.Count > 0)
      this._activeTasks.Clear();
    if (this._activeHMEvaluator.Count > 0)
      this._activeHMEvaluator.Clear();
    ++this._curFrame;
    this.ClearCache();
  }

  private void ClearCache() => this._DistancePerFrameCache.Clear();

  public List<Task> GetActiveTask()
  {
    if ((UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null)
      return (List<Task>) null;
    if (this._activeTasks.Count > 0)
      return this._activeTasks;
    BehaviorManager.instance.GetActiveTasks(this, ref this._activeTasks);
    return this._activeTasks;
  }

  public float GetDistanceConsiderationResult(
    CustomStrategy.DistanceConsideration consideration,
    Task task,
    ConsiderationData considertion)
  {
    float considerationResult1;
    if (this._DistancePerFrameCache.TryGetValue(this._curFrame, out considerationResult1))
      return considerationResult1;
    float considerationResult2 = consideration.CalValue(task, considertion);
    this._DistancePerFrameCache[this._curFrame] = considerationResult2;
    return considerationResult2;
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

  public List<T> FindTasks<T>(Task parentTask = null) where T : Task
  {
    this.CheckForSerialization();
    return this._FindTasks<T>(parentTask);
  }

  private List<T> _FindTasks<T>(Task parentTask = null) where T : Task
  {
    if (parentTask == null)
      parentTask = this.mBehaviorSource.RootTask;
    List<T> taskList = IPool<T>.Get();
    this.FindTasks<T>(parentTask, ref taskList);
    return taskList;
  }

  public bool CheckIsChild(Task rootTask, Task childTask)
  {
    if (rootTask == null || childTask == null)
      return false;
    if (rootTask == childTask)
      return true;
    HashSet<Task> taskSet;
    if (this._childrenCache.TryGetValue(rootTask, out taskSet))
      return taskSet.Contains(childTask);
    taskSet = IHashSetPool<Task>.Get();
    this._childrenCache[rootTask] = taskSet;
    if (!(rootTask is ParentTask parentTask))
      return false;
    List<Task> children = parentTask.Children;
    if (children == null || children.Count == 0)
      return false;
    for (int index = 0; index < children.Count; ++index)
    {
      Task rootTask1 = children[index];
      taskSet.Add(rootTask1);
      if (rootTask1 == childTask || this.CheckIsChild(rootTask1, childTask))
        return true;
    }
    return false;
  }

  public HMUtilitySelector GetHmUtilitySelectorParentTask(Task task)
  {
    HMUtilitySelector parentTask;
    if (!this.parentDic.TryGetValue(task, out parentTask))
    {
      parentTask = this.GetParentTask<HMUtilitySelector>(task);
      this.parentDic[task] = parentTask;
    }
    return parentTask;
  }

  public T GetParentTask<T>(Task task) where T : ParentTask
  {
    List<T> tasks = this.FindTasks<T>();
    if (tasks == null)
      return default (T);
    T parentTask = default (T);
    for (int index = 0; index < tasks.Count; ++index)
    {
      if (tasks[index].Children.Contains(task))
      {
        parentTask = tasks[index];
        break;
      }
    }
    IPool<T>.Release(tasks);
    return parentTask;
  }

  private void FindTasks<T>(Task task, ref List<T> taskList) where T : Task
  {
    if (task == null)
      return;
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

  public List<HMEvaluator> GetActiveHMEvaluatorTask()
  {
    if ((UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null)
      return (List<HMEvaluator>) null;
    if (this._activeHMEvaluator.Count > 0)
      return this._activeHMEvaluator;
    BehaviorManager.instance.GetActiveHMEvaluatorTasks(this, ref this._activeHMEvaluator);
    return this._activeHMEvaluator;
  }

  public List<Task> GetActiveTask<T>() where T : Task
  {
    return (UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null ? (List<Task>) null : BehaviorManager.instance.GetActiveTasks<T>(this);
  }

  public Coroutine StartTaskCoroutine(Task task, string methodName)
  {
    MethodInfo method = task.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    if (method == (MethodInfo) null)
    {
      Debug.LogError((object) $"Unable to start coroutine {methodName}: method not found");
      return (Coroutine) null;
    }
    if (this.activeTaskCoroutines == null)
      this.activeTaskCoroutines = new Dictionary<string, List<TaskCoroutine>>();
    TaskCoroutine taskCoroutine = new TaskCoroutine(this, (IEnumerator) method.Invoke((object) task, new object[0]), methodName);
    if (this.activeTaskCoroutines.ContainsKey(methodName))
    {
      List<TaskCoroutine> activeTaskCoroutine = this.activeTaskCoroutines[methodName];
      activeTaskCoroutine.Add(taskCoroutine);
      this.activeTaskCoroutines[methodName] = activeTaskCoroutine;
    }
    else
      this.activeTaskCoroutines.Add(methodName, new List<TaskCoroutine>()
      {
        taskCoroutine
      });
    return taskCoroutine.Coroutine;
  }

  public Coroutine StartTaskCoroutine(Task task, string methodName, object value)
  {
    MethodInfo method = task.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    if (method == (MethodInfo) null)
    {
      Debug.LogError((object) $"Unable to start coroutine {methodName}: method not found");
      return (Coroutine) null;
    }
    if (this.activeTaskCoroutines == null)
      this.activeTaskCoroutines = new Dictionary<string, List<TaskCoroutine>>();
    TaskCoroutine taskCoroutine = new TaskCoroutine(this, (IEnumerator) method.Invoke((object) task, new object[1]
    {
      value
    }), methodName);
    if (this.activeTaskCoroutines.ContainsKey(methodName))
    {
      List<TaskCoroutine> activeTaskCoroutine = this.activeTaskCoroutines[methodName];
      activeTaskCoroutine.Add(taskCoroutine);
      this.activeTaskCoroutines[methodName] = activeTaskCoroutine;
    }
    else
      this.activeTaskCoroutines.Add(methodName, new List<TaskCoroutine>()
      {
        taskCoroutine
      });
    return taskCoroutine.Coroutine;
  }

  public void StopTaskCoroutine(string methodName)
  {
    if (!this.activeTaskCoroutines.ContainsKey(methodName))
      return;
    List<TaskCoroutine> activeTaskCoroutine = this.activeTaskCoroutines[methodName];
    for (int index = 0; index < activeTaskCoroutine.Count; ++index)
      activeTaskCoroutine[index].Stop();
  }

  public void StopAllTaskCoroutines()
  {
    this.StopAllCoroutines();
    if (this.activeTaskCoroutines == null)
      return;
    foreach (KeyValuePair<string, List<TaskCoroutine>> activeTaskCoroutine in this.activeTaskCoroutines)
    {
      List<TaskCoroutine> taskCoroutineList = activeTaskCoroutine.Value;
      for (int index = 0; index < taskCoroutineList.Count; ++index)
        taskCoroutineList[index].Stop();
    }
  }

  public void TaskCoroutineEnded(TaskCoroutine taskCoroutine, string coroutineName)
  {
    if (!this.activeTaskCoroutines.ContainsKey(coroutineName))
      return;
    List<TaskCoroutine> activeTaskCoroutine = this.activeTaskCoroutines[coroutineName];
    if (activeTaskCoroutine.Count == 1)
    {
      this.activeTaskCoroutines.Remove(coroutineName);
    }
    else
    {
      activeTaskCoroutine.Remove(taskCoroutine);
      this.activeTaskCoroutines[coroutineName] = activeTaskCoroutine;
    }
  }

  public void OnBehaviorStarted()
  {
    if (!this.initialized)
    {
      for (int index = 0; index < 12; ++index)
        this.hasEvent[index] = this.TaskContainsMethod(((Behavior.EventTypes) index).ToString(), this.mBehaviorSource.RootTask);
      this.initialized = true;
    }
    if (this.OnBehaviorStart == null)
      return;
    this.OnBehaviorStart(this);
  }

  public void OnBehaviorRestarted()
  {
    if (this.OnBehaviorRestart == null)
      return;
    this.OnBehaviorRestart(this);
  }

  public void OnBehaviorEnded()
  {
    if (this.OnBehaviorEnd == null)
      return;
    this.OnBehaviorEnd(this);
  }

  private void RegisterEvent(string name, Delegate handler)
  {
    if (this.eventTable == null)
      this.eventTable = new Dictionary<System.Type, Dictionary<string, Delegate>>();
    Dictionary<string, Delegate> dictionary;
    if (!this.eventTable.TryGetValue(handler.GetType(), out dictionary))
    {
      dictionary = new Dictionary<string, Delegate>();
      this.eventTable.Add(handler.GetType(), dictionary);
    }
    Delegate a;
    if (dictionary.TryGetValue(name, out a))
      dictionary[name] = Delegate.Combine(a, handler);
    else
      dictionary.Add(name, handler);
  }

  public void RegisterEvent(string name, System.Action handler)
  {
    this.RegisterEvent(name, (Delegate) handler);
  }

  public void RegisterEvent<T>(string name, Action<T> handler)
  {
    this.RegisterEvent(name, (Delegate) handler);
  }

  public void RegisterEvent<T, U>(string name, Action<T, U> handler)
  {
    this.RegisterEvent(name, (Delegate) handler);
  }

  public void RegisterEvent<T, U, V>(string name, Action<T, U, V> handler)
  {
    this.RegisterEvent(name, (Delegate) handler);
  }

  private Delegate GetDelegate(string name, System.Type type)
  {
    Dictionary<string, Delegate> dictionary;
    Delegate @delegate;
    return this.eventTable != null && this.eventTable.TryGetValue(type, out dictionary) && dictionary.TryGetValue(name, out @delegate) ? @delegate : (Delegate) null;
  }

  public void SendEvent(string name)
  {
    if (!(this.GetDelegate(name, typeof (System.Action)) is System.Action action))
      return;
    action();
  }

  public void SendEvent<T>(string name, T arg1)
  {
    if (!(this.GetDelegate(name, typeof (Action<T>)) is Action<T> action))
      return;
    action(arg1);
  }

  public void SendEvent<T, U>(string name, T arg1, U arg2)
  {
    if (!(this.GetDelegate(name, typeof (Action<T, U>)) is Action<T, U> action))
      return;
    action(arg1, arg2);
  }

  public void SendEvent<T, U, V>(string name, T arg1, U arg2, V arg3)
  {
    if (!(this.GetDelegate(name, typeof (Action<T, U, V>)) is Action<T, U, V> action))
      return;
    action(arg1, arg2, arg3);
  }

  private void UnregisterEvent(string name, Delegate handler)
  {
    Dictionary<string, Delegate> dictionary;
    Delegate source;
    if (this.eventTable == null || !this.eventTable.TryGetValue(handler.GetType(), out dictionary) || !dictionary.TryGetValue(name, out source))
      return;
    dictionary[name] = Delegate.Remove(source, handler);
  }

  public void UnregisterEvent(string name, System.Action handler)
  {
    this.UnregisterEvent(name, (Delegate) handler);
  }

  public void UnregisterEvent<T>(string name, Action<T> handler)
  {
    this.UnregisterEvent(name, (Delegate) handler);
  }

  public void UnregisterEvent<T, U>(string name, Action<T, U> handler)
  {
    this.UnregisterEvent(name, (Delegate) handler);
  }

  public void UnregisterEvent<T, U, V>(string name, Action<T, U, V> handler)
  {
    this.UnregisterEvent(name, (Delegate) handler);
  }

  public void SaveResetValues()
  {
    if (this.defaultValues == null)
    {
      this.CheckForSerialization();
      this.defaultValues = new Dictionary<Task, Dictionary<string, object>>();
      this.defaultVariableValues = new Dictionary<SharedVariable, object>();
      this.SaveValues();
    }
    else
      this.ResetValues();
  }

  private void SaveValues()
  {
    List<SharedVariable> allVariables = this.mBehaviorSource.GetAllVariables();
    if (allVariables != null)
    {
      for (int index = 0; index < allVariables.Count; ++index)
        this.defaultVariableValues.Add(allVariables[index], allVariables[index].GetValue());
    }
    this.SaveValue(this.mBehaviorSource.RootTask);
  }

  private void SaveValue(Task task)
  {
    if (task == null)
      return;
    FieldInfo[] publicFields = TaskUtility.GetPublicFields(task.GetType());
    Dictionary<string, object> dictionary = new Dictionary<string, object>();
    for (int index = 0; index < publicFields.Length; ++index)
    {
      object obj = publicFields[index].GetValue((object) task);
      if (obj is SharedVariable)
      {
        SharedVariable sharedVariable = obj as SharedVariable;
        if (sharedVariable.IsGlobal || sharedVariable.IsShared)
          continue;
      }
      dictionary.Add(publicFields[index].Name, publicFields[index].GetValue((object) task));
    }
    this.defaultValues.Add(task, dictionary);
    if (!(task is ParentTask))
      return;
    ParentTask parentTask = task as ParentTask;
    if (parentTask.Children == null)
      return;
    for (int index = 0; index < parentTask.Children.Count; ++index)
      this.SaveValue(parentTask.Children[index]);
  }

  private void ResetValues()
  {
    foreach (KeyValuePair<SharedVariable, object> defaultVariableValue in this.defaultVariableValues)
      this.SetVariableValue(defaultVariableValue.Key.Name, defaultVariableValue.Value);
    this.ResetValue(this.mBehaviorSource.RootTask);
  }

  private void ResetValue(Task task)
  {
    Dictionary<string, object> dictionary;
    if (task == null || !this.defaultValues.TryGetValue(task, out dictionary))
      return;
    foreach (KeyValuePair<string, object> keyValuePair in dictionary)
    {
      FieldInfo field = task.GetType().GetField(keyValuePair.Key);
      if (field != (FieldInfo) null)
        field.SetValue((object) task, keyValuePair.Value);
    }
    if (!(task is ParentTask))
      return;
    ParentTask parentTask = task as ParentTask;
    if (parentTask.Children == null)
      return;
    for (int index = 0; index < parentTask.Children.Count; ++index)
      this.ResetValue(parentTask.Children[index]);
  }

  public override string ToString() => this.mBehaviorSource.ToString();

  public static BehaviorManager CreateBehaviorManager()
  {
    if (!((UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null) || !Application.isPlaying)
      return (BehaviorManager) null;
    GameObject gameObject = new GameObject();
    gameObject.name = "Behavior Manager";
    return gameObject.AddComponent<BehaviorManager>();
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    Behavior[] objectsOfType = UnityEngine.Object.FindObjectsOfType<Behavior>();
    if (objectsOfType == null)
      return;
    for (int index = 0; index < objectsOfType.Length; ++index)
      objectsOfType[index].mBehaviorSource.HasSerialized = false;
  }

  public void DirtyVariable(SharedVariable variable)
  {
    if (!RoomManagerDemo.IsInRoom)
      return;
    int networkedId = Singleton<RoomManagerDemo>.GetInstance().GetNetworkedId(this.gameObject);
    if (!RoomManagerDemo.IsAiOnThisMachine(networkedId))
      return;
    string name = variable.Name;
    if (string.IsNullOrEmpty(name))
      return;
    object obj = variable.GetValue();
    RoomManagerDemo.SendSharedVar(networkedId, name, obj);
  }

  int IBehavior.GetInstanceID() => this.GetInstanceID();

  public enum EventTypes
  {
    OnCollisionEnter,
    OnCollisionExit,
    OnTriggerEnter,
    OnTriggerExit,
    OnCollisionEnter2D,
    OnCollisionExit2D,
    OnTriggerEnter2D,
    OnTriggerExit2D,
    OnControllerColliderHit,
    OnLateUpdate,
    OnFixedUpdate,
    OnAnimatorIK,
    None,
  }

  public delegate void BehaviorHandler(Behavior behavior);
}
