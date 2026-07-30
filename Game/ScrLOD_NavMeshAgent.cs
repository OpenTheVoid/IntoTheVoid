// Decompiled with JetBrains decompiler
// Type: ScrLOD_NavMeshAgent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace.FOptimizing;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
public sealed class ScrLOD_NavMeshAgent : ScrLOD_Base
{
  [SerializeField]
  private LODI_NavMeshAgent settings;

  public override ILODInstance GetLODInstance() => (ILODInstance) this.settings;

  public ScrLOD_NavMeshAgent() => this.settings = new LODI_NavMeshAgent();

  public override ScrLOD_Base GetScrLODInstance()
  {
    return (ScrLOD_Base) ScriptableObject.CreateInstance<ScrLOD_NavMeshAgent>();
  }

  public override ScrLOD_Base CreateNewScrCopy()
  {
    ScrLOD_NavMeshAgent instance = ScriptableObject.CreateInstance<ScrLOD_NavMeshAgent>();
    instance.settings = this.settings.GetCopy() as LODI_NavMeshAgent;
    return (ScrLOD_Base) instance;
  }

  public override ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    NavMeshAgent toOptimize = target as NavMeshAgent;
    if (!(bool) (Object) toOptimize)
      toOptimize = target.GetComponentInChildren<NavMeshAgent>();
    return (bool) (Object) toOptimize && !optimizer.ContainsComponent((Component) toOptimize) ? new ScriptableLODsController((Optimizer_Base) optimizer, (Component) toOptimize, -1, "NavMeshAgent", (ScrLOD_Base) this) : (ScriptableLODsController) null;
  }
}
