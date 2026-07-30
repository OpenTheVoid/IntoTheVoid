// Decompiled with JetBrains decompiler
// Type: CommonTargetBuffCalculateValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonTargetBuffCalculateValueComponent : CommonComponentBase
{
  public SharedPInt BuffID;
  public SharedPBeUnit BuffTarget;
  public SharedPFloat R_Stack;
  public SharedPFloat R_MaxStack;
  public SharedPFloat R_Val1;
  public SharedPFloat R_Val2;
  public SharedPFloat R_Val3;
  public SharedPFloat R_Val4;
  public SharedPFloat R_Val5;
  public SharedPFloat R_Val6;
  public SharedPFloat R_Val7;
  public SharedPFloat R_Val8;
  public SharedPFloat R_Val9;
  public SharedPFloat R_Val10;

  public override void EditorInit()
  {
    this.BuffID = SharedPInt.Acquire();
    this.R_Stack = SharedPFloat.Acquire();
    this.R_Val1 = SharedPFloat.Acquire();
    this.R_Val2 = SharedPFloat.Acquire();
    this.R_Val3 = SharedPFloat.Acquire();
    this.R_Val4 = SharedPFloat.Acquire();
    this.R_Val5 = SharedPFloat.Acquire();
    this.R_Val6 = SharedPFloat.Acquire();
    this.R_Val7 = SharedPFloat.Acquire();
    this.R_Val8 = SharedPFloat.Acquire();
    this.R_Val9 = SharedPFloat.Acquire();
    this.R_Val10 = SharedPFloat.Acquire();
    this.BuffTarget = SharedPBeUnit.Acquire();
    this.R_MaxStack = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BuffID?.SafeSetReferenceID(uid);
    this.R_Stack?.SafeSetReferenceID(uid);
    this.R_Val1?.SafeSetReferenceID(uid);
    this.R_Val2?.SafeSetReferenceID(uid);
    this.R_Val3?.SafeSetReferenceID(uid);
    this.R_Val4?.SafeSetReferenceID(uid);
    this.R_Val5?.SafeSetReferenceID(uid);
    this.R_Val6?.SafeSetReferenceID(uid);
    this.R_Val7?.SafeSetReferenceID(uid);
    this.R_Val8?.SafeSetReferenceID(uid);
    this.R_Val9?.SafeSetReferenceID(uid);
    this.R_Val10?.SafeSetReferenceID(uid);
    this.BuffTarget?.SafeSetReferenceID(uid);
    this.R_MaxStack?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonTargetBuffCalculateValueComponent calculateValueComponent = ReferencePool.Acquire<CommonTargetBuffCalculateValueComponent>();
    calculateValueComponent.BuffID = this.BuffID?.Copy();
    calculateValueComponent.R_Stack = this.R_Stack?.Copy();
    calculateValueComponent.R_Val1 = this.R_Val1?.Copy();
    calculateValueComponent.R_Val2 = this.R_Val2?.Copy();
    calculateValueComponent.R_Val3 = this.R_Val3?.Copy();
    calculateValueComponent.R_Val4 = this.R_Val4?.Copy();
    calculateValueComponent.R_Val5 = this.R_Val5?.Copy();
    calculateValueComponent.R_Val6 = this.R_Val6?.Copy();
    calculateValueComponent.R_Val7 = this.R_Val7?.Copy();
    calculateValueComponent.R_Val8 = this.R_Val8?.Copy();
    calculateValueComponent.R_Val9 = this.R_Val9?.Copy();
    calculateValueComponent.R_Val10 = this.R_Val10?.Copy();
    calculateValueComponent.BuffTarget = this.BuffTarget?.Copy();
    calculateValueComponent.R_MaxStack = this.R_MaxStack?.Copy();
    return (IComponent) calculateValueComponent;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPFloat rStack = this.R_Stack;
    if (rStack != null)
      ((IReference) rStack).Release();
    SharedPFloat rVal1 = this.R_Val1;
    if (rVal1 != null)
      ((IReference) rVal1).Release();
    SharedPFloat rVal2 = this.R_Val2;
    if (rVal2 != null)
      ((IReference) rVal2).Release();
    SharedPFloat rVal3 = this.R_Val3;
    if (rVal3 != null)
      ((IReference) rVal3).Release();
    SharedPFloat rVal4 = this.R_Val4;
    if (rVal4 != null)
      ((IReference) rVal4).Release();
    SharedPFloat rVal5 = this.R_Val5;
    if (rVal5 != null)
      ((IReference) rVal5).Release();
    SharedPFloat rVal6 = this.R_Val6;
    if (rVal6 != null)
      ((IReference) rVal6).Release();
    SharedPFloat rVal7 = this.R_Val7;
    if (rVal7 != null)
      ((IReference) rVal7).Release();
    SharedPFloat rVal8 = this.R_Val8;
    if (rVal8 != null)
      ((IReference) rVal8).Release();
    SharedPFloat rVal9 = this.R_Val9;
    if (rVal9 != null)
      ((IReference) rVal9).Release();
    SharedPFloat rVal10 = this.R_Val10;
    if (rVal10 != null)
      ((IReference) rVal10).Release();
    SharedPBeUnit buffTarget = this.BuffTarget;
    if (buffTarget != null)
      ((IReference) buffTarget).Release();
    SharedPFloat rMaxStack = this.R_MaxStack;
    if (rMaxStack == null)
      return;
    ((IReference) rMaxStack).Release();
  }

  public override bool OnEnter()
  {
    this.R_Val1?.SetValue(0.0f);
    this.R_Val2?.SetValue(0.0f);
    this.R_Val3?.SetValue(0.0f);
    this.R_Val4?.SetValue(0.0f);
    this.R_Val5?.SetValue(0.0f);
    this.R_Val6?.SetValue(0.0f);
    this.R_Val7?.SetValue(0.0f);
    this.R_Val8?.SetValue(0.0f);
    this.R_Val9?.SetValue(0.0f);
    this.R_Val10?.SetValue(0.0f);
    this.R_Stack?.SetValue(0.0f);
    this.R_MaxStack?.SetValue(0.0f);
    SharedPInt buffId = this.BuffID;
    int num = buffId != null ? buffId.Value : 0;
    if (num == 0)
      return false;
    AllValueSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(num);
    if (sht == null)
    {
      LogManager.BCLogError("[AllValueSht] 未找到 :" + num.ToString());
      return false;
    }
    if (this.Self == null)
    {
      LogManager.BCLogError("[通用目标Buff计算值] Self == null, 请注意生命周期");
      return false;
    }
    BeUnit target = this.BuffTarget?.Value == null || this.BuffTarget.Value.Invalid() ? this.Self.OriginalCreator : this.BuffTarget.Value;
    BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) target, num);
    if (buff == null)
      return false;
    int buffLayer = buff.buffLayer;
    int maxStack = buff.MaxStack;
    this.R_Stack?.SetValue((float) buffLayer);
    this.R_MaxStack?.SetValue((float) maxStack);
    this.R_Val1?.SetValue(BuffUtilities.MultBuffStack(sht, 1, buffLayer));
    this.R_Val2?.SetValue(BuffUtilities.MultBuffStack(sht, 2, buffLayer));
    this.R_Val3?.SetValue(BuffUtilities.MultBuffStack(sht, 3, buffLayer));
    this.R_Val4?.SetValue(BuffUtilities.MultBuffStack(sht, 4, buffLayer));
    this.R_Val5?.SetValue(BuffUtilities.MultBuffStack(sht, 5, buffLayer));
    this.R_Val6?.SetValue(BuffUtilities.MultBuffStack(sht, 6, buffLayer));
    this.R_Val7?.SetValue(BuffUtilities.MultBuffStack(sht, 7, buffLayer));
    this.R_Val8?.SetValue(BuffUtilities.MultBuffStack(sht, 8, buffLayer));
    this.R_Val9?.SetValue(BuffUtilities.MultBuffStack(sht, 9, buffLayer));
    this.R_Val10?.SetValue(BuffUtilities.MultBuffStack(sht, 10, buffLayer));
    return true;
  }

  public override bool OnExit()
  {
    this.R_Val1?.SetValue(0.0f);
    this.R_Val2?.SetValue(0.0f);
    this.R_Val3?.SetValue(0.0f);
    this.R_Val4?.SetValue(0.0f);
    this.R_Val5?.SetValue(0.0f);
    this.R_Val6?.SetValue(0.0f);
    this.R_Val7?.SetValue(0.0f);
    this.R_Val8?.SetValue(0.0f);
    this.R_Val9?.SetValue(0.0f);
    this.R_Val10?.SetValue(0.0f);
    this.R_Stack?.SetValue(0.0f);
    this.R_MaxStack?.SetValue(0.0f);
    return true;
  }
}
