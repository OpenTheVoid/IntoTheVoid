// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Circle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class Circle
{
  [SerializeField]
  private float xAxis;
  [SerializeField]
  private float yAxis;
  [SerializeField]
  private int steps;

  public float X
  {
    get => this.xAxis;
    set => this.xAxis = value;
  }

  public float Y
  {
    get => this.yAxis;
    set => this.yAxis = value;
  }

  public int Steps
  {
    get => this.steps;
    set => this.steps = value;
  }

  public Circle(float radius)
  {
    this.xAxis = radius;
    this.yAxis = radius;
    this.steps = 1;
  }

  public Circle(float radius, int steps)
  {
    this.xAxis = radius;
    this.yAxis = radius;
    this.steps = steps;
  }

  public Circle(float xAxis, float yAxis)
  {
    this.xAxis = xAxis;
    this.yAxis = yAxis;
    this.steps = 10;
  }

  public Circle(float xAxis, float yAxis, int steps)
  {
    this.xAxis = xAxis;
    this.yAxis = yAxis;
    this.steps = steps;
  }

  public Vector2 Evaluate(float t)
  {
    double f = Math.PI / 180.0 * (double) (360f / (float) this.steps) * (double) t;
    return new Vector2(Mathf.Sin((float) f) * this.xAxis, Mathf.Cos((float) f) * this.yAxis);
  }

  public void Evaluate(float t, out Vector2 eval)
  {
    float f = (float) Math.PI / 180f * (360f / (float) this.steps) * t;
    eval.x = Mathf.Sin(f) * this.xAxis;
    eval.y = Mathf.Cos(f) * this.yAxis;
  }
}
