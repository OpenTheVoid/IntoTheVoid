// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODInstanceGenerator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion;
using TPS.RunTime;
using UltimateSpawner.Spawning;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace FIMSpace.FOptimizing;

public static class LODInstanceGenerator
{
  public static ILODInstance GenerateInstanceOutOf(AnimStateController component)
  {
    return (ILODInstance) new ILODInstance_AnimStateController();
  }

  public static ILODInstance GenerateInstanceOutOf(SolverManager component)
  {
    return (ILODInstance) new ILODInstance_SolverManager();
  }

  public static ILODInstance GenerateInstanceOutOf(TetherPoint component)
  {
    return (ILODInstance) new ILODInstance_TetherPoint();
  }

  public static ILODInstance GenerateInstanceOutOf(
    Component component,
    bool deepSearch = true,
    LODInstanceGenerator.ESearchMode toIdentify = LODInstanceGenerator.ESearchMode.AllComponents)
  {
    if (toIdentify != LODInstanceGenerator.ESearchMode.JustUnityComponents)
    {
      switch (component)
      {
        case AnimStateController _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as AnimStateController);
        case SolverManager _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as SolverManager);
        case TetherPoint _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as TetherPoint);
      }
    }
    if (toIdentify != LODInstanceGenerator.ESearchMode.JustCustomComponents)
    {
      switch (component)
      {
        case AnimStateController _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as AnimStateController);
        case MeshRenderer _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as MeshRenderer);
        case SkinnedMeshRenderer _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as SkinnedMeshRenderer);
        case LineRenderer _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as LineRenderer);
        case SpriteRenderer _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as SpriteRenderer);
        case Light _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as Light);
        case ParticleSystem _:
          return LODInstanceGenerator.GenerateInstanceOutOf(component as ParticleSystem);
        default:
          if (Optimizer_Base._HandleUnityLODWithReload && component is LODGroup)
            return LODInstanceGenerator.GenerateInstanceOutOf(component as LODGroup);
          if (component is NavMeshAgent)
            return LODInstanceGenerator.GenerateInstanceOutOf(component as NavMeshAgent);
          if (component is AudioSource)
            return LODInstanceGenerator.GenerateInstanceOutOf(component as AudioSource);
          if (deepSearch && component is Rigidbody)
            return LODInstanceGenerator.GenerateInstanceOutOf(component as Rigidbody);
          if (component is Terrain)
            return LODInstanceGenerator.GenerateInstanceOutOf(component as Terrain);
          if (component is Animator)
            return LODInstanceGenerator.GenerateInstanceOutOf(component as Animator);
          break;
      }
    }
    return toIdentify != LODInstanceGenerator.ESearchMode.JustUnityComponents && component is MonoBehaviour ? LODInstanceGenerator.GenerateInstanceOutOf(component as MonoBehaviour) : (ILODInstance) null;
  }

  public static ILODInstance GenerateInstanceOutOf(MeshRenderer component)
  {
    return (ILODInstance) new LODI_Renderer();
  }

  public static ILODInstance GenerateInstanceOutOf(SkinnedMeshRenderer component)
  {
    return (ILODInstance) new LODI_Renderer();
  }

  public static ILODInstance GenerateInstanceOutOf(LineRenderer component)
  {
    return (ILODInstance) new LODI_Renderer();
  }

  public static ILODInstance GenerateInstanceOutOf(SpriteRenderer component)
  {
    return (ILODInstance) new LODI_Renderer();
  }

  public static ILODInstance GenerateInstanceOutOf(Light component)
  {
    return (ILODInstance) new LODI_Light();
  }

  public static ILODInstance GenerateInstanceOutOf(ParticleSystem component)
  {
    return (ILODInstance) new LODI_ParticleSystem();
  }

  public static ILODInstance GenerateInstanceOutOf(AudioSource component)
  {
    return (ILODInstance) new LODI_AudioSource();
  }

  public static ILODInstance GenerateInstanceOutOf(MonoBehaviour component)
  {
    return (ILODInstance) new LODI_MonoBehaviour();
  }

  public static ILODInstance GenerateInstanceOutOf(Rigidbody component)
  {
    return (ILODInstance) new LODI_Rigidbody();
  }

  public static ILODInstance GenerateInstanceOutOf(Terrain component)
  {
    return (ILODInstance) new LODI_Terrain();
  }

  public static ILODInstance GenerateInstanceOutOf(LODGroup component)
  {
    return (ILODInstance) new LODI_UnityLOD();
  }

  public static ILODInstance GenerateInstanceOutOf(NavMeshAgent component)
  {
    return (ILODInstance) new LODI_NavMeshAgent();
  }

  public static ILODInstance GenerateInstanceOutOf(Animator component)
  {
    return (ILODInstance) new LODI_MonoBehaviour();
  }

  public enum ESearchMode
  {
    JustUnityComponents,
    JustCustomComponents,
    AllComponents,
  }
}
