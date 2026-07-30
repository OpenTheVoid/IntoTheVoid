// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventBuffResurgence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventBuffResurgence : IGameEvent
{
  protected BeUnit buffTarget;
  private GameEventBuffResurgence.ResurgenceType _resurgenceType;
  protected IResurgenceAddHp _resurgenceEvent;
  private IResurgenceData _resurgenceData;

  public override string GameEventTag => nameof (GameEventBuffResurgence);

  private void SelectEvent(IResurgenceData resurgenceData)
  {
    this._resurgenceType = resurgenceData.IntervalCount <= 1 ? ((double) resurgenceData.ResurgenceHp <= 0.0 ? GameEventBuffResurgence.ResurgenceType.Immediate : GameEventBuffResurgence.ResurgenceType.Delay) : GameEventBuffResurgence.ResurgenceType.Lerp;
    switch (this._resurgenceType)
    {
      case GameEventBuffResurgence.ResurgenceType.Immediate:
        this._resurgenceEvent = (IResurgenceAddHp) new AddHpImmediate();
        break;
      case GameEventBuffResurgence.ResurgenceType.Delay:
        this._resurgenceEvent = (IResurgenceAddHp) new AddHpDelay();
        break;
      case GameEventBuffResurgence.ResurgenceType.Lerp:
        this._resurgenceEvent = (IResurgenceAddHp) new AddHpLerp();
        break;
      default:
        LogManager.LogError($"未实现{this._resurgenceType}");
        break;
    }
  }

  public GameEventBuffResurgence(
    int lockHp,
    SharedPFloat resurgenceHp,
    float resurgenceTimer,
    int intervalCount = 1,
    ResurgenceState state = ResurgenceState.None)
  {
    int precisionFactor = BeUnitAttrExFunc.GetPrecisionFactor(BeUnitAttrExFunc.GetAttributeValueType(2));
    this._resurgenceData = (IResurgenceData) new ResurgenceUpdateData()
    {
      LockHp = (lockHp * precisionFactor),
      Shared_ResurgenceHp = resurgenceHp,
      ResurgenceTimer = resurgenceTimer,
      IntervalCount = intervalCount,
      State = state
    };
    this.SelectEvent(this._resurgenceData);
  }

  public GameEventBuffResurgence(
    int lockHp,
    float resurgenceHp,
    float resurgenceTimer,
    int intervalCount = 1,
    ResurgenceState state = ResurgenceState.None)
  {
    int precisionFactor = BeUnitAttrExFunc.GetPrecisionFactor(BeUnitAttrExFunc.GetAttributeValueType(2));
    this._resurgenceData = (IResurgenceData) new ResurgenceData()
    {
      LockHp = (lockHp * precisionFactor),
      ResurgenceHp = resurgenceHp,
      ResurgenceTimer = resurgenceTimer,
      IntervalCount = intervalCount,
      State = state
    };
    this.SelectEvent(this._resurgenceData);
  }

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this.buffTarget = baseUnit as BeUnit;
    if (this.buffTarget == null || this.buffTarget.Attr == null)
      return;
    this.buffTarget.Attr.AddEvent(new AttrDelegate(this.OnUpdateFinalAttrEvent));
  }

  public override void UnInit()
  {
    if (this.buffTarget == null || this.buffTarget.Attr == null)
      return;
    this.buffTarget.Attr.RemoveEvent(new AttrDelegate(this.OnUpdateFinalAttrEvent));
  }

  private bool OnUpdateFinalAttrEvent(int attr, int oldValue, out int calValue)
  {
    if (attr == 2)
    {
      calValue = this.ResurgenceOnHpChange(attr, oldValue);
      return true;
    }
    calValue = oldValue;
    return false;
  }

  private int ResurgenceOnHpChange(int attr, int value)
  {
    return this.buffTarget == null || this._resurgenceEvent.CheckHp(value, this._resurgenceData) ? value : this._resurgenceEvent.ResurgenceOnHpChange(this.buffTarget, this._resurgenceData);
  }

  public enum ResurgenceType
  {
    Immediate,
    Delay,
    Lerp,
  }
}
