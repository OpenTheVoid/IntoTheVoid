// Decompiled with JetBrains decompiler
// Type: AngleCalculator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class AngleCalculator : MonoBehaviour
{
  private const int PointCount = 4;
  private readonly int[] PointOrderStandard = new int[4]
  {
    0,
    1,
    2,
    3
  };
  private readonly int[] PointOrderOperation = new int[4]
  {
    0,
    1,
    2,
    3
  };
  [SerializeField]
  private AngleCalculator.KeyPoint[] _points = new AngleCalculator.KeyPoint[4];
  [Header("standard")]
  [SerializeField]
  private Toggle _clockwiseS;
  [SerializeField]
  private Text _clockwiseSText;
  [SerializeField]
  private Toggle _right;
  [SerializeField]
  private Toggle _bottom;
  [SerializeField]
  private Toggle _left;
  [SerializeField]
  private Toggle _top;
  [Header("operation")]
  [SerializeField]
  private Toggle _clockwiseO;
  [SerializeField]
  private Text _clockwiseOText;
  [SerializeField]
  private Button _add90;
  [SerializeField]
  private Button _add180;
  [SerializeField]
  private Button _minus90;
  [SerializeField]
  private Button _minus180;
  [SerializeField]
  private Button _reset;
  [SerializeField]
  private Text _debug;
  private Toggle _currentOriginPoint;

  private void Start()
  {
    this._clockwiseS.onValueChanged.AddListener(new UnityAction<bool>(this.Standard_ResetClockWise));
    this._right.onValueChanged.AddListener((UnityAction<bool>) (b =>
    {
      this._currentOriginPoint = this._right;
      this.Standard_ResetOriginPoint(b, this.PointOrderStandard[0]);
    }));
    this._bottom.onValueChanged.AddListener((UnityAction<bool>) (b =>
    {
      this._currentOriginPoint = this._bottom;
      this.Standard_ResetOriginPoint(b, this.PointOrderStandard[1]);
    }));
    this._left.onValueChanged.AddListener((UnityAction<bool>) (b =>
    {
      this._currentOriginPoint = this._left;
      this.Standard_ResetOriginPoint(b, this.PointOrderStandard[2]);
    }));
    this._top.onValueChanged.AddListener((UnityAction<bool>) (b =>
    {
      this._currentOriginPoint = this._top;
      this.Standard_ResetOriginPoint(b, this.PointOrderStandard[3]);
    }));
    this._clockwiseO.onValueChanged.AddListener(new UnityAction<bool>(this.Operation_ResetClockWise));
    this._add90.onClick.AddListener((UnityAction) (() => this.Operation_AddAngleOffset(90)));
    this._add180.onClick.AddListener((UnityAction) (() => this.Operation_AddAngleOffset(180)));
    this._minus90.onClick.AddListener((UnityAction) (() => this.Operation_AddAngleOffset(-90)));
    this._minus180.onClick.AddListener((UnityAction) (() => this.Operation_AddAngleOffset(-180)));
    this._reset.onClick.AddListener(new UnityAction(this.Operation_ResetAngle));
    this._right.isOn = true;
    this.Operation_ResetAngle();
  }

  private void Standard_ResetClockWise(bool clockwise)
  {
    this._clockwiseSText.text = clockwise ? "Clockwise" : "Anticlockwise";
    for (int index = 0; index < 4; ++index)
      this.PointOrderStandard[index] = AngleCalculator.GetClockwiseIndex(this.PointOrderStandard[index]);
    this._currentOriginPoint.onValueChanged.Invoke(true);
    this.Operation_ResetAngle();
  }

  private void Standard_ResetOriginPoint(bool set, int index)
  {
    if (!set)
      return;
    int num = 4 - index;
    for (int index1 = 0; index1 < 4; ++index1)
    {
      int index2 = (index1 + num) % 4;
      this._points[this.PointOrderStandard[index1]].Standard_ResetAngle(index2, this._clockwiseS.isOn);
    }
  }

  private void Operation_ResetClockWise(bool clockwise)
  {
    this._clockwiseOText.text = clockwise ? "Clockwise" : "Anticlockwise";
    for (int index = 0; index < 4; ++index)
      this.PointOrderOperation[index] = AngleCalculator.GetClockwiseIndex(this.PointOrderOperation[index]);
    this.Operation_ResetAngle();
  }

  private void Operation_ResetAngle()
  {
    for (int index = 0; index < 4; ++index)
      this._points[index].Operation_ResetAngle(this.PointOrderOperation[index], this._clockwiseO.isOn);
    this._debug.text = "";
  }

  private void Operation_AddAngleOffset(int offset)
  {
    for (int index = 0; index < 4; ++index)
      this._points[index].Operation_AddAngleOffset(offset, this._clockwiseO.isOn);
    if (offset > 0)
      this._debug.text += "+";
    this._debug.text += offset.ToString();
  }

  private static int GetClockwiseIndex(int index) => (4 - index) % 4;

  private static int ClampAngle(int angle)
  {
    if (angle < 0)
      angle += 360;
    else if (angle > 360)
      angle -= 360;
    return angle;
  }

  [Serializable]
  public class KeyPoint
  {
    [SerializeField]
    private Text _textS0;
    [SerializeField]
    private Text _textS1;
    [SerializeField]
    private Text _textO0;
    [SerializeField]
    private Text _textO1;
    private int _angleS0;
    private int _angleS1;
    private int _angleO0;
    private int _angleO1;

    public void Standard_ResetAngle(int index, bool clockwise)
    {
      this.SetAngle(index * 90, out this._angleS0, out this._angleS1, clockwise);
      this._textS0.text = this._angleS0.ToString();
      this._textS1.text = this._angleS1.ToString();
    }

    public void Operation_ResetAngle(int index, bool clockwise)
    {
      this.SetAngle(index * 90, out this._angleO0, out this._angleO1, clockwise);
      this._textO0.text = this._angleO0.ToString();
      this._textO1.text = this._angleO1.ToString();
    }

    public void Operation_AddAngleOffset(int offset, bool clockwise)
    {
      this.SetAngle(AngleCalculator.ClampAngle(this._angleO0 + offset), out this._angleO0, out this._angleO1, clockwise);
      this._textO0.text = this._angleO0.ToString();
      this._textO1.text = this._angleO1.ToString();
    }

    private void SetAngle(int angle, out int angleA, out int angleB, bool clockwise)
    {
      if (angle == 0 || angle == 360)
      {
        if (clockwise)
        {
          angleA = 360;
          angleB = 0;
        }
        else
        {
          angleA = 0;
          angleB = 360;
        }
      }
      else
        angleA = angleB = angle;
    }
  }
}
