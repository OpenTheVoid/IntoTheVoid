// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Extra.PressureLevelBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Extra;

public class PressureLevelBinding : MonoBehaviour
{
  private InputRig rig;
  [Tooltip("Source axis name")]
  public string sourceAxis;
  private int sourceAxisId;
  public List<PressureLevelBinding.RangeConfig> rangeConfigList;

  public PressureLevelBinding()
  {
    this.rangeConfigList = new List<PressureLevelBinding.RangeConfig>((IEnumerable<PressureLevelBinding.RangeConfig>) new PressureLevelBinding.RangeConfig[1]
    {
      new PressureLevelBinding.RangeConfig()
    });
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) this.rig == (UnityEngine.Object) null)
      this.rig = this.GetComponentInParent<InputRig>();
    if (!((UnityEngine.Object) this.rig != (UnityEngine.Object) null))
      return;
    this.rig.onAddExtraInput += new Action(this.UpdateRanges);
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this.rig != (UnityEngine.Object) null))
      return;
    this.rig.onAddExtraInput -= new Action(this.UpdateRanges);
  }

  protected void UpdateRanges()
  {
    if ((UnityEngine.Object) this.rig == (UnityEngine.Object) null || string.IsNullOrEmpty(this.sourceAxis))
      return;
    float axisRaw = this.rig.GetAxisRaw(this.sourceAxis, ref this.sourceAxisId);
    for (int index = 0; index < this.rangeConfigList.Count; ++index)
      this.rangeConfigList[index].Update(this.rig, axisRaw);
  }

  [Serializable]
  public class RangeConfig
  {
    [Range(-1f, 1f)]
    public float min = 0.5f;
    [Range(-1f, 1f)]
    public float max = 1f;
    [Tooltip("Target key code.")]
    public KeyCode keyTarget;
    [Tooltip("Target axis name.")]
    public string axisTarget = "";
    public bool positiveAxisSide = true;
    private int cachedAxisId;

    public void Update(InputRig rig, float val)
    {
      if ((double) val < (double) this.min || (double) val > (double) this.max)
        return;
      if (this.keyTarget != KeyCode.None)
        rig.SetKeyCode(this.keyTarget);
      if (string.IsNullOrEmpty(this.axisTarget))
        return;
      rig.SetAxisDigital(this.axisTarget, ref this.cachedAxisId, !this.positiveAxisSide);
    }
  }
}
