// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.EssentialLODsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public class EssentialLODsController : LODsControllerBase
{
  public List<LODI_ParticleSystem> LODs_Particle;
  public List<LODI_Light> LODs_Light;
  public List<LODI_MonoBehaviour> LODs_Mono;
  public List<LODI_Renderer> LODs_Renderer;
  public List<LODI_NavMeshAgent> LODs_NavMesh;
  public List<LODI_AudioSource> LODs_Audio;
  public List<LODI_Rigidbody> LODs_Rigidbody;
  public List<LODI_UnityLOD> LODs_LODGroup;
  [SerializeField]
  private LODI_ParticleSystem Ini_Particle;
  [SerializeField]
  private LODI_Light Ini_Light;
  [SerializeField]
  private LODI_MonoBehaviour Ini_Mono;
  [SerializeField]
  private LODI_Renderer Ini_Rend;
  [SerializeField]
  private LODI_NavMeshAgent Ini_Nav;
  [SerializeField]
  private LODI_AudioSource Ini_Audio;
  [SerializeField]
  private LODI_Rigidbody Ini_Rigidbody;
  [SerializeField]
  private LODI_UnityLOD Ini_LODGroup;
  [SerializeField]
  private EssentialOptimizer eOptimizer;
  public EssentialLODsController.EEssType ControlerType;
  private List<ILODInstance> _iflod;

  public EssentialLODsController(
    Optimizer_Base sourceOptimizer,
    Component toOptimize,
    int index,
    string header = "")
    : base(sourceOptimizer, toOptimize, index, header)
  {
    this.eOptimizer = sourceOptimizer as EssentialOptimizer;
    this.ControlerType = EssentialLODsController.GetEssentialTypeAll(toOptimize);
  }

  public override void OnStart()
  {
    if (this.InitialSettings == null)
      this.GenerateInitialSettings();
    this.InitialSettings.SetSameValuesAsComponent(this.Component);
  }

  protected override void RefreshToOptimizeIndex()
  {
    for (int index = 0; index < this.eOptimizer.ToOptimize.Count; ++index)
    {
      if (this.eOptimizer.ToOptimize[index] == this)
      {
        this.ToOptimizeIndex = index;
        break;
      }
    }
  }

  internal override ILODInstance GetCurrentLOD() => this.GetIFLODList()[this.CurrentLODLevel];

  internal override ILODInstance GetCullingLOD()
  {
    return this.GetIFLODList()[this.GetIFLODList().Count - 2];
  }

  internal override ILODInstance GetHiddenLOD()
  {
    return this.GetIFLODList()[this.GetIFLODList().Count - 1];
  }

  public List<ILODInstance> GetIFLODsForOptimizer2() => this.GetIFLODList();

  protected override List<ILODInstance> GetIFLODList()
  {
    if (this._iflod != null && this._iflod.Count == this.eOptimizer.LODLevels + 2)
      return this._iflod;
    this._iflod = new List<ILODInstance>();
    switch (this.ControlerType)
    {
      case EssentialLODsController.EEssType.Particle:
        for (int index = 0; index < this.LODs_Particle.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_Particle[index]);
        break;
      case EssentialLODsController.EEssType.Light:
        for (int index = 0; index < this.LODs_Light.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_Light[index]);
        break;
      case EssentialLODsController.EEssType.MonoBehaviour:
        for (int index = 0; index < this.LODs_Mono.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_Mono[index]);
        break;
      case EssentialLODsController.EEssType.Renderer:
        for (int index = 0; index < this.LODs_Renderer.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_Renderer[index]);
        break;
      case EssentialLODsController.EEssType.NavMeshAgent:
        for (int index = 0; index < this.LODs_NavMesh.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_NavMesh[index]);
        break;
      case EssentialLODsController.EEssType.AudioSource:
        for (int index = 0; index < this.LODs_Audio.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_Audio[index]);
        break;
      case EssentialLODsController.EEssType.Rigidbody:
        for (int index = 0; index < this.LODs_Rigidbody.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_Rigidbody[index]);
        break;
      case EssentialLODsController.EEssType.LODGroup:
        for (int index = 0; index < this.LODs_LODGroup.Count; ++index)
          this._iflod.Add((ILODInstance) this.LODs_LODGroup[index]);
        break;
    }
    return this._iflod;
  }

  protected override void GenerateNewLODSettings()
  {
    if (this.ControlerType == EssentialLODsController.EEssType.Unknown)
    {
      Debug.Log((object) "[Optimizers] Unknown to optimize type!");
    }
    else
    {
      switch (this.ControlerType)
      {
        case EssentialLODsController.EEssType.Particle:
          this.LODs_Particle = new List<LODI_ParticleSystem>();
          break;
        case EssentialLODsController.EEssType.Light:
          this.LODs_Light = new List<LODI_Light>();
          break;
        case EssentialLODsController.EEssType.MonoBehaviour:
          this.LODs_Mono = new List<LODI_MonoBehaviour>();
          break;
        case EssentialLODsController.EEssType.Renderer:
          this.LODs_Renderer = new List<LODI_Renderer>();
          break;
        case EssentialLODsController.EEssType.NavMeshAgent:
          this.LODs_NavMesh = new List<LODI_NavMeshAgent>();
          break;
        case EssentialLODsController.EEssType.AudioSource:
          this.LODs_Audio = new List<LODI_AudioSource>();
          break;
        case EssentialLODsController.EEssType.Rigidbody:
          this.LODs_Rigidbody = new List<LODI_Rigidbody>();
          break;
        case EssentialLODsController.EEssType.LODGroup:
          this.LODs_LODGroup = new List<LODI_UnityLOD>();
          break;
      }
    }
  }

  private void GenerateInitialSettings()
  {
    switch (this.ControlerType)
    {
      case EssentialLODsController.EEssType.Particle:
        this.Ini_Particle = new LODI_ParticleSystem();
        break;
      case EssentialLODsController.EEssType.Light:
        this.Ini_Light = new LODI_Light();
        break;
      case EssentialLODsController.EEssType.MonoBehaviour:
        this.Ini_Mono = new LODI_MonoBehaviour();
        break;
      case EssentialLODsController.EEssType.Renderer:
        this.Ini_Rend = new LODI_Renderer();
        break;
      case EssentialLODsController.EEssType.NavMeshAgent:
        this.Ini_Nav = new LODI_NavMeshAgent();
        break;
      case EssentialLODsController.EEssType.AudioSource:
        this.Ini_Audio = new LODI_AudioSource();
        break;
      case EssentialLODsController.EEssType.Rigidbody:
        this.Ini_Rigidbody = new LODI_Rigidbody();
        break;
      case EssentialLODsController.EEssType.LODGroup:
        this.Ini_LODGroup = new LODI_UnityLOD();
        break;
    }
  }

  private ILODInstance GenerateInstance()
  {
    switch (this.ControlerType)
    {
      case EssentialLODsController.EEssType.Particle:
        return (ILODInstance) new LODI_ParticleSystem();
      case EssentialLODsController.EEssType.Light:
        return (ILODInstance) new LODI_Light();
      case EssentialLODsController.EEssType.MonoBehaviour:
        return (ILODInstance) new LODI_MonoBehaviour();
      case EssentialLODsController.EEssType.Renderer:
        return (ILODInstance) new LODI_Renderer();
      case EssentialLODsController.EEssType.NavMeshAgent:
        return (ILODInstance) new LODI_NavMeshAgent();
      case EssentialLODsController.EEssType.AudioSource:
        return (ILODInstance) new LODI_AudioSource();
      case EssentialLODsController.EEssType.Rigidbody:
        return (ILODInstance) new LODI_Rigidbody();
      case EssentialLODsController.EEssType.LODGroup:
        return (ILODInstance) new LODI_UnityLOD();
      default:
        return (ILODInstance) null;
    }
  }

  protected override void CheckAndGenerateLODParameters()
  {
    if (this.GetLODSettingsCount() != this.optimizer.LODLevels + 2)
    {
      switch (this.ControlerType)
      {
        case EssentialLODsController.EEssType.Particle:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_Particle.Add(new LODI_ParticleSystem());
          break;
        case EssentialLODsController.EEssType.Light:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_Light.Add(new LODI_Light());
          break;
        case EssentialLODsController.EEssType.MonoBehaviour:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_Mono.Add(new LODI_MonoBehaviour());
          break;
        case EssentialLODsController.EEssType.Renderer:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_Renderer.Add(new LODI_Renderer());
          break;
        case EssentialLODsController.EEssType.NavMeshAgent:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_NavMesh.Add(new LODI_NavMeshAgent());
          break;
        case EssentialLODsController.EEssType.AudioSource:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_Audio.Add(new LODI_AudioSource());
          break;
        case EssentialLODsController.EEssType.Rigidbody:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_Rigidbody.Add(new LODI_Rigidbody());
          break;
        case EssentialLODsController.EEssType.LODGroup:
          for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
            this.LODs_LODGroup.Add(new LODI_UnityLOD());
          break;
      }
    }
    this.RefreshOptimizerLODCount();
  }

  internal override void ApplyLODLevelSettings(ILODInstance currentLOD)
  {
    if (currentLOD == null)
      return;
    this.CurrentLODLevel = currentLOD.Index;
    if (this.IsTransitioningOrOther())
      this.CurrentLODLevel = -1;
    currentLOD.ApplySettingsToTheComponent(this.Component, this.InitialSettings);
  }

  public void OnValidate()
  {
  }

  public override ILODInstance GetLODSetting(int lod)
  {
    switch (this.ControlerType)
    {
      case EssentialLODsController.EEssType.Particle:
        return (ILODInstance) this.LODs_Particle[lod];
      case EssentialLODsController.EEssType.Light:
        return (ILODInstance) this.LODs_Light[lod];
      case EssentialLODsController.EEssType.MonoBehaviour:
        return (ILODInstance) this.LODs_Mono[lod];
      case EssentialLODsController.EEssType.Renderer:
        return (ILODInstance) this.LODs_Renderer[lod];
      case EssentialLODsController.EEssType.NavMeshAgent:
        return (ILODInstance) this.LODs_NavMesh[lod];
      case EssentialLODsController.EEssType.AudioSource:
        return (ILODInstance) this.LODs_Audio[lod];
      case EssentialLODsController.EEssType.Rigidbody:
        return (ILODInstance) this.LODs_Rigidbody[lod];
      case EssentialLODsController.EEssType.LODGroup:
        return (ILODInstance) this.LODs_LODGroup[lod];
      default:
        return (ILODInstance) null;
    }
  }

  public override int GetLODSettingsCount()
  {
    switch (this.ControlerType)
    {
      case EssentialLODsController.EEssType.Particle:
        return this.LODs_Particle == null ? 0 : this.LODs_Particle.Count;
      case EssentialLODsController.EEssType.Light:
        return this.LODs_Light == null ? 0 : this.LODs_Light.Count;
      case EssentialLODsController.EEssType.MonoBehaviour:
        return this.LODs_Mono == null ? 0 : this.LODs_Mono.Count;
      case EssentialLODsController.EEssType.Renderer:
        return this.LODs_Renderer == null ? 0 : this.LODs_Renderer.Count;
      case EssentialLODsController.EEssType.NavMeshAgent:
        return this.LODs_NavMesh == null ? 0 : this.LODs_NavMesh.Count;
      case EssentialLODsController.EEssType.AudioSource:
        return this.LODs_Audio == null ? 0 : this.LODs_Audio.Count;
      case EssentialLODsController.EEssType.Rigidbody:
        return this.LODs_Rigidbody == null ? 0 : this.LODs_Rigidbody.Count;
      case EssentialLODsController.EEssType.LODGroup:
        return this.LODs_LODGroup == null ? 0 : this.LODs_LODGroup.Count;
      default:
        return 0;
    }
  }

  public override ILODInstance InitialSettings
  {
    get
    {
      switch (this.ControlerType)
      {
        case EssentialLODsController.EEssType.Particle:
          return (ILODInstance) this.Ini_Particle;
        case EssentialLODsController.EEssType.Light:
          return (ILODInstance) this.Ini_Light;
        case EssentialLODsController.EEssType.MonoBehaviour:
          return (ILODInstance) this.Ini_Mono;
        case EssentialLODsController.EEssType.Renderer:
          return (ILODInstance) this.Ini_Rend;
        case EssentialLODsController.EEssType.NavMeshAgent:
          return (ILODInstance) this.Ini_Nav;
        case EssentialLODsController.EEssType.AudioSource:
          return (ILODInstance) this.Ini_Audio;
        case EssentialLODsController.EEssType.Rigidbody:
          return (ILODInstance) this.Ini_Rigidbody;
        case EssentialLODsController.EEssType.LODGroup:
          return (ILODInstance) this.Ini_LODGroup;
        default:
          return (ILODInstance) null;
      }
    }
    protected set
    {
      switch (this.ControlerType)
      {
        case EssentialLODsController.EEssType.Particle:
          this.Ini_Particle = value as LODI_ParticleSystem;
          break;
        case EssentialLODsController.EEssType.Light:
          this.Ini_Light = value as LODI_Light;
          break;
        case EssentialLODsController.EEssType.MonoBehaviour:
          this.Ini_Mono = value as LODI_MonoBehaviour;
          break;
        case EssentialLODsController.EEssType.Renderer:
          this.Ini_Rend = value as LODI_Renderer;
          break;
        case EssentialLODsController.EEssType.NavMeshAgent:
          this.Ini_Nav = value as LODI_NavMeshAgent;
          break;
        case EssentialLODsController.EEssType.AudioSource:
          this.Ini_Audio = value as LODI_AudioSource;
          break;
        case EssentialLODsController.EEssType.Rigidbody:
          this.Ini_Rigidbody = value as LODI_Rigidbody;
          break;
        case EssentialLODsController.EEssType.LODGroup:
          this.Ini_LODGroup = value as LODI_UnityLOD;
          break;
      }
    }
  }

  internal static EssentialLODsController.EEssType GetEssentialType(Component target)
  {
    if ((bool) (UnityEngine.Object) (target as ParticleSystem))
      return EssentialLODsController.EEssType.Particle;
    if ((bool) (UnityEngine.Object) (target as Light))
      return EssentialLODsController.EEssType.Light;
    if ((bool) (UnityEngine.Object) (target as MonoBehaviour))
      return EssentialLODsController.EEssType.MonoBehaviour;
    Renderer renderer = target as Renderer;
    if ((bool) (UnityEngine.Object) renderer)
      return (bool) (UnityEngine.Object) (renderer as ParticleSystemRenderer) ? EssentialLODsController.EEssType.Unknown : EssentialLODsController.EEssType.Renderer;
    if ((bool) (UnityEngine.Object) (target as NavMeshAgent))
      return EssentialLODsController.EEssType.NavMeshAgent;
    return (bool) (UnityEngine.Object) (target as AudioSource) ? EssentialLODsController.EEssType.AudioSource : EssentialLODsController.EEssType.Unknown;
  }

  internal static EssentialLODsController.EEssType GetEssentialTypeAll(Component target)
  {
    EssentialLODsController.EEssType essentialType = EssentialLODsController.GetEssentialType(target);
    if (essentialType == EssentialLODsController.EEssType.Unknown)
    {
      if ((bool) (UnityEngine.Object) (target as Rigidbody))
        return EssentialLODsController.EEssType.Rigidbody;
      if (Optimizer_Base._HandleUnityLOD && (bool) (UnityEngine.Object) (target as LODGroup))
        return EssentialLODsController.EEssType.LODGroup;
    }
    return essentialType;
  }

  public enum EEssType
  {
    Unknown,
    Particle,
    Light,
    MonoBehaviour,
    Renderer,
    NavMeshAgent,
    AudioSource,
    Rigidbody,
    LODGroup,
  }
}
