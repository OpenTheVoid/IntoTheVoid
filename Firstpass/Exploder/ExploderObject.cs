// Decompiled with JetBrains decompiler
// Type: Exploder.ExploderObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

public class ExploderObject : MonoBehaviour
{
  public static string Tag = "Exploder";
  public bool DontUseTag;
  public float Radius = 10f;
  public Vector3 CubeRadius = Vector3.zero;
  public bool UseCubeRadius;
  public Vector3 ForceVector = Vector3.up;
  public bool UseForceVector;
  public float Force = 30f;
  public float FrameBudget = 15f;
  public int TargetFragments = 30;
  public ExploderObject.ThreadOptions ThreadOption = ExploderObject.ThreadOptions.WorkerThread3x;
  public bool ExplodeSelf = true;
  public bool DisableRadiusScan;
  public bool HideSelf = true;
  public bool DestroyOriginalObject;
  public bool UniformFragmentDistribution;
  public bool SplitMeshIslands;
  public bool DisableTriangulation;
  public int FragmentPoolSize = 200;
  public bool Use2DCollision;
  public ExploderObject.CuttingStyleOption CuttingStyle;
  public FragmentDeactivation FragmentDeactivation = new FragmentDeactivation()
  {
    DeactivateOptions = DeactivateOptions.OutsideOfCamera,
    DeactivateTimeout = 10f,
    FadeoutOptions = FadeoutOptions.None
  };
  public FragmentSFX FragmentSFX = new FragmentSFX()
  {
    ChanceToPlay = 100,
    PlayOnlyOnce = false,
    MixMultipleSounds = false,
    EmitersMax = 1000,
    ParticleTimeout = 5f
  };
  public FragmentOption FragmentOptions = new FragmentOption()
  {
    FreezePositionX = false,
    FreezePositionY = false,
    FreezePositionZ = false,
    FreezeRotationX = false,
    FreezeRotationY = false,
    FreezeRotationZ = false,
    Layer = "Default",
    Mass = 20f,
    MaxVelocity = 1000f,
    DisableColliders = false,
    MeshColliders = false,
    UseGravity = true,
    InheritParentPhysicsProperty = true,
    AngularVelocity = 1f,
    AngularVelocityVector = Vector3.up,
    MaxAngularVelocity = 7f,
    RandomAngularVelocityVector = true,
    FragmentMaterial = (Material) null
  };
  private Core core;

  public void ExplodeRadius() => this.ExplodeRadius((ExploderObject.OnExplosion) null);

  public void ExplodeRadius(ExploderObject.OnExplosion callback)
  {
    this.core.Enqueue(this, callback, false, (GameObject[]) null);
  }

  public void ExplodeObject(GameObject obj)
  {
    this.ExplodeObject(obj, (ExploderObject.OnExplosion) null);
  }

  public void ExplodeObject(GameObject obj, ExploderObject.OnExplosion callback)
  {
    this.core.Enqueue(this, callback, false, obj);
  }

  public void ExplodeObjects(params GameObject[] objects)
  {
    this.ExplodeObjects((ExploderObject.OnExplosion) null, objects);
  }

  public void ExplodeObjects(ExploderObject.OnExplosion callback, params GameObject[] objects)
  {
    this.core.Enqueue(this, callback, false, objects);
  }

  public void ExplodePartial(
    GameObject obj,
    Vector3 shotDir,
    Vector3 hitPosition,
    float bulletSize)
  {
    this.ExplodePartial(obj, shotDir, hitPosition, bulletSize, (ExploderObject.OnExplosion) null);
  }

  public void ExplodePartial(
    GameObject obj,
    Vector3 shotDir,
    Vector3 hitPosition,
    float bulletSize,
    ExploderObject.OnExplosion callback)
  {
    this.core.ExplodePartial(obj, shotDir, hitPosition, bulletSize, callback);
  }

  public void CrackRadius() => this.CrackRadius((ExploderObject.OnExplosion) null);

  public void CrackRadius(ExploderObject.OnExplosion callback)
  {
    this.core.Enqueue(this, callback, true, (GameObject[]) null);
  }

  public void CrackObject(GameObject obj)
  {
    this.CrackObject(obj, (ExploderObject.OnExplosion) null);
  }

  public void CrackObject(GameObject obj, ExploderObject.OnExplosion callback)
  {
    this.core.Enqueue(this, callback, true, obj);
  }

  public bool CanCrack()
  {
    return this.TargetFragments < FragmentPool.Instance.GetAvailableCrackFragmentsCount();
  }

  public bool IsCracked(GameObject gm) => this.core.IsCracked(gm);

  public void ExplodeCracked(GameObject obj, ExploderObject.OnExplosion callback)
  {
    this.core.ExplodeCracked(obj, callback);
  }

  public void ExplodeCracked(GameObject obj)
  {
    this.core.ExplodeCracked(obj, (ExploderObject.OnExplosion) null);
  }

  public void ExplodeCracked(ExploderObject.OnExplosion callback)
  {
    this.ExplodeCracked((GameObject) null, callback);
  }

  public void ExplodeCracked()
  {
    this.ExplodeCracked((GameObject) null, (ExploderObject.OnExplosion) null);
  }

  public int ProcessingFrames => this.core.processingFrames;

  private void Awake()
  {
    this.core = Singleton<Core>.Instance;
    this.core.Initialize(this);
  }

  private void OnDrawGizmos()
  {
    if (!this.enabled || this.ExplodeSelf && this.DisableRadiusScan)
      return;
    Gizmos.color = Color.red;
    if (this.UseCubeRadius)
    {
      Vector3 centroid = ExploderUtils.GetCentroid(this.gameObject);
      Gizmos.matrix = this.transform.localToWorldMatrix;
      Gizmos.DrawWireCube(this.transform.InverseTransformPoint(centroid), this.CubeRadius);
    }
    else
      Gizmos.DrawWireSphere(ExploderUtils.GetCentroid(this.gameObject), this.Radius);
  }

  private bool IsExplodable(GameObject obj)
  {
    return this.core.parameters.DontUseTag ? (Object) obj.GetComponent<Explodable>() != (Object) null : obj.CompareTag(ExploderObject.Tag);
  }

  public enum ThreadOptions
  {
    WorkerThread1x,
    WorkerThread2x,
    WorkerThread3x,
    Disabled,
  }

  public enum CuttingStyleOption
  {
    Random,
    RectangularRandom,
    RectangularRegular,
  }

  public delegate void OnExplosion(float timeMS, ExploderObject.ExplosionState state);

  public enum ExplosionState
  {
    ExplosionStarted,
    ExplosionFinished,
    ObjectCracked,
  }
}
