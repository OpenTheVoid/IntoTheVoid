// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.NetworkedBehaviorTree
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System;
using System.Collections.Generic;
using System.Reflection;
using TPS.RunTime;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class NetworkedBehaviorTree
{
  public BehaviorTree bt;
  public readonly CODEROR.Scripts.Battle.Multiplayer.AsyncObj<GameObject> AsyncObj = new CODEROR.Scripts.Battle.Multiplayer.AsyncObj<GameObject>();
  private int[] activeIds;
  private Dictionary<int, BehaviorDesigner.Runtime.Tasks.Action> activeNodes = new Dictionary<int, BehaviorDesigner.Runtime.Tasks.Action>();

  public int NetworkedUnitId { private set; get; }

  public NetworkedBehaviorTree(int networkedUnitId)
  {
    this.NetworkedUnitId = networkedUnitId;
    this.InitAfterObjLoad().Forget();
  }

  public void TaskIsInSameParallel(BehaviorDesigner.Runtime.Tasks.Action taskA, BehaviorDesigner.Runtime.Tasks.Action taskB)
  {
  }

  private async UniTaskVoid InitAfterObjLoad()
  {
    GameObject gameObject = await this.AsyncObj.UntilLoadVal();
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    this.bt = gameObject.GetComponent<BehaviorTree>();
  }

  private string LogNodeUseShardVar(BehaviorDesigner.Runtime.Tasks.Action node)
  {
    if (node == null)
      return "";
    List<string> values = new List<string>();
    foreach (FieldInfo field in node.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
    {
      if (typeof (SharedVariable).IsAssignableFrom(field.FieldType))
      {
        SharedVariable sharedVariable = field.GetValue((object) node) as SharedVariable;
        values.Add($"{field.Name}: {(sharedVariable != null ? sharedVariable.ToString() : "null")}");
      }
    }
    return "共享参数: " + string.Join(", ", (IEnumerable<string>) values);
  }

  public async UniTaskVoid AddActiveNode(int id)
  {
    NetworkedBehaviorTree networkedBehaviorTree = this;
    if (!await networkedBehaviorTree.AsyncObj.UntilLoadOk())
      return;
    // ISSUE: reference to a compiler-generated method
    await UniTask.WaitUntil(new Func<bool>(()=>this.bt?.GetBehaviorSource()?.RootTask != null), cancellationToken: Singleton<RoomManagerDemo>.instance.cts.Token);
    BehaviorDesigner.Runtime.Tasks.Action action = networkedBehaviorTree.GetAction(id);
    if (action == null)
      return;
    networkedBehaviorTree.activeNodes[id] = action;
    action.OnAwake();
    action.OnStart();
  }

  public async UniTaskVoid RmActiveNode(int id)
  {
    if (!await this.AsyncObj.UntilLoadOk() || !this.activeNodes.ContainsKey(id))
      return;
    this.activeNodes[id].OnEnd();
    this.activeNodes.Remove(id);
  }

  private BehaviorDesigner.Runtime.Tasks.Action GetAction(int id)
  {
    foreach (BehaviorDesigner.Runtime.Tasks.Action task in this.bt.FindTasks<BehaviorDesigner.Runtime.Tasks.Action>())
    {
      if (task.ReferenceID == id)
        return task;
    }
    return (BehaviorDesigner.Runtime.Tasks.Action) null;
  }

  public async UniTaskVoid TryEnableBehaviorTree()
  {
    NetworkedBehaviorTree networkedBehaviorTree = this;
    if (!await networkedBehaviorTree.AsyncObj.UntilLoadOk())
      return;
    if (networkedBehaviorTree.activeNodes.Count == 0)
    {
      networkedBehaviorTree.ActiveBehaviorTree().Forget();
    }
    else
    {
      // ISSUE: reference to a compiler-generated method
      int num = await UniTask.WhenAny(new UniTask[2]
      {
        UniTask.WaitUntil(new Func<bool>(()=>this.activeNodes.Count == 0), cancellationToken: Singleton<RoomManagerDemo>.instance.cts.Token),
        UniTask.Delay(5000, cancellationToken: Singleton<RoomManagerDemo>.instance.cts.Token)
      });
      networkedBehaviorTree.ActiveBehaviorTree().Forget();
    }
  }

  public async UniTaskVoid ActiveBehaviorTree()
  {
    GameObject gameObject = await this.AsyncObj.UntilLoadVal();
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    Debug.Log((object) "+++++++++++++=激活行为树");
    gameObject.GetComponent<Behavior>().EnableBehavior();
  }

  public async UniTaskVoid DeActiveBehaviorTree()
  {
    GameObject gameObject = await this.AsyncObj.UntilLoadVal();
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    Debug.Log((object) "+++++++++++++=停止行为树");
    gameObject.GetComponent<Behavior>().DisableBehavior();
  }

  public void Update()
  {
    if (!this.AsyncObj.Ok)
      return;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, BehaviorDesigner.Runtime.Tasks.Action> activeNode in this.activeNodes)
    {
      if ((UnityEngine.Object) activeNode.Value.Owner == (UnityEngine.Object) null)
        return;
      TaskStatus taskStatus = activeNode.Value.OnUpdate();
      if (RoomManagerDemo.IsAiOnThisMachine(this.NetworkedUnitId) && taskStatus != TaskStatus.Running)
        intList.Add(activeNode.Key);
    }
    if (!RoomManagerDemo.IsAiOnThisMachine(this.NetworkedUnitId))
      return;
    foreach (int key in intList)
    {
      this.activeNodes[key].OnEnd();
      this.activeNodes.Remove(key);
    }
  }
}
