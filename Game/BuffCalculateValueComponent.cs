// Decompiled with JetBrains decompiler
// Type: BuffCalculateValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffCalculateValueComponent : BuffComponentBase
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
  public SharedPFloat R_Stack;

  public override bool IsStateless => true;

  public override void EditorInit()
  {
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
    this.R_Stack = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override void OnEnter(BaseUnit baseUnit)
  {
    int uid = this.UID;
    this.R_Val1?.SetValue(uid, 0.0f);
    this.R_Val2?.SetValue(uid, 0.0f);
    this.R_Val3?.SetValue(uid, 0.0f);
    this.R_Val4?.SetValue(uid, 0.0f);
    this.R_Val5?.SetValue(uid, 0.0f);
    this.R_Val6?.SetValue(uid, 0.0f);
    this.R_Val7?.SetValue(uid, 0.0f);
    this.R_Val8?.SetValue(uid, 0.0f);
    this.R_Val9?.SetValue(uid, 0.0f);
    this.R_Val10?.SetValue(uid, 0.0f);
    this.R_Stack?.SetValue(uid, 0.0f);
    BuffUnit buffUnit = baseUnit as BuffUnit;
    AllValueSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(buffUnit.ExcelID);
    if (sht == null)
    {
      LogManager.BCLogError("[AllValueSht] 未找到 :" + buffUnit.ExcelID.ToString());
    }
    else
    {
      int buffLayer = buffUnit.buffLayer;
      this.R_Val1?.SetValue(uid, this.CalculateValue(sht, 1, buffLayer));
      this.R_Val2?.SetValue(uid, this.CalculateValue(sht, 2, buffLayer));
      this.R_Val3?.SetValue(uid, this.CalculateValue(sht, 3, buffLayer));
      this.R_Val4?.SetValue(uid, this.CalculateValue(sht, 4, buffLayer));
      this.R_Val5?.SetValue(uid, this.CalculateValue(sht, 5, buffLayer));
      this.R_Val6?.SetValue(uid, this.CalculateValue(sht, 6, buffLayer));
      this.R_Val7?.SetValue(uid, this.CalculateValue(sht, 7, buffLayer));
      this.R_Val8?.SetValue(uid, this.CalculateValue(sht, 8, buffLayer));
      this.R_Val9?.SetValue(uid, this.CalculateValue(sht, 9, buffLayer));
      this.R_Val10?.SetValue(uid, this.CalculateValue(sht, 10, buffLayer));
      this.R_Stack?.SetValue(uid, (float) buffLayer);
    }
  }

  public override bool OnEnter()
  {
    this.OnEnter((BaseUnit) this.m_Buff);
    return true;
  }

  private float CalculateValue(AllValueSht sht, int index, int buffStack)
  {
    FormulaUtilities.BuffVal cal = FormulaCalculate.cal;
    cal.BuffStack = (double) buffStack;
    switch (index)
    {
      case 1:
        cal.BuffValue = (double) sht.Val_1;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_1) ? 0.0 : (double) sht.StackMult_1[0];
        break;
      case 2:
        cal.BuffValue = (double) sht.Val_2;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_2) ? 0.0 : (double) sht.StackMult_2[0];
        break;
      case 3:
        cal.BuffValue = (double) sht.Val_3;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_3) ? 0.0 : (double) sht.StackMult_3[0];
        break;
      case 4:
        cal.BuffValue = (double) sht.Val_4;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_4) ? 0.0 : (double) sht.StackMult_4[0];
        break;
      case 5:
        cal.BuffValue = (double) sht.Val_5;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_5) ? 0.0 : (double) sht.StackMult_5[0];
        break;
      case 6:
        cal.BuffValue = (double) sht.Val_6;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_6) ? 0.0 : (double) sht.StackMult_6[0];
        break;
      case 7:
        cal.BuffValue = (double) sht.Val_7;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_7) ? 0.0 : (double) sht.StackMult_7[0];
        break;
      case 8:
        cal.BuffValue = (double) sht.Val_8;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_8) ? 0.0 : (double) sht.StackMult_8[0];
        break;
      case 9:
        cal.BuffValue = (double) sht.Val_9;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_9) ? 0.0 : (double) sht.StackMult_9[0];
        break;
      case 10:
        cal.BuffValue = (double) sht.Val_10;
        cal.StackMult = LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.StackMult_10) ? 0.0 : (double) sht.StackMult_10[0];
        break;
    }
    return (float) cal.GetValue();
  }
}
