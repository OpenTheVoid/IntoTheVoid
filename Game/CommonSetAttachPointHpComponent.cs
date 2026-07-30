// Decompiled with JetBrains decompiler
// Type: CommonSetAttachPointHpComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetAttachPointHpComponent : CommonComponentBase
{
  public CommonSetAttachPointHpComponent.ISetAttachPointHp SetValue;

  public override void OnAwake(int uid) => this.SetValue?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSetAttachPointHpComponent pointHpComponent = ReferencePool.Acquire<CommonSetAttachPointHpComponent>();
    pointHpComponent.SetValue = this.SetValue?.Copy();
    return (IComponent) pointHpComponent;
  }

  public override void Clear()
  {
    CommonSetAttachPointHpComponent.ISetAttachPointHp setValue = this.SetValue;
    if (setValue == null)
      return;
    ((IReference) setValue).Release();
  }

  public override bool OnEnter()
  {
    this.SetValue?.Invoke();
    return true;
  }

  public override bool OnExit() => true;

  public interface ISetAttachPointHp : 
    IDynamicReference,
    IDynamicCopy<CommonSetAttachPointHpComponent.ISetAttachPointHp>,
    IReference
  {
    void Invoke();
  }

  public class SetAttachPointHpValue : 
    CommonSetAttachPointHpComponent.ISetAttachPointHp,
    IDynamicReference,
    IDynamicCopy<CommonSetAttachPointHpComponent.ISetAttachPointHp>,
    IReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPInt ID;
    public SharedPFloat Value;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.ID?.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
    }

    public CommonSetAttachPointHpComponent.ISetAttachPointHp Copy()
    {
      CommonSetAttachPointHpComponent.SetAttachPointHpValue attachPointHpValue = ReferencePool.Acquire<CommonSetAttachPointHpComponent.SetAttachPointHpValue>();
      attachPointHpValue.BeUnit = this.BeUnit?.Copy();
      attachPointHpValue.ID = this.ID?.Copy();
      attachPointHpValue.Value = this.Value?.Copy();
      return (CommonSetAttachPointHpComponent.ISetAttachPointHp) attachPointHpValue;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPInt id = this.ID;
      if (id != null)
        ((IReference) id).Release();
      SharedPFloat reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke()
    {
      if (this.BeUnit == null || this.ID == null || this.Value == null)
        return;
      BeUnit beUnit = this.BeUnit.GetValue();
      int num1 = this.ID.GetValue();
      float num2 = this.Value.GetValue();
      if (!(beUnit is EnemyUnit enemyUnit))
        return;
      BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
      if (attachPoints == null)
        return;
      foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
      {
        if (beAttachPointUnit != null && beAttachPointUnit.ExcelID == num1)
        {
          beAttachPointUnit.SetHp(num2);
          break;
        }
      }
    }
  }

  public class SetAttachPointHpPer : 
    CommonSetAttachPointHpComponent.ISetAttachPointHp,
    IDynamicReference,
    IDynamicCopy<CommonSetAttachPointHpComponent.ISetAttachPointHp>,
    IReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPInt ID;
    public SharedPFloat Per;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.ID?.SafeSetReferenceID(uid);
      this.Per?.SafeSetReferenceID(uid);
    }

    public CommonSetAttachPointHpComponent.ISetAttachPointHp Copy()
    {
      CommonSetAttachPointHpComponent.SetAttachPointHpPer attachPointHpPer = ReferencePool.Acquire<CommonSetAttachPointHpComponent.SetAttachPointHpPer>();
      attachPointHpPer.BeUnit = this.BeUnit?.Copy();
      attachPointHpPer.ID = this.ID?.Copy();
      attachPointHpPer.Per = this.Per?.Copy();
      return (CommonSetAttachPointHpComponent.ISetAttachPointHp) attachPointHpPer;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPInt id = this.ID;
      if (id != null)
        ((IReference) id).Release();
      SharedPFloat per = this.Per;
      if (per == null)
        return;
      ((IReference) per).Release();
    }

    public void Invoke()
    {
      if (this.BeUnit == null || this.ID == null || this.Per == null)
        return;
      BeUnit beUnit = this.BeUnit.GetValue();
      int num = this.ID.GetValue();
      float per = this.Per.GetValue();
      if (!(beUnit is EnemyUnit enemyUnit))
        return;
      BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
      if (attachPoints == null)
        return;
      foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
      {
        if (beAttachPointUnit != null && beAttachPointUnit.ExcelID == num)
        {
          beAttachPointUnit.SetHpPer(per);
          break;
        }
      }
    }
  }

  public class ChangeAttachPointFix : 
    CommonSetAttachPointHpComponent.ISetAttachPointHp,
    IDynamicReference,
    IDynamicCopy<CommonSetAttachPointHpComponent.ISetAttachPointHp>,
    IReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPInt ID;
    public SharedPFloat Value;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.ID?.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
    }

    public CommonSetAttachPointHpComponent.ISetAttachPointHp Copy()
    {
      CommonSetAttachPointHpComponent.ChangeAttachPointFix changeAttachPointFix = ReferencePool.Acquire<CommonSetAttachPointHpComponent.ChangeAttachPointFix>();
      changeAttachPointFix.BeUnit = this.BeUnit?.Copy();
      changeAttachPointFix.ID = this.ID?.Copy();
      changeAttachPointFix.Value = this.Value?.Copy();
      return (CommonSetAttachPointHpComponent.ISetAttachPointHp) changeAttachPointFix;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPInt id = this.ID;
      if (id != null)
        ((IReference) id).Release();
      SharedPFloat reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke()
    {
      if (this.BeUnit == null || this.ID == null || this.Value == null)
        return;
      BeUnit beUnit = this.BeUnit.GetValue();
      int num1 = this.ID.GetValue();
      float num2 = this.Value.GetValue();
      if (!(beUnit is EnemyUnit enemyUnit))
        return;
      BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
      if (attachPoints == null)
        return;
      foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
      {
        if (beAttachPointUnit != null && beAttachPointUnit.ExcelID == num1)
        {
          beAttachPointUnit.AddAttachFix(num2);
          break;
        }
      }
    }
  }

  public class ChangeWeakAttachPointFix : 
    CommonSetAttachPointHpComponent.ISetAttachPointHp,
    IDynamicReference,
    IDynamicCopy<CommonSetAttachPointHpComponent.ISetAttachPointHp>,
    IReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPFloat Value;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
    }

    public CommonSetAttachPointHpComponent.ISetAttachPointHp Copy()
    {
      CommonSetAttachPointHpComponent.ChangeWeakAttachPointFix weakAttachPointFix = ReferencePool.Acquire<CommonSetAttachPointHpComponent.ChangeWeakAttachPointFix>();
      weakAttachPointFix.BeUnit = this.BeUnit?.Copy();
      weakAttachPointFix.Value = this.Value?.Copy();
      return (CommonSetAttachPointHpComponent.ISetAttachPointHp) weakAttachPointFix;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPFloat reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke()
    {
      if (this.BeUnit == null || this.Value == null)
        return;
      BeUnit beUnit = this.BeUnit.GetValue();
      float num = this.Value.GetValue();
      if (!(beUnit is EnemyUnit enemyUnit))
        return;
      BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
      if (attachPoints == null)
        return;
      foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
      {
        if (beAttachPointUnit != null && beAttachPointUnit.IsWeakness)
        {
          beAttachPointUnit.AddAttachFix(num);
          break;
        }
      }
    }
  }

  public class ChangeNotWeakAttachPointFix : 
    CommonSetAttachPointHpComponent.ISetAttachPointHp,
    IDynamicReference,
    IDynamicCopy<CommonSetAttachPointHpComponent.ISetAttachPointHp>,
    IReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPFloat Value;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
    }

    public CommonSetAttachPointHpComponent.ISetAttachPointHp Copy()
    {
      CommonSetAttachPointHpComponent.ChangeNotWeakAttachPointFix weakAttachPointFix = ReferencePool.Acquire<CommonSetAttachPointHpComponent.ChangeNotWeakAttachPointFix>();
      weakAttachPointFix.BeUnit = this.BeUnit?.Copy();
      weakAttachPointFix.Value = this.Value?.Copy();
      return (CommonSetAttachPointHpComponent.ISetAttachPointHp) weakAttachPointFix;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPFloat reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke()
    {
      if (this.BeUnit == null || this.Value == null)
        return;
      BeUnit beUnit = this.BeUnit.GetValue();
      float num = this.Value.GetValue();
      if (!(beUnit is EnemyUnit enemyUnit))
        return;
      BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
      if (attachPoints == null)
        return;
      foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
      {
        if (beAttachPointUnit != null && !beAttachPointUnit.IsWeakness)
        {
          beAttachPointUnit.AddAttachFix(num);
          break;
        }
      }
    }
  }

  public class SetAttachPointCanBeHurt : 
    CommonSetAttachPointHpComponent.ISetAttachPointHp,
    IDynamicReference,
    IDynamicCopy<CommonSetAttachPointHpComponent.ISetAttachPointHp>,
    IReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPInt ID;
    public SharedPInt[] IDGroup;
    public SharedPBool Value;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.ID?.SafeSetReferenceID(uid);
      SharedPInt[] idGroup = this.IDGroup;
      if (idGroup != null)
        idGroup.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
    }

    public CommonSetAttachPointHpComponent.ISetAttachPointHp Copy()
    {
      CommonSetAttachPointHpComponent.SetAttachPointCanBeHurt attachPointCanBeHurt = ReferencePool.Acquire<CommonSetAttachPointHpComponent.SetAttachPointCanBeHurt>();
      attachPointCanBeHurt.BeUnit = this.BeUnit?.Copy();
      attachPointCanBeHurt.ID = this.ID?.Copy();
      SharedPInt[] idGroup = this.IDGroup;
      attachPointCanBeHurt.IDGroup = idGroup != null ? idGroup.Copy() : (SharedPInt[]) null;
      attachPointCanBeHurt.Value = this.Value?.Copy();
      return (CommonSetAttachPointHpComponent.ISetAttachPointHp) attachPointCanBeHurt;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPInt id = this.ID;
      if (id != null)
        ((IReference) id).Release();
      SharedPInt[] idGroup = this.IDGroup;
      if (idGroup != null)
        idGroup.Release();
      SharedPBool reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke()
    {
      if (this.BeUnit == null || this.ID == null && this.IDGroup == null || this.Value == null)
        return;
      BeUnit beUnit = this.BeUnit.GetValue();
      bool flag = this.Value.GetValue();
      if (this.ID != null)
      {
        int num = this.ID.GetValue();
        if (!(beUnit is EnemyUnit enemyUnit))
        {
          if (beUnit is InteractiveUnit interactiveUnit)
          {
            BeAttachPointUnit[] attachPoints = interactiveUnit.GetAttachPoints();
            if (attachPoints == null)
              return;
            foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
            {
              if (num != 0 && beAttachPointUnit != null && beAttachPointUnit.ExcelID == num)
              {
                beAttachPointUnit.IsSelfInvincible = flag;
                break;
              }
            }
          }
        }
        else
        {
          BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
          if (attachPoints == null)
            return;
          foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
          {
            if (num != 0 && beAttachPointUnit != null && beAttachPointUnit.ExcelID == num)
            {
              beAttachPointUnit.IsSelfInvincible = flag;
              break;
            }
          }
        }
      }
      if (this.IDGroup == null)
        return;
      switch (beUnit)
      {
        case EnemyUnit enemyUnit1:
          BeAttachPointUnit[] attachPoints1 = enemyUnit1.GetAttachPoints();
          if (attachPoints1 == null)
            break;
          foreach (BeAttachPointUnit beAttachPointUnit in attachPoints1)
          {
            for (int index = 0; index < this.IDGroup.Length; ++index)
            {
              SharedPInt sharedPint = this.IDGroup[index];
              if (sharedPint != null && beAttachPointUnit.ExcelID == sharedPint.Value)
              {
                beAttachPointUnit.IsSelfInvincible = flag;
                break;
              }
            }
          }
          break;
        case InteractiveUnit interactiveUnit1:
          BeAttachPointUnit[] attachPoints2 = interactiveUnit1.GetAttachPoints();
          if (attachPoints2 == null)
            break;
          foreach (BeAttachPointUnit beAttachPointUnit in attachPoints2)
          {
            for (int index = 0; index < this.IDGroup.Length; ++index)
            {
              SharedPInt sharedPint = this.IDGroup[index];
              if (sharedPint != null && beAttachPointUnit.ExcelID == sharedPint.Value)
              {
                beAttachPointUnit.IsSelfInvincible = flag;
                break;
              }
            }
          }
          break;
      }
    }
  }
}
