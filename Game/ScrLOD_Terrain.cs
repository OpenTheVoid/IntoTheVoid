// Decompiled with JetBrains decompiler
// Type: ScrLOD_Terrain
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace.FOptimizing;
using UnityEngine;

#nullable disable
public sealed class ScrLOD_Terrain : ScrLOD_Base
{
  [SerializeField]
  private LODI_Terrain settings;

  public override ILODInstance GetLODInstance() => (ILODInstance) this.settings;

  public ScrLOD_Terrain() => this.settings = new LODI_Terrain();

  public override ScrLOD_Base GetScrLODInstance()
  {
    return (ScrLOD_Base) ScriptableObject.CreateInstance<ScrLOD_Terrain>();
  }

  public override ScrLOD_Base CreateNewScrCopy()
  {
    ScrLOD_Terrain instance = ScriptableObject.CreateInstance<ScrLOD_Terrain>();
    instance.settings = this.settings.GetCopy() as LODI_Terrain;
    return (ScrLOD_Base) instance;
  }

  public override ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    Terrain toOptimize = target as Terrain;
    if (!(bool) (Object) toOptimize)
      toOptimize = target.GetComponentInChildren<Terrain>();
    return (bool) (Object) toOptimize && !optimizer.ContainsComponent((Component) toOptimize) ? new ScriptableLODsController((Optimizer_Base) optimizer, (Component) toOptimize, -1, "Terrain", (ScrLOD_Base) this) : (ScriptableLODsController) null;
  }
}
