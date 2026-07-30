// Decompiled with JetBrains decompiler
// Type: CommonGetTargetOBJFromListComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
public class CommonGetTargetOBJFromListComponent : CommonComponentBase
{
  public SharedPGameObjectList BeGameObjectList;
  public SharedPVector3 nearestposition;
  public SharedPGameObject R_GameObject;
  [FormerlySerializedAs("Type")]
  public CommonGetTargetOBJFromListComponent.GetTargetUnitType m_Type;

  public override void EditorInit()
  {
    this.BeGameObjectList = SharedPGameObjectList.Acquire();
    this.R_GameObject = SharedPGameObject.Acquire();
    this.nearestposition = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeGameObjectList?.SafeSetReferenceID(uid);
    this.R_GameObject?.SafeSetReferenceID(uid);
    this.nearestposition?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetTargetOBJFromListComponent fromListComponent = ReferencePool.Acquire<CommonGetTargetOBJFromListComponent>();
    fromListComponent.BeGameObjectList = this.BeGameObjectList?.Copy();
    fromListComponent.R_GameObject = this.R_GameObject?.Copy();
    fromListComponent.nearestposition = this.nearestposition?.Copy();
    fromListComponent.m_Type = this.m_Type;
    return (IComponent) fromListComponent;
  }

  public override void Clear()
  {
    SharedPGameObjectList beGameObjectList = this.BeGameObjectList;
    if (beGameObjectList != null)
      ((IReference) beGameObjectList).Release();
    SharedPGameObject rGameObject = this.R_GameObject;
    if (rGameObject != null)
      ((IReference) rGameObject).Release();
    SharedPVector3 nearestposition = this.nearestposition;
    if (nearestposition == null)
      return;
    ((IReference) nearestposition).Release();
  }

  public override bool OnEnter()
  {
    this.R_GameObject?.SetValue((GameObject) null);
    switch (this.m_Type)
    {
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.Random:
        this.RandomSetTargetBeUnit();
        break;
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.Sequence:
        this.SequenceSetTargetBeUnit();
        break;
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.Nearest:
        this.NearestSetTargetBeUnit();
        break;
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.Farthest:
        this.FarthestSetTargetBeUnit();
        break;
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.Sight:
        this.SightSetTargetBeUnit();
        break;
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.CloseCrosshairs:
        this.CloseCrosshairsSetTargetBeUnit();
        break;
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.EntityNearest:
        this.EntityNearestSetTargetBeUnit();
        break;
      case CommonGetTargetOBJFromListComponent.GetTargetUnitType.V3Nearest:
        this.V3NearestSetTargetBeUnit();
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return true;
  }

  public override bool OnExit() => true;

  private void RandomSetTargetBeUnit()
  {
    this.R_GameObject.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index = UnityEngine.Random.Range(0, gameObjectList.Count);
    this.R_GameObject.SetValue(gameObjectList[index]);
  }

  private void SequenceSetTargetBeUnit()
  {
    this.R_GameObject.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    this.R_GameObject.SetValue(gameObjectList[0]);
  }

  private void NearestSetTargetBeUnit()
  {
    this.R_GameObject.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    BeObject beObject = this.Caster.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      if (!((UnityEngine.Object) gameObjectList[index2] == (UnityEngine.Object) null))
      {
        float num2 = Vector3.Magnitude(gameObjectList[index2].transform.position - beObject.transform.position);
        if ((double) num2 < (double) num1)
        {
          index1 = index2;
          num1 = num2;
        }
      }
    }
    this.R_GameObject.SetValue(gameObjectList[index1]);
  }

  private void V3NearestSetTargetBeUnit()
  {
    this.R_GameObject.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    Vector3? nullable = this.nearestposition?.Value;
    if (!nullable.HasValue)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      if (!((UnityEngine.Object) gameObjectList[index2] == (UnityEngine.Object) null))
      {
        float num2 = Vector3.Magnitude(gameObjectList[index2].transform.position - nullable.Value);
        if ((double) num2 < (double) num1)
        {
          index1 = index2;
          num1 = num2;
        }
      }
    }
    this.R_GameObject.SetValue(gameObjectList[index1]);
  }

  private void EntityNearestSetTargetBeUnit()
  {
    this.R_GameObject.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    BeObject beObject = this.Owner.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      if (!((UnityEngine.Object) gameObjectList[index2] == (UnityEngine.Object) null))
      {
        float num2 = Vector3.Magnitude(gameObjectList[index2].transform.position - beObject.transform.position);
        if ((double) num2 < (double) num1)
        {
          index1 = index2;
          num1 = num2;
        }
      }
    }
    this.R_GameObject.SetValue(gameObjectList[index1]);
  }

  private void FarthestSetTargetBeUnit()
  {
    this.R_GameObject.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MinValue;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      float num2 = Vector3.Magnitude(gameObjectList[index2].transform.position - this.Caster.beObject.transform.position);
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_GameObject.SetValue(gameObjectList[index1]);
  }

  private void SightSetTargetBeUnit()
  {
    this.R_GameObject.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    Vector3 position = Singleton<CameraManager>.instance.MainCamera.transform.position;
    GameObject followTarget = Singleton<CharacterManager>.instance.lockTargetData?.GetFollowTarget();
    Vector3 vector3 = Vector3.one;
    if ((UnityEngine.Object) followTarget != (UnityEngine.Object) null)
      vector3 = followTarget.transform.position;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      float num2 = Vector3.Angle(position - vector3, position - gameObjectList[index2].transform.position);
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_GameObject?.SetValue(gameObjectList[index1]);
  }

  private void CloseCrosshairsSetTargetBeUnit()
  {
    this.R_GameObject?.SetValue((GameObject) null);
    if (this.BeGameObjectList?.Value == null)
      return;
    List<GameObject> gameObjectList = this.BeGameObjectList.Value;
    if (gameObjectList.Count == 0)
      return;
    int index1 = 0;
    float num1 = float.MaxValue;
    Vector2 b = new Vector2((float) (Screen.width / 2), (float) (Screen.height / 2));
    if ((UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera == (UnityEngine.Object) null)
      return;
    for (int index2 = 0; index2 < gameObjectList.Count; ++index2)
    {
      if ((UnityEngine.Object) gameObjectList[index2] == (UnityEngine.Object) null)
        return;
      float num2 = Mathf.Abs(Vector2.Distance((Vector2) Singleton<CameraManager>.instance.MainCamera.WorldToScreenPoint(gameObjectList[index2].transform.position), b));
      if ((double) num2 < (double) num1)
      {
        index1 = index2;
        num1 = num2;
      }
    }
    this.R_GameObject?.SetValue(gameObjectList[index1]);
  }

  public enum GetTargetUnitType : byte
  {
    Random,
    Sequence,
    Nearest,
    Farthest,
    Sight,
    CloseCrosshairs,
    EntityNearest,
    V3Nearest,
  }
}
