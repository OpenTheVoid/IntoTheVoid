// Decompiled with JetBrains decompiler
// Type: EnergyBarBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EnergyBarToolkit;
using System;
using UnityEngine;

#nullable disable
public abstract class EnergyBarBase : MonoBehaviour
{
  [SerializeField]
  protected int version = 169;
  public bool labelEnabled;
  public Vector2 labelPosition;
  public bool labelPositionNormalized = true;
  public string labelFormat = "{cur}/{max}";
  public Color labelColor = Color.white;
  public bool effectSmoothChange;
  public float effectSmoothChangeSpeed = 0.5f;
  public float effectBurnSpeed = 0.5f;
  public EnergyBarBase.SmoothDirection effectSmoothChangeDirection;
  public EnergyBarBase.Notify effectSmoothChangeFinishedNotify = new EnergyBarBase.Notify();
  private bool effectSmoothChangeWorking;
  public bool effectBurn;
  public Texture2D effectBurnTextureBar;
  public string atlasEffectBurnTextureBarGUID = "";
  public Color effectBurnTextureBarColor = Color.red;
  public EnergyBarBase.Notify effectBurnFinishedNotify = new EnergyBarBase.Notify();
  public EnergyBarBase.BurnDirection effectBurnDirection = EnergyBarBase.BurnDirection.OnlyWhenDecreasing;
  private bool effectBurnWorking;
  private EnergyBar _energyBar;
  protected float ValueFBurn;
  protected float ValueF2;
  [SerializeField]
  private Color _tint = Color.white;
  private string labelCache;
  private int labelCacheParamsHash;

  protected EnergyBar energyBar
  {
    get
    {
      if ((UnityEngine.Object) this._energyBar == (UnityEngine.Object) null)
      {
        this._energyBar = this.GetComponent<EnergyBar>();
        MadDebug.Assert((UnityEngine.Object) this._energyBar != (UnityEngine.Object) null, "Cannot access energy bar?!");
      }
      return this._energyBar;
    }
  }

  public abstract Rect DrawAreaRect { get; }

  public bool isBurning
  {
    get => this.effectBurn && (double) Math.Abs(this.ValueF2 - this.ValueFBurn) > 1.0 / 1000.0;
  }

  public bool burning => this.effectBurn && (double) this.ValueF2 != (double) this.ValueFBurn;

  public float burningValue => this.ValueFBurn;

  protected float ValueF => this.energyBar.ValueF;

  protected Vector2 LabelPositionPixels
  {
    get
    {
      Rect drawAreaRect = this.DrawAreaRect;
      return !this.labelPositionNormalized ? new Vector2(drawAreaRect.x + this.labelPosition.x, drawAreaRect.y + this.labelPosition.y) : new Vector2(drawAreaRect.x + this.labelPosition.x * drawAreaRect.width, drawAreaRect.y + this.labelPosition.y * drawAreaRect.height);
    }
  }

  public float displayValue => this.ValueF2;

  public float opacity
  {
    get => this._tint.a;
    set => this._tint.a = Mathf.Clamp01(value);
  }

  public Color tint
  {
    get => this._tint;
    set => this._tint = value;
  }

  public void SetBurnProgress(float value) => this.ValueFBurn = value;

  public virtual void ResetAnimations()
  {
    this.ValueF2 = this.ValueF;
    this.ValueFBurn = this.ValueF;
  }

  protected virtual void OnEnable() => this.ValueF2 = this.ValueF;

  protected virtual void OnDisable()
  {
  }

  protected virtual void Start()
  {
  }

  protected virtual void Update() => this.UpdateAnimations();

  public EnergyBar GetEnergyBar() => this.energyBar;

  private void UpdateAnimations()
  {
    this.UpdateBarValue();
    this.UpdateBurnValue();
  }

  private void UpdateBurnValue()
  {
    EnergyBarCommons.SmoothDisplayValue(ref this.ValueFBurn, this.ValueF2, this.effectSmoothChangeSpeed);
    this.ValueFBurn = Mathf.Max(this.ValueFBurn, this.ValueF2);
    switch (this.effectBurnDirection)
    {
      case EnergyBarBase.BurnDirection.Both:
        if ((double) this.ValueF > (double) this.ValueF2)
        {
          this.ValueFBurn = this.ValueF;
          break;
        }
        if ((double) this.ValueF < (double) this.ValueF2)
        {
          EnergyBarCommons.SmoothDisplayValue(ref this.ValueFBurn, this.ValueF, this.effectSmoothChangeSpeed);
          break;
        }
        this.ValueFBurn = Mathf.Max(this.ValueFBurn, this.ValueF2);
        break;
      case EnergyBarBase.BurnDirection.OnlyWhenDecreasing:
        if ((double) this.ValueF < (double) this.ValueF2)
        {
          EnergyBarCommons.SmoothDisplayValue(ref this.ValueFBurn, this.ValueF, this.effectSmoothChangeSpeed);
          break;
        }
        this.ValueFBurn = Mathf.Max(this.ValueFBurn, this.ValueF2);
        break;
      case EnergyBarBase.BurnDirection.OnlyWhenIncreasing:
        this.ValueFBurn = (double) this.ValueF <= (double) this.ValueF2 ? this.ValueF2 : this.ValueF;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    if (!Mathf.Approximately(this.ValueFBurn, this.ValueF2))
    {
      this.effectBurnWorking = true;
    }
    else
    {
      if (!this.effectBurnWorking)
        return;
      this.effectBurnFinishedNotify.Execute(this);
      this.effectBurnWorking = false;
    }
  }

  private void UpdateBarValue()
  {
    if (this.effectBurn)
    {
      if (this.effectSmoothChange)
      {
        if ((double) this.ValueF > (double) this.ValueF2 & (this.effectSmoothChangeDirection == EnergyBarBase.SmoothDirection.Both || this.effectSmoothChangeDirection == EnergyBarBase.SmoothDirection.OnlyWhenIncreasing))
          EnergyBarCommons.SmoothDisplayValue(ref this.ValueF2, this.ValueF, this.effectBurnSpeed);
        else
          this.ValueF2 = this.energyBar.ValueF;
        if (!Mathf.Approximately(this.ValueF, this.ValueF2))
        {
          this.effectSmoothChangeWorking = true;
        }
        else
        {
          if (!this.effectSmoothChangeWorking)
            return;
          this.effectSmoothChangeFinishedNotify.Execute(this);
          this.effectSmoothChangeWorking = false;
        }
      }
      else
        this.ValueF2 = this.energyBar.ValueF;
    }
    else if (this.effectSmoothChange)
    {
      bool flag1 = this.effectSmoothChangeDirection == EnergyBarBase.SmoothDirection.Both || this.effectSmoothChangeDirection == EnergyBarBase.SmoothDirection.OnlyWhenIncreasing;
      bool flag2 = this.effectSmoothChangeDirection == EnergyBarBase.SmoothDirection.Both || this.effectSmoothChangeDirection == EnergyBarBase.SmoothDirection.OnlyWhenDecreasing;
      if ((double) this.ValueF > (double) this.ValueF2 & flag1 || (double) this.ValueF < (double) this.ValueF2 & flag2)
        EnergyBarCommons.SmoothDisplayValue(ref this.ValueF2, this.ValueF, this.effectSmoothChangeSpeed);
      else
        this.ValueF2 = this.energyBar.ValueF;
      if (!Mathf.Approximately(this.ValueF, this.ValueF2))
      {
        this.effectSmoothChangeWorking = true;
      }
      else
      {
        if (!this.effectSmoothChangeWorking)
          return;
        this.effectSmoothChangeFinishedNotify.Execute(this);
        this.effectSmoothChangeWorking = false;
      }
    }
    else
      this.ValueF2 = this.energyBar.ValueF;
  }

  protected bool RepaintPhase() => Event.current.type == UnityEngine.EventType.Repaint;

  protected string LabelFormatResolve(string format)
  {
    int num = MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(37, (object) format), this.energyBar.valueCurrent), this.energyBar.valueMin), this.energyBar.valueMax), this.energyBar.ValueF);
    if (this.labelCacheParamsHash == num)
      return this.labelCache;
    format = format.Replace("{cur}", this.energyBar.valueCurrent.ToString() ?? "");
    format = format.Replace("{min}", this.energyBar.valueMin.ToString() ?? "");
    format = format.Replace("{max}", this.energyBar.valueMax.ToString() ?? "");
    format = format.Replace("{cur%}", $"{(ValueType) (float) ((double) this.energyBar.ValueF * 100.0):00}");
    format = format.Replace("{cur2%}", $"{(ValueType) (float) ((double) this.energyBar.ValueF * 100.0):00.0}");
    try
    {
      format = string.Format(format, (object) this.energyBar.valueCurrent, (object) this.energyBar.valueMin, (object) this.energyBar.valueMax, (object) this.energyBar.ValueF, (object) (float) ((double) this.energyBar.ValueF * 100.0));
    }
    catch (IndexOutOfRangeException ex)
    {
    }
    catch (FormatException ex)
    {
    }
    this.labelCache = format;
    this.labelCacheParamsHash = num;
    return format;
  }

  protected Vector4 ToVector4(Rect r) => new Vector4(r.xMin, r.yMax, r.xMax, r.yMin);

  protected Vector2 Round(Vector2 v) => new Vector2(Mathf.Round(v.x), Mathf.Round(v.y));

  protected virtual bool IsVisible() => (double) this.opacity != 0.0;

  protected Color PremultiplyAlpha(Color c) => new Color(c.r * c.a, c.g * c.a, c.b * c.a, c.a);

  protected virtual Color ComputeColor(Color localColor)
  {
    return EnergyBarBase.Multiply(localColor, this.tint);
  }

  protected static Color Multiply(Color c1, Color c2)
  {
    return new Color(c1.r * c2.r, c1.g * c2.g, c1.b * c2.b, c1.a * c2.a);
  }

  protected static int HashAdd(int current, bool obj) => MadHashCode.Add(current, obj);

  protected static int HashAdd(int current, int obj) => MadHashCode.Add(current, obj);

  protected static int HashAdd(int current, float obj) => MadHashCode.Add(current, obj);

  protected static int HashAdd(int current, UnityEngine.Object obj)
  {
    return obj != (UnityEngine.Object) null ? MadHashCode.Add(current, obj.GetInstanceID()) : MadHashCode.Add(current, (object) null);
  }

  protected static int HashAdd(int current, object obj) => MadHashCode.Add(current, obj);

  protected static int HashAddTexture(int current, Texture texture)
  {
    return MadHashCode.Add(current, (bool) (UnityEngine.Object) texture);
  }

  protected static int HashAddArray(int current, object[] arr)
  {
    return MadHashCode.AddArray(current, arr);
  }

  protected static int HashAddTextureArray(int current, Texture[] arr, string name = "")
  {
    return MadHashCode.AddArray(current, (object[]) arr);
  }

  protected Rect FindBounds(Texture2D texture)
  {
    int left = -1;
    int top = -1;
    int right = -1;
    int bottom = -1;
    bool condition = false;
    Color32[] pixels32;
    try
    {
      pixels32 = texture.GetPixels32();
    }
    catch (UnityException ex)
    {
      return new Rect();
    }
    int width = texture.width;
    int height = texture.height;
    int x = 0;
    int y = height - 1;
    for (int index = 0; index < pixels32.Length; ++index)
    {
      if (pixels32[index].a != (byte) 0)
      {
        this.Expand(x, y, ref left, ref top, ref right, ref bottom);
        condition = true;
      }
      if (++x == width)
      {
        --y;
        x = 0;
      }
    }
    MadDebug.Assert(condition, "bar texture has no visible pixels");
    Rect rect = new Rect((float) left, (float) top, (float) (right - left + 1), (float) (bottom - top + 1));
    return new Rect(rect.xMin / (float) texture.width, (float) (1.0 - (double) rect.yMax / (double) texture.height), (float) ((double) rect.xMax / (double) texture.width - (double) rect.xMin / (double) texture.width), (float) (1.0 - (double) rect.yMin / (double) texture.height - (1.0 - (double) rect.yMax / (double) texture.height)));
  }

  protected void Expand(int x, int y, ref int left, ref int top, ref int right, ref int bottom)
  {
    if (left == -1)
    {
      left = right = x;
      top = bottom = y;
    }
    else
    {
      if (left > x)
        left = x;
      else if (right < x)
        right = x;
      if (top > y)
      {
        top = y;
      }
      else
      {
        if (bottom != -1 && bottom >= y)
          return;
        bottom = y;
      }
    }
  }

  public enum Pivot
  {
    TopLeft,
    Top,
    TopRight,
    Right,
    BottomRight,
    Bottom,
    BottomLeft,
    Left,
    Center,
  }

  [Serializable]
  public class Tex : EnergyBarBase.AbstractTex
  {
    public Texture2D texture;

    public virtual int width => this.texture.width;

    public virtual int height => this.texture.height;

    public virtual bool Valid => (UnityEngine.Object) this.texture != (UnityEngine.Object) null;

    public override int GetHashCode() => EnergyBarBase.HashAddTexture(37, (Texture) this.texture);
  }

  public class AbstractTex
  {
    public Color color = Color.white;
  }

  public enum GrowDirection
  {
    LeftToRight,
    RightToLeft,
    BottomToTop,
    TopToBottom,
    RadialCW,
    RadialCCW,
    ExpandHorizontal,
    ExpandVertical,
    ColorChange,
  }

  public enum ColorType
  {
    Solid,
    Gradient,
  }

  public enum SmoothDirection
  {
    Both,
    OnlyWhenDecreasing,
    OnlyWhenIncreasing,
  }

  public enum BurnDirection
  {
    Both,
    OnlyWhenDecreasing,
    OnlyWhenIncreasing,
  }

  public abstract class TransformFunction
  {
    public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
    {
      new Keyframe(0.0f, 0.0f, 0.0f, 1f),
      new Keyframe(1f, 1f, 1f, 0.0f)
    });
  }

  [Serializable]
  public class TranslateFunction : EnergyBarBase.TransformFunction
  {
    public Vector2 startPosition;
    public Vector2 endPosition;

    public Vector2 Value(float progress)
    {
      progress = Mathf.Clamp01(progress);
      progress = this.animationCurve.Evaluate(progress);
      return new Vector2(this.startPosition.x + (this.endPosition.x - this.startPosition.x) * progress, this.startPosition.y + (this.endPosition.y - this.startPosition.y) * progress);
    }

    public override bool Equals(object obj)
    {
      return obj != null && obj is EnergyBarBase.TranslateFunction && this.GetHashCode() == obj.GetHashCode();
    }

    public override int GetHashCode()
    {
      return (17 * 23 + this.startPosition.GetHashCode()) * 23 + this.endPosition.GetHashCode();
    }
  }

  [Serializable]
  public class ScaleFunction : EnergyBarBase.TransformFunction
  {
    public Vector2 startScale = (Vector2) Vector3.one;
    public Vector2 endScale = (Vector2) Vector3.one;

    public Vector3 Value(float progress)
    {
      progress = Mathf.Clamp01(progress);
      progress = this.animationCurve.Evaluate(progress);
      Vector2 vector2 = new Vector2(this.startScale.x + (this.endScale.x - this.startScale.x) * progress, this.startScale.y + (this.endScale.y - this.startScale.y) * progress);
      return new Vector3(vector2.x, vector2.y, 1f);
    }

    public override bool Equals(object obj)
    {
      return obj != null && obj is EnergyBarBase.ScaleFunction && this.GetHashCode() == obj.GetHashCode();
    }

    public override int GetHashCode()
    {
      return (17 * 23 + this.startScale.GetHashCode()) * 23 + this.endScale.GetHashCode();
    }
  }

  [Serializable]
  public class RotateFunction : EnergyBarBase.TransformFunction
  {
    public float startAngle;
    public float endAngle;

    public Quaternion Value(float progress)
    {
      progress = Mathf.Clamp01(progress);
      progress = this.animationCurve.Evaluate(progress);
      return Quaternion.Euler(0.0f, 0.0f, this.startAngle + (this.endAngle - this.startAngle) * progress);
    }

    public override bool Equals(object obj)
    {
      return obj != null && obj is EnergyBarBase.RotateFunction && this.GetHashCode() == obj.GetHashCode();
    }

    public override int GetHashCode()
    {
      return (17 * 23 + this.startAngle.GetHashCode()) * 23 + this.endAngle.GetHashCode();
    }
  }

  [Serializable]
  public class Notify
  {
    public MonoBehaviour receiver;
    public string methodName;

    public event Action<EnergyBarBase> eventReceiver;

    public void Execute(EnergyBarBase sender)
    {
      if ((UnityEngine.Object) this.receiver != (UnityEngine.Object) null && !string.IsNullOrEmpty(this.methodName))
        this.receiver.SendMessage(this.methodName, (object) sender);
      if (this.eventReceiver == null)
        return;
      this.eventReceiver(sender);
    }
  }
}
