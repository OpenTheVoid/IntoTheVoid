// Decompiled with JetBrains decompiler
// Type: NewEntityLaserComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using TPS.RunTime;

#nullable disable
public class NewEntityLaserComponent : EntityComponentBase
{
  public ILaserDmg laser;

  public override void OnAwake(int uid)
  {
    this.laser?.Init((EntityComponentBase) this);
    this.laser?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    NewEntityLaserComponent entityLaserComponent = ReferencePool.Acquire<NewEntityLaserComponent>();
    entityLaserComponent.laser = this.laser?.Copy();
    return (IComponent) entityLaserComponent;
  }

  public override void Clear()
  {
    ILaserDmg laser = this.laser;
    if (laser == null)
      return;
    ((IReference) laser).Release();
  }

  private IEnumerable GetILaserName()
  {
    ValueDropdownList<ILaserDmg> ilaserName = new ValueDropdownList<ILaserDmg>();
    System.Type[] typeArray = new System.Type[4]
    {
      typeof (EffectLaserSustainedDmg),
      typeof (EffectLaserSingleDmg),
      typeof (EffectV3DLaserSingleDmg),
      typeof (EffectV3DLaserSustainedDmg)
    };
    foreach (System.Type type in typeArray)
    {
      object[] customAttributes = type.GetCustomAttributes(typeof (LabelTextAttribute), false);
      if (customAttributes.Length != 0)
      {
        object obj = customAttributes[0];
        ILaserDmg instance = (ILaserDmg) Activator.CreateInstance(type);
        instance.EditorInit();
        ilaserName.Add(((LabelTextAttribute) obj).Text, instance);
      }
    }
    return (IEnumerable) ilaserName;
  }

  public override bool OnEnter()
  {
    this.laser?.OnEnter(this.m_EntityObj);
    return true;
  }

  public override bool OnExit()
  {
    this.laser?.OnExit(this.m_EntityObj);
    return true;
  }
}
