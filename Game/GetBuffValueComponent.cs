// Decompiled with JetBrains decompiler
// Type: GetBuffValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSData;

#nullable disable
public class GetBuffValueComponent : CommonComponentBase
{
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
  public SharedPBool needMult;

  public override void OnAwake(int uid)
  {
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
    this.needMult?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    GetBuffValueComponent buffValueComponent = ReferencePool.Acquire<GetBuffValueComponent>();
    buffValueComponent.R_Val1 = this.R_Val1?.Copy();
    buffValueComponent.R_Val2 = this.R_Val2?.Copy();
    buffValueComponent.R_Val3 = this.R_Val3?.Copy();
    buffValueComponent.R_Val4 = this.R_Val4?.Copy();
    buffValueComponent.R_Val5 = this.R_Val5?.Copy();
    buffValueComponent.R_Val6 = this.R_Val6?.Copy();
    buffValueComponent.R_Val7 = this.R_Val7?.Copy();
    buffValueComponent.R_Val8 = this.R_Val8?.Copy();
    buffValueComponent.R_Val9 = this.R_Val9?.Copy();
    buffValueComponent.R_Val10 = this.R_Val10?.Copy();
    buffValueComponent.needMult = this.needMult?.Copy();
    return (IComponent) buffValueComponent;
  }

  public override void Clear()
  {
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
    SharedPBool needMult = this.needMult;
    if (needMult == null)
      return;
    ((IReference) needMult).Release();
  }

  public override bool OnEnter()
  {
    this.GetBuffValueComponentOnEnter(this);
    return base.OnEnter();
  }

  private void GetBuffValueComponentOnEnter(GetBuffValueComponent com)
  {
    com.R_Val1?.SetValue(0.0f);
    com.R_Val2?.SetValue(0.0f);
    com.R_Val3?.SetValue(0.0f);
    com.R_Val4?.SetValue(0.0f);
    com.R_Val5?.SetValue(0.0f);
    com.R_Val6?.SetValue(0.0f);
    com.R_Val7?.SetValue(0.0f);
    com.R_Val8?.SetValue(0.0f);
    com.R_Val9?.SetValue(0.0f);
    com.R_Val10?.SetValue(0.0f);
    if (com.Self == null)
      return;
    BuffUnit buff;
    if (!Singleton<ContextManager>.instance.TryGetRootBuff(com.Self, out buff))
    {
      LogManager.UnitLogError(com.Self, "@策划 获取Buff数据错误");
    }
    else
    {
      AllValueSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(buff.ExcelID);
      if (sht == null)
      {
        LogManager.UnitLogError(com.Self, $"@策划 获取[AllValueSht] buffID: {buff.ExcelID} 错误,请查看配置!");
      }
      else
      {
        SharedPBool needMult = this.needMult;
        if ((needMult != null ? (needMult.Value ? 1 : 0) : 0) != 0)
        {
          int buffLayer = buff.buffLayer;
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
        }
        else
        {
          com.R_Val1?.SetValue(sht.Val_1);
          com.R_Val2?.SetValue(sht.Val_2);
          com.R_Val3?.SetValue(sht.Val_3);
          com.R_Val4?.SetValue(sht.Val_4);
          com.R_Val5?.SetValue(sht.Val_5);
          com.R_Val6?.SetValue(sht.Val_6);
          com.R_Val7?.SetValue(sht.Val_7);
          com.R_Val8?.SetValue(sht.Val_8);
          com.R_Val9?.SetValue(sht.Val_9);
          com.R_Val10?.SetValue(sht.Val_10);
        }
      }
    }
  }
}
