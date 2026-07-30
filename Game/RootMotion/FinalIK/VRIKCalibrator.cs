// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.VRIKCalibrator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

public static class VRIKCalibrator
{
  public static void RecalibrateScale(VRIK ik, VRIKCalibrator.Settings settings)
  {
    float num = (float) (((double) ik.solver.spine.headTarget.position.y - (double) ik.references.root.position.y) / ((double) ik.references.head.position.y - (double) ik.references.root.position.y));
    ik.references.root.localScale *= num * settings.scaleMlp;
  }

  public static VRIKCalibrator.CalibrationData Calibrate(
    VRIK ik,
    VRIKCalibrator.Settings settings,
    Transform headTracker,
    Transform bodyTracker = null,
    Transform leftHandTracker = null,
    Transform rightHandTracker = null,
    Transform leftFootTracker = null,
    Transform rightFootTracker = null)
  {
    if (!ik.solver.initiated)
    {
      Debug.LogError((object) "Can not calibrate before VRIK has initiated.");
      return (VRIKCalibrator.CalibrationData) null;
    }
    if ((UnityEngine.Object) headTracker == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Can not calibrate VRIK without the head tracker.");
      return (VRIKCalibrator.CalibrationData) null;
    }
    VRIKCalibrator.CalibrationData calibrationData = new VRIKCalibrator.CalibrationData();
    ik.solver.FixTransforms();
    Vector3 position = headTracker.position + headTracker.rotation * Quaternion.LookRotation(settings.headTrackerForward, settings.headTrackerUp) * settings.headOffset;
    Vector3 forward = (headTracker.rotation * settings.headTrackerForward) with
    {
      y = 0.0f
    };
    ik.references.root.SetPositionAndRotation(new Vector3(position.x, ik.references.root.position.y, position.z), Quaternion.LookRotation(forward));
    Transform transform1 = (UnityEngine.Object) ik.solver.spine.headTarget == (UnityEngine.Object) null ? new GameObject("Head Target").transform : ik.solver.spine.headTarget;
    transform1.SetPositionAndRotation(position, ik.references.head.rotation);
    transform1.parent = headTracker;
    ik.solver.spine.headTarget = transform1;
    float num1 = (float) (((double) transform1.position.y - (double) ik.references.root.position.y) / ((double) ik.references.head.position.y - (double) ik.references.root.position.y));
    ik.references.root.localScale *= num1 * settings.scaleMlp;
    if ((UnityEngine.Object) bodyTracker != (UnityEngine.Object) null)
    {
      Transform transform2 = (UnityEngine.Object) ik.solver.spine.pelvisTarget == (UnityEngine.Object) null ? new GameObject("Pelvis Target").transform : ik.solver.spine.pelvisTarget;
      transform2.SetPositionAndRotation(ik.references.pelvis.position, ik.references.pelvis.rotation);
      transform2.parent = bodyTracker;
      ik.solver.spine.pelvisTarget = transform2;
      ik.solver.spine.pelvisPositionWeight = settings.pelvisPositionWeight;
      ik.solver.spine.pelvisRotationWeight = settings.pelvisRotationWeight;
      ik.solver.plantFeet = false;
      ik.solver.spine.maxRootAngle = 180f;
    }
    else if ((UnityEngine.Object) leftFootTracker != (UnityEngine.Object) null && (UnityEngine.Object) rightFootTracker != (UnityEngine.Object) null)
      ik.solver.spine.maxRootAngle = 0.0f;
    if ((UnityEngine.Object) leftHandTracker != (UnityEngine.Object) null)
    {
      Transform transform3 = (UnityEngine.Object) ik.solver.leftArm.target == (UnityEngine.Object) null ? new GameObject("Left Hand Target").transform : ik.solver.leftArm.target;
      Vector3 upAxis = Vector3.Cross(ik.solver.leftArm.wristToPalmAxis, ik.solver.leftArm.palmToThumbAxis);
      transform3.SetPositionAndRotation(leftHandTracker.position + leftHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp) * settings.handOffset, QuaTools.MatchRotation(leftHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp), settings.handTrackerForward, settings.handTrackerUp, ik.solver.leftArm.wristToPalmAxis, upAxis));
      transform3.parent = leftHandTracker;
      ik.solver.leftArm.target = transform3;
      ik.solver.leftArm.positionWeight = 1f;
      ik.solver.leftArm.rotationWeight = 1f;
    }
    else
    {
      ik.solver.leftArm.positionWeight = 0.0f;
      ik.solver.leftArm.rotationWeight = 0.0f;
    }
    if ((UnityEngine.Object) rightHandTracker != (UnityEngine.Object) null)
    {
      Transform transform4 = (UnityEngine.Object) ik.solver.rightArm.target == (UnityEngine.Object) null ? new GameObject("Right Hand Target").transform : ik.solver.rightArm.target;
      Vector3 upAxis = -Vector3.Cross(ik.solver.rightArm.wristToPalmAxis, ik.solver.rightArm.palmToThumbAxis);
      transform4.SetPositionAndRotation(rightHandTracker.position + rightHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp) * settings.handOffset, QuaTools.MatchRotation(rightHandTracker.rotation * Quaternion.LookRotation(settings.handTrackerForward, settings.handTrackerUp), settings.handTrackerForward, settings.handTrackerUp, ik.solver.rightArm.wristToPalmAxis, upAxis));
      transform4.parent = rightHandTracker;
      ik.solver.rightArm.target = transform4;
      ik.solver.rightArm.positionWeight = 1f;
      ik.solver.rightArm.rotationWeight = 1f;
    }
    else
    {
      ik.solver.rightArm.positionWeight = 0.0f;
      ik.solver.rightArm.rotationWeight = 0.0f;
    }
    if ((UnityEngine.Object) leftFootTracker != (UnityEngine.Object) null)
      VRIKCalibrator.CalibrateLeg(settings, leftFootTracker, ik.solver.leftLeg, (UnityEngine.Object) ik.references.leftToes != (UnityEngine.Object) null ? ik.references.leftToes : ik.references.leftFoot, ik.references.root.forward, true);
    if ((UnityEngine.Object) rightFootTracker != (UnityEngine.Object) null)
      VRIKCalibrator.CalibrateLeg(settings, rightFootTracker, ik.solver.rightLeg, (UnityEngine.Object) ik.references.rightToes != (UnityEngine.Object) null ? ik.references.rightToes : ik.references.rightFoot, ik.references.root.forward, false);
    int num2 = (UnityEngine.Object) bodyTracker != (UnityEngine.Object) null ? 1 : (!((UnityEngine.Object) leftFootTracker != (UnityEngine.Object) null) ? 0 : ((UnityEngine.Object) rightFootTracker != (UnityEngine.Object) null ? 1 : 0));
    VRIKRootController vrikRootController = ik.references.root.GetComponent<VRIKRootController>();
    if (num2 != 0)
    {
      if ((UnityEngine.Object) vrikRootController == (UnityEngine.Object) null)
        vrikRootController = ik.references.root.gameObject.AddComponent<VRIKRootController>();
      vrikRootController.Calibrate();
    }
    else if ((UnityEngine.Object) vrikRootController != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) vrikRootController);
    ik.solver.spine.minHeadHeight = 0.0f;
    ik.solver.locomotion.weight = !((UnityEngine.Object) bodyTracker == (UnityEngine.Object) null) || !((UnityEngine.Object) leftFootTracker == (UnityEngine.Object) null) || !((UnityEngine.Object) rightFootTracker == (UnityEngine.Object) null) ? 0.0f : 1f;
    calibrationData.scale = ik.references.root.localScale.y;
    calibrationData.head = new VRIKCalibrator.CalibrationData.Target(ik.solver.spine.headTarget);
    calibrationData.pelvis = new VRIKCalibrator.CalibrationData.Target(ik.solver.spine.pelvisTarget);
    calibrationData.leftHand = new VRIKCalibrator.CalibrationData.Target(ik.solver.leftArm.target);
    calibrationData.rightHand = new VRIKCalibrator.CalibrationData.Target(ik.solver.rightArm.target);
    calibrationData.leftFoot = new VRIKCalibrator.CalibrationData.Target(ik.solver.leftLeg.target);
    calibrationData.rightFoot = new VRIKCalibrator.CalibrationData.Target(ik.solver.rightLeg.target);
    calibrationData.leftLegGoal = new VRIKCalibrator.CalibrationData.Target(ik.solver.leftLeg.bendGoal);
    calibrationData.rightLegGoal = new VRIKCalibrator.CalibrationData.Target(ik.solver.rightLeg.bendGoal);
    calibrationData.pelvisTargetRight = (UnityEngine.Object) vrikRootController != (UnityEngine.Object) null ? vrikRootController.pelvisTargetRight : Vector3.zero;
    calibrationData.pelvisPositionWeight = ik.solver.spine.pelvisPositionWeight;
    calibrationData.pelvisRotationWeight = ik.solver.spine.pelvisRotationWeight;
    return calibrationData;
  }

  private static void CalibrateLeg(
    VRIKCalibrator.Settings settings,
    Transform tracker,
    IKSolverVR.Leg leg,
    Transform lastBone,
    Vector3 rootForward,
    bool isLeft)
  {
    string str = isLeft ? "Left" : "Right";
    Transform transform1 = (UnityEngine.Object) leg.target == (UnityEngine.Object) null ? new GameObject(str + " Foot Target").transform : leg.target;
    Vector3 forward = (tracker.rotation * Quaternion.LookRotation(settings.footTrackerForward, settings.footTrackerUp) * Vector3.forward) with
    {
      y = 0.0f
    };
    Quaternion quaternion = Quaternion.LookRotation(forward);
    float x = isLeft ? settings.footInwardOffset : -settings.footInwardOffset;
    transform1.position = tracker.position + quaternion * new Vector3(x, 0.0f, settings.footForwardOffset);
    transform1.SetPositionAndRotation(new Vector3(transform1.position.x, lastBone.position.y, transform1.position.z), lastBone.rotation);
    Vector3 vector3_1 = AxisTools.GetAxisVectorToDirection(lastBone, rootForward);
    if ((double) Vector3.Dot(lastBone.rotation * vector3_1, rootForward) < 0.0)
      vector3_1 = -vector3_1;
    Vector3 vector3_2 = Quaternion.Inverse(Quaternion.LookRotation(transform1.rotation * vector3_1)) * forward;
    float num1 = Mathf.Atan2(vector3_2.x, vector3_2.z) * 57.29578f;
    float num2 = isLeft ? settings.footHeadingOffset : -settings.footHeadingOffset;
    transform1.rotation = Quaternion.AngleAxis(num1 + num2, Vector3.up) * transform1.rotation;
    transform1.parent = tracker;
    leg.target = transform1;
    leg.positionWeight = 1f;
    leg.rotationWeight = 1f;
    Transform transform2 = (UnityEngine.Object) leg.bendGoal == (UnityEngine.Object) null ? new GameObject(str + " Leg Bend Goal").transform : leg.bendGoal;
    transform2.position = lastBone.position + quaternion * Vector3.forward + quaternion * Vector3.up;
    transform2.parent = tracker;
    leg.bendGoal = transform2;
    leg.bendGoalWeight = 1f;
  }

  public static void Calibrate(
    VRIK ik,
    VRIKCalibrator.CalibrationData data,
    Transform headTracker,
    Transform bodyTracker = null,
    Transform leftHandTracker = null,
    Transform rightHandTracker = null,
    Transform leftFootTracker = null,
    Transform rightFootTracker = null)
  {
    if (!ik.solver.initiated)
      Debug.LogError((object) "Can not calibrate before VRIK has initiated.");
    else if ((UnityEngine.Object) headTracker == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Can not calibrate VRIK without the head tracker.");
    }
    else
    {
      ik.solver.FixTransforms();
      Transform t1 = (UnityEngine.Object) ik.solver.spine.headTarget == (UnityEngine.Object) null ? new GameObject("Head Target").transform : ik.solver.spine.headTarget;
      t1.parent = headTracker;
      data.head.SetTo(t1);
      ik.solver.spine.headTarget = t1;
      ik.references.root.localScale = data.scale * Vector3.one;
      if ((UnityEngine.Object) bodyTracker != (UnityEngine.Object) null)
      {
        Transform t2 = (UnityEngine.Object) ik.solver.spine.pelvisTarget == (UnityEngine.Object) null ? new GameObject("Pelvis Target").transform : ik.solver.spine.pelvisTarget;
        t2.parent = bodyTracker;
        data.pelvis.SetTo(t2);
        ik.solver.spine.pelvisTarget = t2;
        ik.solver.spine.pelvisPositionWeight = data.pelvisPositionWeight;
        ik.solver.spine.pelvisRotationWeight = data.pelvisRotationWeight;
        ik.solver.plantFeet = false;
        ik.solver.spine.maxRootAngle = 180f;
      }
      else if ((UnityEngine.Object) leftFootTracker != (UnityEngine.Object) null && (UnityEngine.Object) rightFootTracker != (UnityEngine.Object) null)
        ik.solver.spine.maxRootAngle = 0.0f;
      if ((UnityEngine.Object) leftHandTracker != (UnityEngine.Object) null)
      {
        Transform t3 = (UnityEngine.Object) ik.solver.leftArm.target == (UnityEngine.Object) null ? new GameObject("Left Hand Target").transform : ik.solver.leftArm.target;
        t3.parent = leftHandTracker;
        data.leftHand.SetTo(t3);
        ik.solver.leftArm.target = t3;
        ik.solver.leftArm.positionWeight = 1f;
        ik.solver.leftArm.rotationWeight = 1f;
      }
      else
      {
        ik.solver.leftArm.positionWeight = 0.0f;
        ik.solver.leftArm.rotationWeight = 0.0f;
      }
      if ((UnityEngine.Object) rightHandTracker != (UnityEngine.Object) null)
      {
        Transform t4 = (UnityEngine.Object) ik.solver.rightArm.target == (UnityEngine.Object) null ? new GameObject("Right Hand Target").transform : ik.solver.rightArm.target;
        t4.parent = rightHandTracker;
        data.rightHand.SetTo(t4);
        ik.solver.rightArm.target = t4;
        ik.solver.rightArm.positionWeight = 1f;
        ik.solver.rightArm.rotationWeight = 1f;
      }
      else
      {
        ik.solver.rightArm.positionWeight = 0.0f;
        ik.solver.rightArm.rotationWeight = 0.0f;
      }
      if ((UnityEngine.Object) leftFootTracker != (UnityEngine.Object) null)
        VRIKCalibrator.CalibrateLeg(data, leftFootTracker, ik.solver.leftLeg, (UnityEngine.Object) ik.references.leftToes != (UnityEngine.Object) null ? ik.references.leftToes : ik.references.leftFoot, ik.references.root.forward, true);
      if ((UnityEngine.Object) rightFootTracker != (UnityEngine.Object) null)
        VRIKCalibrator.CalibrateLeg(data, rightFootTracker, ik.solver.rightLeg, (UnityEngine.Object) ik.references.rightToes != (UnityEngine.Object) null ? ik.references.rightToes : ik.references.rightFoot, ik.references.root.forward, false);
      int num = (UnityEngine.Object) bodyTracker != (UnityEngine.Object) null ? 1 : (!((UnityEngine.Object) leftFootTracker != (UnityEngine.Object) null) ? 0 : ((UnityEngine.Object) rightFootTracker != (UnityEngine.Object) null ? 1 : 0));
      VRIKRootController vrikRootController = ik.references.root.GetComponent<VRIKRootController>();
      if (num != 0)
      {
        if ((UnityEngine.Object) vrikRootController == (UnityEngine.Object) null)
          vrikRootController = ik.references.root.gameObject.AddComponent<VRIKRootController>();
        vrikRootController.Calibrate(data);
      }
      else if ((UnityEngine.Object) vrikRootController != (UnityEngine.Object) null)
        UnityEngine.Object.Destroy((UnityEngine.Object) vrikRootController);
      ik.solver.spine.minHeadHeight = 0.0f;
      ik.solver.locomotion.weight = !((UnityEngine.Object) bodyTracker == (UnityEngine.Object) null) || !((UnityEngine.Object) leftFootTracker == (UnityEngine.Object) null) || !((UnityEngine.Object) rightFootTracker == (UnityEngine.Object) null) ? 0.0f : 1f;
    }
  }

  private static void CalibrateLeg(
    VRIKCalibrator.CalibrationData data,
    Transform tracker,
    IKSolverVR.Leg leg,
    Transform lastBone,
    Vector3 rootForward,
    bool isLeft)
  {
    string str = isLeft ? "Left" : "Right";
    Transform t1 = (UnityEngine.Object) leg.target == (UnityEngine.Object) null ? new GameObject(str + " Foot Target").transform : leg.target;
    t1.parent = tracker;
    if (isLeft)
      data.leftFoot.SetTo(t1);
    else
      data.rightFoot.SetTo(t1);
    leg.target = t1;
    leg.positionWeight = 1f;
    leg.rotationWeight = 1f;
    Transform t2 = (UnityEngine.Object) leg.bendGoal == (UnityEngine.Object) null ? new GameObject(str + " Leg Bend Goal").transform : leg.bendGoal;
    t2.parent = tracker;
    if (isLeft)
      data.leftLegGoal.SetTo(t2);
    else
      data.rightLegGoal.SetTo(t2);
    leg.bendGoal = t2;
    leg.bendGoalWeight = 1f;
  }

  [Serializable]
  public class Settings
  {
    [Tooltip("Multiplies character scale")]
    public float scaleMlp = 1f;
    [Tooltip("Local axis of the HMD facing forward.")]
    public Vector3 headTrackerForward = Vector3.forward;
    [Tooltip("Local axis of the HMD facing up.")]
    public Vector3 headTrackerUp = Vector3.up;
    [Tooltip("Local axis of the body tracker towards the player's forward direction.")]
    public Vector3 bodyTrackerForward = Vector3.forward;
    [Tooltip("Local axis of the body tracker towards the up direction.")]
    public Vector3 bodyTrackerUp = Vector3.up;
    [Tooltip("Local axis of the hand trackers pointing from the wrist towards the palm.")]
    public Vector3 handTrackerForward = Vector3.forward;
    [Tooltip("Local axis of the hand trackers pointing in the direction of the surface normal of the back of the hand.")]
    public Vector3 handTrackerUp = Vector3.up;
    [Tooltip("Local axis of the foot trackers towards the player's forward direction.")]
    public Vector3 footTrackerForward = Vector3.forward;
    [Tooltip("Local axis of the foot tracker towards the up direction.")]
    public Vector3 footTrackerUp = Vector3.up;
    [Space(10f)]
    [Tooltip("Offset of the head bone from the HMD in (headTrackerForward, headTrackerUp) space relative to the head tracker.")]
    public Vector3 headOffset;
    [Tooltip("Offset of the hand bones from the hand trackers in (handTrackerForward, handTrackerUp) space relative to the hand trackers.")]
    public Vector3 handOffset;
    [Tooltip("Forward offset of the foot bones from the foot trackers.")]
    public float footForwardOffset;
    [Tooltip("Inward offset of the foot bones from the foot trackers.")]
    public float footInwardOffset;
    [Tooltip("Used for adjusting foot heading relative to the foot trackers.")]
    [Range(-180f, 180f)]
    public float footHeadingOffset;
    [Range(0.0f, 1f)]
    public float pelvisPositionWeight = 1f;
    [Range(0.0f, 1f)]
    public float pelvisRotationWeight = 1f;
  }

  [Serializable]
  public class CalibrationData
  {
    public float scale;
    public VRIKCalibrator.CalibrationData.Target head;
    public VRIKCalibrator.CalibrationData.Target leftHand;
    public VRIKCalibrator.CalibrationData.Target rightHand;
    public VRIKCalibrator.CalibrationData.Target pelvis;
    public VRIKCalibrator.CalibrationData.Target leftFoot;
    public VRIKCalibrator.CalibrationData.Target rightFoot;
    public VRIKCalibrator.CalibrationData.Target leftLegGoal;
    public VRIKCalibrator.CalibrationData.Target rightLegGoal;
    public Vector3 pelvisTargetRight;
    public float pelvisPositionWeight;
    public float pelvisRotationWeight;

    [Serializable]
    public class Target
    {
      public bool used;
      public Vector3 localPosition;
      public Quaternion localRotation;

      public Target(Transform t)
      {
        this.used = (UnityEngine.Object) t != (UnityEngine.Object) null;
        if (!this.used)
          return;
        this.localPosition = t.localPosition;
        this.localRotation = t.localRotation;
      }

      public void SetTo(Transform t)
      {
        if (!this.used)
          return;
        t.localPosition = this.localPosition;
        t.localRotation = this.localRotation;
      }
    }
  }
}
