// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScrLOD_AudioSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public sealed class ScrLOD_AudioSource : ScrLOD_Base
{
  [SerializeField]
  private LODI_AudioSource settings;

  public override ILODInstance GetLODInstance() => (ILODInstance) this.settings;

  public ScrLOD_AudioSource() => this.settings = new LODI_AudioSource();

  public override ScrLOD_Base GetScrLODInstance()
  {
    return (ScrLOD_Base) ScriptableObject.CreateInstance<ScrLOD_AudioSource>();
  }

  public override ScrLOD_Base CreateNewScrCopy()
  {
    ScrLOD_AudioSource instance = ScriptableObject.CreateInstance<ScrLOD_AudioSource>();
    instance.settings = this.settings.GetCopy() as LODI_AudioSource;
    return (ScrLOD_Base) instance;
  }

  public override ScriptableLODsController GenerateLODController(
    Component target,
    ScriptableOptimizer optimizer)
  {
    AudioSource toOptimize = target as AudioSource;
    if (!(bool) (Object) toOptimize)
      toOptimize = target.GetComponentInChildren<AudioSource>();
    return (bool) (Object) toOptimize && !optimizer.ContainsComponent((Component) toOptimize) ? new ScriptableLODsController((Optimizer_Base) optimizer, (Component) toOptimize, -1, "Audio Source", (ScrLOD_Base) this) : (ScriptableLODsController) null;
  }
}
