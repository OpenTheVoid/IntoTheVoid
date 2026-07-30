// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.LayoutGroupFix
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[DisallowMultipleComponent]
[AddComponentMenu("Hex UI/Layout/Layout Group Fix")]
public class LayoutGroupFix : MonoBehaviour
{
  [SerializeField]
  private bool fixOnEnable = true;
  [SerializeField]
  private bool fixWithDelay = true;
  [SerializeField]
  private LayoutGroupFix.RebuildMethod rebuildMethod;
  private float fixDelay = 0.025f;

  private void OnEnable()
  {
    if (!this.fixWithDelay && this.fixOnEnable && this.rebuildMethod == LayoutGroupFix.RebuildMethod.ForceRebuild)
      this.ForceRebuild();
    else if (!this.fixWithDelay && this.fixOnEnable && this.rebuildMethod == LayoutGroupFix.RebuildMethod.MarkRebuild)
    {
      this.MarkRebuild();
    }
    else
    {
      if (!this.fixWithDelay)
        return;
      this.StartCoroutine(this.FixDelay());
    }
  }

  public void FixLayout()
  {
    if (!this.fixWithDelay && this.rebuildMethod == LayoutGroupFix.RebuildMethod.ForceRebuild)
      this.ForceRebuild();
    else if (!this.fixWithDelay && this.rebuildMethod == LayoutGroupFix.RebuildMethod.MarkRebuild)
      this.MarkRebuild();
    else
      this.StartCoroutine(this.FixDelay());
  }

  private void ForceRebuild()
  {
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
  }

  private void MarkRebuild()
  {
    LayoutRebuilder.MarkLayoutForRebuild(this.GetComponent<RectTransform>());
  }

  private IEnumerator FixDelay()
  {
    yield return (object) new WaitForSecondsRealtime(this.fixDelay);
    if (this.rebuildMethod == LayoutGroupFix.RebuildMethod.ForceRebuild)
      this.ForceRebuild();
    else if (this.rebuildMethod == LayoutGroupFix.RebuildMethod.MarkRebuild)
      this.MarkRebuild();
  }

  public enum RebuildMethod
  {
    ForceRebuild,
    MarkRebuild,
  }
}
