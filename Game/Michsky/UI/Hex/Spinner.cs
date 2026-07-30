// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.Spinner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[AddComponentMenu("Hex UI/Animation/Spinner")]
public class Spinner : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private RectTransform objectToSpin;
  [Header("Settings")]
  [SerializeField]
  [Range(0.1f, 50f)]
  private float speed = 10f;
  [SerializeField]
  private Spinner.Direction direction;
  private float currentPos;

  private void Awake()
  {
    if (!((Object) this.objectToSpin == (Object) null))
      return;
    this.enabled = false;
  }

  private void Update()
  {
    if (this.direction == Spinner.Direction.Clockwise)
    {
      this.currentPos -= this.speed * 100f * Time.unscaledDeltaTime;
      if ((double) this.currentPos >= 360.0)
        this.currentPos = 0.0f;
    }
    else if (this.direction == Spinner.Direction.CounterClockwise)
    {
      this.currentPos += this.speed * 100f * Time.unscaledDeltaTime;
      if ((double) this.currentPos <= -360.0)
        this.currentPos = 0.0f;
    }
    this.objectToSpin.localRotation = Quaternion.Euler(0.0f, 0.0f, this.currentPos);
  }

  public enum Direction
  {
    Clockwise,
    CounterClockwise,
  }
}
