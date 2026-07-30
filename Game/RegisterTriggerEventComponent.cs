// Decompiled with JetBrains decompiler
// Type: RegisterTriggerEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RegisterTriggerEventComponent : EntityComponentBase
{
  public SharedPInt interacterCount;
  public SharedPBool register;

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter((BaseUnit) this.m_Entity);
    return base.OnEnter();
  }

  public override void OnEnter(BaseUnit context)
  {
    if (!(context is EntityUnit entityUnit))
      return;
    int uid = entityUnit.UID;
    if ((Object) entityUnit.beObject == (Object) null)
      return;
    GameObject gameObject = entityUnit.beObject.gameObject;
    Collider[] components = gameObject.GetComponents<Collider>();
    if (components == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, "[触发监听组件] ---> RegisterTriggerEventComponent <--- /n 配置错误, 缺少 Collider!");
    }
    else
    {
      bool flag = false;
      for (int index = 0; index < components.Length; ++index)
        flag |= components[index].isTrigger;
      if (!flag)
        LogManager.ECLogError((EntityComponentBase) this, "[触发监听组件] ---> RegisterTriggerEventComponent <--- /n 配置错误, 缺少 Collider 触发器!");
      TriggerEnterHandler triggerEnterHandler = gameObject.SafeAddComponent<TriggerEnterHandler>();
      triggerEnterHandler.enable = true;
      if (this.register != null)
        triggerEnterHandler.enable = this.register.GetValue(uid);
      triggerEnterHandler.OnAttach(entityUnit);
      entityUnit.SetAttrValue(EntityAttr.AttrType.CurInteractCount, 0.0f);
      SharedPInt interacterCount = this.interacterCount;
      int num = interacterCount != null ? interacterCount.GetValue(uid) : 0;
      if (num == 0)
        return;
      entityUnit.SetAttrValue(EntityAttr.AttrType.InteractCount, num == -1 ? (float) int.MaxValue : (float) num);
    }
  }

  public override void OnRuntimeExit(int uid)
  {
    this.OnExit((BaseUnit) this.m_Entity);
    base.OnRuntimeExit(uid);
  }

  public override bool OnExit()
  {
    this.OnExit((BaseUnit) this.m_Entity);
    return base.OnExit();
  }

  public void OnExit(BaseUnit context)
  {
    if (!(context is EntityUnit entityUnit) || (Object) entityUnit.beObject == (Object) null)
      return;
    TriggerEnterHandler component = entityUnit.beObject.gameObject.GetComponent<TriggerEnterHandler>();
    if (!((Object) component != (Object) null))
      return;
    component.enable = false;
  }
}
