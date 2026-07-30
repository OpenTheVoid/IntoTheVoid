// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScrLOD_UnityLODGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public sealed class ScrLOD_UnityLODGroup : ScrLOD_Base
{
  [SerializeField]
  private LODI_UnityLOD settings;

  public override ILODInstance GetLODInstance() => (ILODInstance) this.settings;

  public ScrLOD_UnityLODGroup() => this.settings = new LODI_UnityLOD();

  public override ScrLOD_Base GetScrLODInstance()
  {
    return (ScrLOD_Base) ScriptableObject.CreateInstance<ScrLOD_UnityLODGroup>();
  }

  public override ScrLOD_Base CreateNewScrCopy()
  {
    ScrLOD_UnityLODGroup instance = ScriptableObject.CreateInstance<ScrLOD_UnityLODGroup>();
    instance.settings = this.settings.GetCopy() as LODI_UnityLOD;
    return (ScrLOD_Base) instance;
  }

  public override ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    LODGroup toOptimize = target as LODGroup;
    if (!(bool) (Object) toOptimize)
      toOptimize = target.GetComponent<LODGroup>();
    return (bool) (Object) toOptimize && !optimizer.ContainsComponent((Component) toOptimize) ? new ScriptableLODsController((Optimizer_Base) optimizer, (Component) toOptimize, -1, "UnityLODGroup", (ScrLOD_Base) this) : (ScriptableLODsController) null;
  }
}
