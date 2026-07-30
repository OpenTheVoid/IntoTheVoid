// Decompiled with JetBrains decompiler
// Type: CommonSliceComponet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonSliceComponet : CommonComponentBase
{
  public SharedPBeUnitList m_Input;
  public CommonSliceComponet.BeUnitValue KeySelector;
  public CommonSliceComponet.Order OrderBy;
  public SharedPInt TakeCount;
  public SharedPBeUnitList m_Return;

  public override void OnAwake(int uid)
  {
    this.m_Input?.SafeSetReferenceID(uid);
    this.TakeCount?.SafeSetReferenceID(uid);
    this.m_Return?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSliceComponet commonSliceComponet = ReferencePool.Acquire<CommonSliceComponet>();
    commonSliceComponet.m_Input = this.m_Input?.Copy();
    commonSliceComponet.KeySelector = this.KeySelector;
    commonSliceComponet.OrderBy = this.OrderBy;
    commonSliceComponet.TakeCount = this.TakeCount?.Copy();
    commonSliceComponet.m_Return = this.m_Return?.Copy();
    return (IComponent) commonSliceComponet;
  }

  public override void Clear()
  {
    SharedPBeUnitList input = this.m_Input;
    if (input != null)
      ((IReference) input).Release();
    SharedPInt takeCount = this.TakeCount;
    if (takeCount != null)
      ((IReference) takeCount).Release();
    SharedPBeUnitList reference = this.m_Return;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }

  public override bool OnEnter()
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.SKill:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.Buff:
        this.Invoke(this.Self.OriginalCreator, this.Self, ((BuffUnit) this.Self).Target?.GetBeUnit());
        break;
    }
    return base.OnEnter();
  }

  public bool Invoke(BeUnit caster, BaseUnit self, BeUnit target)
  {
    this.m_Return?.SetValue((List<BeUnit>) null);
    if (this.m_Input == null)
      return true;
    if (this.KeySelector != CommonSliceComponet.BeUnitValue.血量)
      return false;
    Func<BeUnit, IComparable> keySelector = (Func<BeUnit, IComparable>) (x => (IComparable) x.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false));
    SharedPInt takeCount = this.TakeCount;
    int count = takeCount != null ? takeCount.Value : this.m_Input.Value.Count;
    List<BeUnit> beUnitList = (List<BeUnit>) null;
    if (this.OrderBy == CommonSliceComponet.Order.升序)
      beUnitList = this.m_Input.Value.OrderBy<BeUnit, IComparable>(keySelector).Take<BeUnit>(count).ToList<BeUnit>();
    else if (this.OrderBy == CommonSliceComponet.Order.降序)
      beUnitList = this.m_Input.Value.OrderByDescending<BeUnit, IComparable>(keySelector).Take<BeUnit>(count).ToList<BeUnit>();
    this.m_Return?.SetValue(beUnitList);
    return true;
  }

  public enum BeUnitValue : byte
  {
    血量,
  }

  public enum Order : byte
  {
    升序,
    降序,
  }
}
