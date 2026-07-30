// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ExtraRecoilBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class ExtraRecoilBase
{
  public Vector3 positionMin;
  public Vector3 positionMax;
  public int posFrames;
  public float posStiffness = 0.5f;
  public float posDamping = 0.5f;
  public float posRestAccumulation;
  public Vector3 rotationMin;
  public Vector3 rotationMax;
  public int rotFrames;
  public float rotStiffness = 0.5f;
  public float rotDamping = 0.5f;
  public float rotRestAccumulation;

  public Vector3 Positional
  {
    get
    {
      return new Vector3(Random.Range(this.positionMin.x, this.positionMax.x), Random.Range(this.positionMin.y, this.positionMax.y), Random.Range(this.positionMin.z, this.positionMax.z));
    }
  }

  public Vector3 Rotational
  {
    get
    {
      return new Vector3(Random.Range(this.rotationMin.x, this.rotationMax.x), Random.Range(this.rotationMin.y, this.rotationMax.y), Random.Range(this.rotationMin.z, this.rotationMax.z));
    }
  }

  public abstract bool Condition(GameObject ownerObj);

  public abstract void Invoke(ThirdPerson thirdPerson, GameObject ownerObj);
}
