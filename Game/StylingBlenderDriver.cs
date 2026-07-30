// Decompiled with JetBrains decompiler
// Type: StylingBlenderDriver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class StylingBlenderDriver : MonoBehaviour
{
  [Header("输入要查找的骨骼名称")]
  public Transform ParentBone;
  public GameObject ModelSlot;
  private Transform Bip001_L_Clavicle;
  private Transform Bip001_L_UpperArm;
  private Transform Bip001_L_Forearm;
  private Transform Bip001_L_Hand;
  private Transform Bip001_L_Calf;
  private Transform Bip001_L_Foot;
  private Transform Bip001_R_Clavicle;
  private Transform Bip001_R_UpperArm;
  private Transform Bip001_R_Forearm;
  private Transform Bip001_R_Hand;
  private Transform Bip001_R_Calf;
  private Transform Bip001_R_Foot;
  [Header("平滑设置")]
  [Range(0.0f, 1f)]
  public float smoothFactor = 0.2f;
  [Header("是否在start中记录T姿势基准")]
  public bool recordRestPoseAtStart = true;
  public bool DebugGzimo;
  [Header("平滑系数 (越大越跟手，越小越稳定)")]
  [Range(0.1f, 10f)]
  public float smooth = 5f;
  private Quaternion[] restPose = new Quaternion[2]
  {
    Quaternion.identity,
    Quaternion.identity
  };
  private Quaternion[] lastDelta = new Quaternion[2]
  {
    Quaternion.identity,
    Quaternion.identity
  };
  private Quaternion[] Forearm_restPose = new Quaternion[2]
  {
    Quaternion.identity,
    Quaternion.identity
  };
  private Vector3 deltaEuler_L_UpperArm;
  private Vector3 deltaEuler_R_UpperArm;
  private Vector3 deltaEuler_L_Forearm;
  private Vector3 deltaEuler_R_Forearm;
  private Vector3[] VerUpperArm_Up = new Vector3[2]
  {
    Vector3.up,
    Vector3.up
  };
  private Vector3[] VerUpperArm_Front = new Vector3[2]
  {
    Vector3.forward,
    Vector3.forward
  };
  public float[] BS_conmt;
  private bool IsSafety;
  public AnimationCurve rampUp = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  public AnimationCurve rampFront = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  public AnimationCurve rampForearm = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  public AnimationCurve rampCalf = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  [Header("结果（每个目标名分别有对象数组与索引数组）")]
  public List<SkinnedMeshRenderer> groups = new List<SkinnedMeshRenderer>();
  public List<int> withMap = new List<int>();

  private void setReferenceDir(Transform parent, int n, out Vector3 _up, out Vector3 _front)
  {
    Vector3 current = n == 1 ? -parent.forward : parent.forward;
    Vector3 vector3_1 = parent.up * -1f;
    Vector3 target = Vector3.RotateTowards(current, vector3_1, 0.35f, 0.0f);
    Vector3 vector3_2 = Vector3.RotateTowards(vector3_1, target, -0.35f, 0.0f);
    _up = target;
    _front = vector3_2;
    if (!this.DebugGzimo)
      return;
    this.VerUpperArm_Up[n] = target;
    this.VerUpperArm_Front[n] = vector3_2;
  }

  public void Chibing()
  {
    this.Bip001_L_Clavicle = this.FindBone("Bip001 L Clavicle");
    this.Bip001_L_UpperArm = this.FindBone("Bip001 L UpperArm");
    this.Bip001_L_Forearm = this.FindBone("Bip001 L Forearm");
    this.Bip001_L_Hand = this.FindBone("Bip001 L Hand");
    this.Bip001_L_Calf = this.FindBone("Bip001 L Calf");
    this.Bip001_L_Foot = this.FindBone("Bip001 L Foot");
    this.Bip001_R_Clavicle = this.FindBone("Bip001 R Clavicle");
    this.Bip001_R_UpperArm = this.FindBone("Bip001 R UpperArm");
    this.Bip001_R_Forearm = this.FindBone("Bip001 R Forearm");
    this.Bip001_R_Hand = this.FindBone("Bip001 R Hand");
    this.Bip001_R_Calf = this.FindBone("Bip001 R Calf");
    this.Bip001_R_Foot = this.FindBone("Bip001 R Foot");
  }

  public void Bonebing(Transform upperArm, Transform Forearm, int n)
  {
    if ((UnityEngine.Object) upperArm == (UnityEngine.Object) null)
    {
      this.enabled = false;
    }
    else
    {
      if (!this.recordRestPoseAtStart)
        return;
      this.restPose[n] = upperArm.localRotation;
      this.Forearm_restPose[n] = Forearm.localRotation;
    }
  }

  private void Start()
  {
    this.BS_conmt = new float[8];
    this.Chibing();
    if ((UnityEngine.Object) this.Bip001_L_Clavicle != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_L_UpperArm != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_L_Forearm != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_L_Hand != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_L_Calf != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_L_Foot != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_R_Clavicle != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_R_UpperArm != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_R_Forearm != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_R_Hand != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_R_Calf != (UnityEngine.Object) null && (UnityEngine.Object) this.Bip001_R_Foot != (UnityEngine.Object) null)
    {
      this.IsSafety = true;
    }
    else
    {
      this.IsSafety = false;
      Debug.LogError((object) "空间姿态驱动变形器 有未初始化骨骼");
    }
    this.CollectAllBlendShape_Initialize();
  }

  private void LateUpdate()
  {
    if (!this.IsSafety)
      return;
    this.getLineAngle(this.Bip001_L_UpperArm, this.Bip001_L_Forearm, 0);
    this.getLineAngle(this.Bip001_R_UpperArm, this.Bip001_R_Forearm, 1);
    this.getElbowAngle(this.Bip001_L_Forearm, this.Bip001_L_Hand, 0);
    this.getElbowAngle(this.Bip001_R_Forearm, this.Bip001_R_Hand, 1);
    this.getElbow2Angle(this.Bip001_L_Calf, this.Bip001_L_Foot, 0);
    this.getElbow2Angle(this.Bip001_R_Calf, this.Bip001_R_Foot, 1);
    this.setBlendShape();
  }

  public static Transform FindChildByName(Transform parent, string childName, StringComparison cmp = StringComparison.OrdinalIgnoreCase)
  {
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      return (Transform) null;
    if (string.IsNullOrWhiteSpace(childName))
      return (Transform) null;
    childName = childName.Trim();
    if (string.Equals(parent.name, childName, cmp))
      return parent;
    Queue<Transform> transformQueue = new Queue<Transform>();
    for (int index = 0; index < parent.childCount; ++index)
      transformQueue.Enqueue(parent.GetChild(index));
    while (transformQueue.Count > 0)
    {
      Transform childByName = transformQueue.Dequeue();
      if (string.Equals(childByName.name, childName, cmp))
        return childByName;
      for (int index = 0; index < childByName.childCount; ++index)
        transformQueue.Enqueue(childByName.GetChild(index));
    }
    return (Transform) null;
  }

  private string GetFullPath(Transform t)
  {
    string fullPath = t.name;
    while ((UnityEngine.Object) t.parent != (UnityEngine.Object) null)
    {
      t = t.parent;
      fullPath = $"{t.name}/{fullPath}";
    }
    return fullPath;
  }

  public void deee()
  {
  }

  private void CollectAllBlendShape_Initialize()
  {
    new BS_Driver().CollectOnce(this.ModelSlot, this.groups, this.withMap);
  }

  public Transform FindBone(string targetBoneName)
  {
    Transform childByName = StylingBlenderDriver.FindChildByName(this.ParentBone, targetBoneName);
    int num = (UnityEngine.Object) childByName != (UnityEngine.Object) null ? 1 : 0;
    return childByName;
  }

  private void getLineAngle(Transform UpperArm, Transform childBone, int n)
  {
    Vector3 _up;
    Vector3 _front;
    this.setReferenceDir(UpperArm.parent, n, out _up, out _front);
    Vector3 rhs = Vector3.Normalize(childBone.transform.position - UpperArm.transform.position);
    float time1 = Mathf.Clamp01(Vector3.Dot(_up, rhs));
    float time2 = Mathf.Clamp01(Vector3.Dot(_front, rhs));
    float intput1 = Mathf.Clamp01(this.rampUp.Evaluate(time1));
    float intput2 = Mathf.Clamp01(this.rampFront.Evaluate(time2));
    double num1 = (double) intput1 / ((double) intput2 + (double) intput1);
    double num2 = (double) intput2 / ((double) intput2 + (double) intput1);
    this.setBS_Driver_Container(0, n, intput1);
    this.setBS_Driver_Container(1, n, intput2);
  }

  private void getElbowAngle(Transform Forearm, Transform ChildBone, int n)
  {
    Vector3 position = Forearm.position;
    Vector3 vector = Vector3.Normalize(ChildBone.position - position);
    Vector3 to = Vector3.Normalize(Forearm.parent.position - Forearm.position);
    Vector3 vector3 = (n == 0 ? 1f : -1f) * Forearm.forward;
    vector3.Normalize();
    Vector3 planeNormal = vector3;
    float intput = Mathf.Clamp01(this.rampForearm.Evaluate(this.getMapping(0.0f, 120f, 180f - Vector3.Angle(Vector3.ProjectOnPlane(vector, planeNormal), to))));
    this.setBS_Driver_Container(2, n, intput);
  }

  private void getElbow2Angle(Transform Forearm, Transform ChildBone, int n)
  {
    Vector3 position = Forearm.position;
    Vector3 vector = Vector3.Normalize(ChildBone.position - position);
    Vector3 to = Vector3.Normalize(Forearm.parent.position - Forearm.position);
    Vector3 vector3 = (n == 0 ? 1f : -1f) * Forearm.forward;
    vector3.Normalize();
    Vector3 planeNormal = vector3;
    float intput = Mathf.Clamp01(this.rampCalf.Evaluate(this.getMapping(0.0f, 130f, 180f - Vector3.Angle(Vector3.ProjectOnPlane(vector, planeNormal), to))));
    this.setBS_Driver_Container(3, n, intput);
  }

  private float getMapping(float minInput, float maxInput, float input)
  {
    return Mathf.InverseLerp(minInput, maxInput, input);
  }

  private void setBS_Driver_Container(int id, int n, float intput)
  {
    this.BS_conmt[n == 0 ? id : id + 4] = intput;
  }

  private void setBlendShape()
  {
    int index1 = 0;
    foreach (SkinnedMeshRenderer group in this.groups)
    {
      for (int index2 = 0; index2 < group.sharedMesh.blendShapeCount; ++index2)
      {
        group.SetBlendShapeWeight(index2, this.BS_conmt[this.withMap[index1]] * 100f);
        ++index1;
      }
    }
  }

  private void getRBFAngle(
    Transform Bip001_Clavicle,
    Transform Bip001_UpperArm,
    Transform bone03,
    int n)
  {
    int num = this.recordRestPoseAtStart ? 1 : 0;
    Quaternion localRotation = Bip001_UpperArm.localRotation;
    Quaternion b = Quaternion.Inverse(this.restPose[n]) * localRotation;
    this.lastDelta[n] = Quaternion.Slerp(this.lastDelta[n], b, Time.deltaTime * this.smooth);
    this.deltaEuler_L_UpperArm = this.lastDelta[n].eulerAngles;
    this.deltaEuler_L_UpperArm = this.NormalizeEuler(this.deltaEuler_L_UpperArm);
  }

  private void getRBRF(float[] x, float z, float d)
  {
    double num = (double) Vector3.Dot(Vector3.back, Vector3.up);
  }

  private Vector3 NormalizeEuler(Vector3 euler)
  {
    return new Vector3((double) euler.x > 180.0 ? euler.x - 360f : euler.x, (double) euler.y > 180.0 ? euler.y - 360f : euler.y, (double) euler.z > 180.0 ? euler.z - 360f : euler.z);
  }
}
