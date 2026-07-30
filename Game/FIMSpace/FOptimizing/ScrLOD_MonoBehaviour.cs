// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScrLOD_MonoBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public sealed class ScrLOD_MonoBehaviour : ScrLOD_Base
{
  [SerializeField]
  private LODI_MonoBehaviour settings;

  public override ILODInstance GetLODInstance() => (ILODInstance) this.settings;

  public ScrLOD_MonoBehaviour() => this.settings = new LODI_MonoBehaviour();

  public override ScrLOD_Base GetScrLODInstance()
  {
    return (ScrLOD_Base) ScriptableObject.CreateInstance<ScrLOD_MonoBehaviour>();
  }

  public override ScrLOD_Base CreateNewScrCopy()
  {
    ScrLOD_MonoBehaviour instance = ScriptableObject.CreateInstance<ScrLOD_MonoBehaviour>();
    instance.settings = this.settings.GetCopy() as LODI_MonoBehaviour;
    return (ScrLOD_Base) instance;
  }

  public override ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    MonoBehaviour toOptimize = target as MonoBehaviour;
    if (!(bool) (Object) toOptimize)
      toOptimize = target.GetComponentInChildren<MonoBehaviour>();
    return (bool) (Object) toOptimize && !optimizer.ContainsComponent((Component) toOptimize) ? new ScriptableLODsController((Optimizer_Base) optimizer, (Component) toOptimize, -1, "Custom Component", (ScrLOD_Base) this) : (ScriptableLODsController) null;
  }
}
