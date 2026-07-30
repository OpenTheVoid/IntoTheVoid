// Decompiled with JetBrains decompiler
// Type: CommonMultBeUnitTimeScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonMultBeUnitTimeScale : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public CommonMultBeUnitTimeScale.IModifyTimeScale MultTimeScale;

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.MultTimeScale?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonMultBeUnitTimeScale multBeUnitTimeScale = ReferencePool.Acquire<CommonMultBeUnitTimeScale>();
    multBeUnitTimeScale.TargetBeUnit = this.TargetBeUnit?.Copy();
    multBeUnitTimeScale.MultTimeScale = this.MultTimeScale?.Copy();
    return (IComponent) multBeUnitTimeScale;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    CommonMultBeUnitTimeScale.IModifyTimeScale multTimeScale = this.MultTimeScale;
    if (multTimeScale == null)
      return;
    ((IReference) multTimeScale).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.TargetBeUnit == null || this.TargetBeUnit.Value == null ? this.Caster : this.TargetBeUnit.Value;
    if (this.MultTimeScale == null)
    {
      LogManager.LogError($"[控制单位全局时间] MultTimeScale == null {this.OwnerExcelID}");
      return false;
    }
    if (beUnit != null)
      beUnit.LocalTimeScale = this.MultTimeScale.CalTimeScale(beUnit.LocalTimeScale);
    return true;
  }

  public override bool OnExit() => true;

  public interface IModifyTimeScale : 
    IDynamicParams<CommonMultBeUnitTimeScale.IModifyTimeScale>,
    IDynamicReference,
    IDynamicCopy<CommonMultBeUnitTimeScale.IModifyTimeScale>,
    IReference,
    IDynamicEditorInit
  {
    float CalTimeScale(float timeScale);
  }

  public abstract class Base : 
    CommonMultBeUnitTimeScale.IModifyTimeScale,
    IDynamicParams<CommonMultBeUnitTimeScale.IModifyTimeScale>,
    IDynamicReference,
    IDynamicCopy<CommonMultBeUnitTimeScale.IModifyTimeScale>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPFloat TimeScale;

    public void SafeSetReferenceID(int uid) => this.TimeScale?.SafeSetReferenceID(uid);

    public abstract CommonMultBeUnitTimeScale.IModifyTimeScale Copy();

    public void Clear()
    {
      SharedPFloat timeScale = this.TimeScale;
      if (timeScale == null)
        return;
      ((IReference) timeScale).Release();
    }

    public abstract float CalTimeScale(float timeScale);
    public void EditorInit()
    {
    }
  }

  public class Mult : CommonMultBeUnitTimeScale.Base
  {
    public override CommonMultBeUnitTimeScale.IModifyTimeScale Copy()
    {
      CommonMultBeUnitTimeScale.Mult mult = ReferencePool.Acquire<CommonMultBeUnitTimeScale.Mult>();
      mult.TimeScale = this.TimeScale?.Copy();
      return (CommonMultBeUnitTimeScale.IModifyTimeScale) mult;
    }

    public override float CalTimeScale(float timeScale)
    {
      if (this.TimeScale != null)
        return timeScale *= this.TimeScale.Value;
      LogManager.LogError("TimeScale == null ");
      return timeScale;
    }
  }

  public class Add : CommonMultBeUnitTimeScale.Base
  {
    public override CommonMultBeUnitTimeScale.IModifyTimeScale Copy()
    {
      CommonMultBeUnitTimeScale.Add add = ReferencePool.Acquire<CommonMultBeUnitTimeScale.Add>();
      add.TimeScale = this.TimeScale?.Copy();
      return (CommonMultBeUnitTimeScale.IModifyTimeScale) add;
    }

    public override float CalTimeScale(float timeScale)
    {
      if (this.TimeScale != null)
        return timeScale += this.TimeScale.Value;
      LogManager.LogError("TimeScale == null ");
      return timeScale;
    }
  }

  public class Set : CommonMultBeUnitTimeScale.Base
  {
    public override CommonMultBeUnitTimeScale.IModifyTimeScale Copy()
    {
      CommonMultBeUnitTimeScale.Set set = ReferencePool.Acquire<CommonMultBeUnitTimeScale.Set>();
      set.TimeScale = this.TimeScale?.Copy();
      return (CommonMultBeUnitTimeScale.IModifyTimeScale) set;
    }

    public override float CalTimeScale(float timeScale)
    {
      if (this.TimeScale != null)
        return timeScale = this.TimeScale.Value;
      LogManager.LogError("TimeScale == null ");
      return timeScale;
    }
  }
}
