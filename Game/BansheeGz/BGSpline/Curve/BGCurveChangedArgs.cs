// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCurveChangedArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

public class BGCurveChangedArgs : EventArgs, ICloneable
{
  private static readonly BGCurveChangedArgs Instance = new BGCurveChangedArgs();
  private BGCurveChangedArgs.ChangeTypeEnum changeType;
  private BGCurve curve;
  private BGCurvePointI point;
  private string message;
  private BGCurveChangedArgs[] multipleChanges;

  public BGCurveChangedArgs.ChangeTypeEnum ChangeType => this.changeType;

  public BGCurve Curve => this.curve;

  public string Message => this.message;

  public BGCurveChangedArgs[] MultipleChanges => this.multipleChanges;

  private BGCurveChangedArgs()
  {
  }

  public static BGCurveChangedArgs GetInstance(
    BGCurve curve,
    BGCurveChangedArgs.ChangeTypeEnum type,
    string message)
  {
    BGCurveChangedArgs.Instance.curve = curve;
    BGCurveChangedArgs.Instance.changeType = type;
    BGCurveChangedArgs.Instance.message = message;
    BGCurveChangedArgs.Instance.multipleChanges = (BGCurveChangedArgs[]) null;
    BGCurveChangedArgs.Instance.point = (BGCurvePointI) null;
    return BGCurveChangedArgs.Instance;
  }

  public static BGCurveChangedArgs GetInstance(
    BGCurve curve,
    BGCurveChangedArgs[] changes,
    string changesInTransaction)
  {
    BGCurveChangedArgs.Instance.curve = curve;
    BGCurveChangedArgs.Instance.changeType = BGCurveChangedArgs.ChangeTypeEnum.Multiple;
    BGCurveChangedArgs.Instance.message = "changes in transaction";
    BGCurveChangedArgs.Instance.multipleChanges = changes;
    BGCurveChangedArgs.Instance.point = (BGCurvePointI) null;
    return BGCurveChangedArgs.Instance;
  }

  public static BGCurveChangedArgs GetInstance(
    BGCurve curve,
    BGCurvePointI point,
    string changesInTransaction)
  {
    BGCurveChangedArgs.Instance.curve = curve;
    BGCurveChangedArgs.Instance.changeType = BGCurveChangedArgs.ChangeTypeEnum.Point;
    BGCurveChangedArgs.Instance.message = "changes in transaction";
    BGCurveChangedArgs.Instance.point = point;
    return BGCurveChangedArgs.Instance;
  }

  public object Clone()
  {
    return (object) new BGCurveChangedArgs()
    {
      changeType = this.changeType,
      curve = this.curve,
      multipleChanges = this.multipleChanges,
      message = this.message,
      point = this.point
    };
  }

  protected bool Equals(BGCurveChangedArgs other)
  {
    return this.changeType == other.changeType && object.Equals((object) this.curve, (object) other.curve);
  }

  public override bool Equals(object obj)
  {
    if (obj == null)
      return false;
    if (this == obj)
      return true;
    return !(obj.GetType() != this.GetType()) && this.Equals((BGCurveChangedArgs) obj);
  }

  public override int GetHashCode()
  {
    return (int) this.changeType * 397 ^ ((UnityEngine.Object) this.curve != (UnityEngine.Object) null ? this.curve.GetHashCode() : 0);
  }

  public enum ChangeTypeEnum
  {
    Multiple,
    CurveTransform,
    Points,
    Point,
    Fields,
    Snap,
    Curve,
  }

  public class BeforeChange : EventArgs
  {
    public static readonly BGCurveChangedArgs.BeforeChange BeforeChangeInstance = new BGCurveChangedArgs.BeforeChange();
    public string Operation;

    private BeforeChange()
    {
    }

    public static BGCurveChangedArgs.BeforeChange GetInstance(string operation)
    {
      BGCurveChangedArgs.BeforeChange.BeforeChangeInstance.Operation = operation;
      return BGCurveChangedArgs.BeforeChange.BeforeChangeInstance;
    }
  }
}
