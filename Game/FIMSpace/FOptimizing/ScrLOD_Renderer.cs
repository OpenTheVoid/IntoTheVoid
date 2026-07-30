// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScrLOD_Renderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public sealed class ScrLOD_Renderer : ScrLOD_Base
{
  [SerializeField]
  private LODI_Renderer settings;

  public override ILODInstance GetLODInstance() => (ILODInstance) this.settings;

  public ScrLOD_Renderer() => this.settings = new LODI_Renderer();

  public override ScrLOD_Base GetScrLODInstance()
  {
    return (ScrLOD_Base) ScriptableObject.CreateInstance<ScrLOD_Renderer>();
  }

  public override ScrLOD_Base CreateNewScrCopy()
  {
    ScrLOD_Renderer instance = ScriptableObject.CreateInstance<ScrLOD_Renderer>();
    instance.settings = this.settings.GetCopy() as LODI_Renderer;
    return (ScrLOD_Base) instance;
  }

  public override ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    Renderer toOptimize = target as Renderer;
    if (!(bool) (Object) toOptimize)
      toOptimize = target.GetComponent<Renderer>();
    return (bool) (Object) toOptimize && !optimizer.ContainsComponent((Component) toOptimize) ? new ScriptableLODsController((Optimizer_Base) optimizer, (Component) toOptimize, -1, "MeshRenderer", (ScrLOD_Base) this) : (ScriptableLODsController) null;
  }
}
