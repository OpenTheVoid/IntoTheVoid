// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScrLOD_Light
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public sealed class ScrLOD_Light : ScrLOD_Base
{
  [SerializeField]
  private LODI_Light settings;

  public override ILODInstance GetLODInstance() => (ILODInstance) this.settings;

  public ScrLOD_Light() => this.settings = new LODI_Light();

  public override ScrLOD_Base GetScrLODInstance()
  {
    return (ScrLOD_Base) ScriptableObject.CreateInstance<ScrLOD_Light>();
  }

  public override ScrLOD_Base CreateNewScrCopy()
  {
    ScrLOD_Light instance = ScriptableObject.CreateInstance<ScrLOD_Light>();
    instance.settings = this.settings.GetCopy() as LODI_Light;
    return (ScrLOD_Base) instance;
  }

  public override ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    Light toOptimize = target as Light;
    if (!(bool) (Object) toOptimize)
      toOptimize = target.gameObject.GetComponentInChildren<Light>();
    return (bool) (Object) toOptimize && !optimizer.ContainsComponent((Component) toOptimize) ? new ScriptableLODsController((Optimizer_Base) optimizer, (Component) toOptimize, -1, "Light Properties", (ScrLOD_Base) this) : (ScriptableLODsController) null;
  }
}
