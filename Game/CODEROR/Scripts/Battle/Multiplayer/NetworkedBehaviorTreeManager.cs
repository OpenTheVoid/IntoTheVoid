// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.NetworkedBehaviorTreeManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class NetworkedBehaviorTreeManager : Singleton<NetworkedBehaviorTreeManager>
{
  private Dictionary<int, NetworkedBehaviorTree> behaviorTrees = new Dictionary<int, NetworkedBehaviorTree>();

  public NetworkedBehaviorTree MkNetworkedBehaviorTree(int networkedUnitId)
  {
    NetworkedBehaviorTree networkedBehaviorTree = new NetworkedBehaviorTree(networkedUnitId);
    this.behaviorTrees[networkedUnitId] = networkedBehaviorTree;
    return networkedBehaviorTree;
  }

  public void RmNetworkedBehaviorTree(int networkedUnitId)
  {
    if (!this.behaviorTrees.ContainsKey(networkedUnitId))
      return;
    this.behaviorTrees.Remove(networkedUnitId);
  }

  public void AddActiveNode(int networkedId, int actionId)
  {
    NetworkedBehaviorTree networkedBehaviorTree;
    if (!this.behaviorTrees.TryGetValue(networkedId, out networkedBehaviorTree))
      return;
    networkedBehaviorTree.AddActiveNode(actionId).Forget();
  }

  public void RmActiveNode(int networkedId, int actionId)
  {
    NetworkedBehaviorTree networkedBehaviorTree;
    if (!this.behaviorTrees.TryGetValue(networkedId, out networkedBehaviorTree))
      return;
    networkedBehaviorTree.RmActiveNode(actionId).Forget();
  }

  public void Stop(int networkedId)
  {
    NetworkedBehaviorTree networkedBehaviorTree;
    if (!this.behaviorTrees.TryGetValue(networkedId, out networkedBehaviorTree))
      return;
    networkedBehaviorTree.DeActiveBehaviorTree().Forget();
  }

  public void Run(int networkedId)
  {
    NetworkedBehaviorTree networkedBehaviorTree;
    if (!this.behaviorTrees.TryGetValue(networkedId, out networkedBehaviorTree))
      return;
    networkedBehaviorTree.TryEnableBehaviorTree().Forget();
  }

  public void Update()
  {
    foreach (KeyValuePair<int, NetworkedBehaviorTree> behaviorTree in this.behaviorTrees)
    {
      behaviorTree.Deconstruct(out int num, out NetworkedBehaviorTree networkedBehaviorTree);
      networkedBehaviorTree.Update();
    }
  }
}
