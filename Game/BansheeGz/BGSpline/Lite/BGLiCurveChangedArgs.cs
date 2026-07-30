// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveChangedArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

public class BGLiCurveChangedArgs : EventArgs, ICloneable
{
  private static readonly BGLiCurveChangedArgs Instance = new BGLiCurveChangedArgs();
  private BGLiCurveChangedArgs.ChangeTypeEnum changeType;
  private BGLiCurve curve;
  private BGLiCurvePoint point;
  private string message;
  private BGLiCurveChangedArgs[] multipleChanges;

  public BGLiCurveChangedArgs.ChangeTypeEnum ChangeType => this.changeType;

  public BGLiCurve Curve => this.curve;

  public string Message => this.message;

  public BGLiCurveChangedArgs[] MultipleChanges => this.multipleChanges;

  private BGLiCurveChangedArgs()
  {
  }

  public static BGLiCurveChangedArgs GetInstance(
    BGLiCurve curve,
    BGLiCurveChangedArgs.ChangeTypeEnum type,
    string message)
  {
    BGLiCurveChangedArgs.Instance.curve = curve;
    BGLiCurveChangedArgs.Instance.changeType = type;
    BGLiCurveChangedArgs.Instance.message = message;
    BGLiCurveChangedArgs.Instance.multipleChanges = (BGLiCurveChangedArgs[]) null;
    BGLiCurveChangedArgs.Instance.point = (BGLiCurvePoint) null;
    return BGLiCurveChangedArgs.Instance;
  }

  public static BGLiCurveChangedArgs GetInstance(
    BGLiCurve curve,
    BGLiCurveChangedArgs[] changes,
    string changesInTransaction)
  {
    BGLiCurveChangedArgs.Instance.curve = curve;
    BGLiCurveChangedArgs.Instance.changeType = BGLiCurveChangedArgs.ChangeTypeEnum.Multiple;
    BGLiCurveChangedArgs.Instance.message = "changes in transaction";
    BGLiCurveChangedArgs.Instance.multipleChanges = changes;
    BGLiCurveChangedArgs.Instance.point = (BGLiCurvePoint) null;
    return BGLiCurveChangedArgs.Instance;
  }

  public static BGLiCurveChangedArgs GetInstance(
    BGLiCurve curve,
    BGLiCurvePoint point,
    string changesInTransaction)
  {
    BGLiCurveChangedArgs.Instance.curve = curve;
    BGLiCurveChangedArgs.Instance.changeType = BGLiCurveChangedArgs.ChangeTypeEnum.Point;
    BGLiCurveChangedArgs.Instance.message = "changes in transaction";
    BGLiCurveChangedArgs.Instance.point = point;
    return BGLiCurveChangedArgs.Instance;
  }

  public object Clone()
  {
    return (object) new BGLiCurveChangedArgs()
    {
      changeType = this.changeType,
      curve = this.curve,
      multipleChanges = this.multipleChanges,
      message = this.message,
      point = this.point
    };
  }

  protected bool Equals(BGLiCurveChangedArgs other)
  {
    return this.changeType == other.changeType && object.Equals((object) this.curve, (object) other.curve);
  }

  public override bool Equals(object obj)
  {
    if (obj == null)
      return false;
    if (this == obj)
      return true;
    return !(obj.GetType() != this.GetType()) && this.Equals((BGLiCurveChangedArgs) obj);
  }

  public override int GetHashCode()
  {
    return (int) this.changeType * 397 ^ (this.curve != null ? this.curve.GetHashCode() : 0);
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
    public static readonly BGLiCurveChangedArgs.BeforeChange BeforeChangeInstance = new BGLiCurveChangedArgs.BeforeChange();
    public string Operation;

    private BeforeChange()
    {
    }

    public static BGLiCurveChangedArgs.BeforeChange GetInstance(string operation)
    {
      BGLiCurveChangedArgs.BeforeChange.BeforeChangeInstance.Operation = operation;
      return BGLiCurveChangedArgs.BeforeChange.BeforeChangeInstance;
    }
  }
}
