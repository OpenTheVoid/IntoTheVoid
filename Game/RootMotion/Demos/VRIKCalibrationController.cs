// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.VRIKCalibrationController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class VRIKCalibrationController : MonoBehaviour
{
  [Tooltip("Reference to the VRIK component on the avatar.")]
  public VRIK ik;
  [Tooltip("The settings for VRIK calibration.")]
  public VRIKCalibrator.Settings settings;
  [Tooltip("The HMD.")]
  public Transform headTracker;
  [Tooltip("(Optional) A tracker placed anywhere on the body of the player, preferrably close to the pelvis, on the belt area.")]
  public Transform bodyTracker;
  [Tooltip("(Optional) A tracker or hand controller device placed anywhere on or in the player's left hand.")]
  public Transform leftHandTracker;
  [Tooltip("(Optional) A tracker or hand controller device placed anywhere on or in the player's right hand.")]
  public Transform rightHandTracker;
  [Tooltip("(Optional) A tracker placed anywhere on the ankle or toes of the player's left leg.")]
  public Transform leftFootTracker;
  [Tooltip("(Optional) A tracker placed anywhere on the ankle or toes of the player's right leg.")]
  public Transform rightFootTracker;
  [Header("Data stored by Calibration")]
  public VRIKCalibrator.CalibrationData data = new VRIKCalibrator.CalibrationData();

  private void LateUpdate()
  {
    if (Input.GetKeyDown(KeyCode.C))
      this.data = VRIKCalibrator.Calibrate(this.ik, this.settings, this.headTracker, this.bodyTracker, this.leftHandTracker, this.rightHandTracker, this.leftFootTracker, this.rightFootTracker);
    if (Input.GetKeyDown(KeyCode.D))
    {
      if ((double) this.data.scale == 0.0)
        Debug.LogError((object) "No Calibration Data to calibrate to, please calibrate with settings first.");
      else
        VRIKCalibrator.Calibrate(this.ik, this.data, this.headTracker, this.bodyTracker, this.leftHandTracker, this.rightHandTracker, this.leftFootTracker, this.rightFootTracker);
    }
    if (!Input.GetKeyDown(KeyCode.S))
      return;
    if ((double) this.data.scale == 0.0)
      Debug.LogError((object) "Avatar needs to be calibrated before RecalibrateScale is called.");
    VRIKCalibrator.RecalibrateScale(this.ik, this.settings);
  }
}
