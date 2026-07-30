// Decompiled with JetBrains decompiler
// Type: CommonSharedPVec3CalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSharedPVec3CalComponent : CommonComponentBase
{
  public SharedPVector3 Value1;
  public SharedPVector3 Value2;
  public SharedPVector3 R_result;
  public SharedPBool R_absResult;
  public SpecifyCalType _calType;

  public override void EditorInit()
  {
    this.Value1 = SharedPVector3.Acquire();
    this.Value2 = SharedPVector3.Acquire();
    this.R_result = SharedPVector3.Acquire();
    this.R_absResult = SharedPBool.Acquire();
  }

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
    this.OnEnter(this.Self);
    return base.OnEnter();
  }

  public override void OnEnter(BaseUnit context)
  {
    int uid = context.UID;
    if (this.Value1 == null)
      LogManager.LogError("@策划 [CommonSharedPVec3CalComponent] 组件 Value1 == null");
    else if (this.Value2 == null)
    {
      LogManager.LogError("@策划 [CommonSharedPVec3CalComponent] 组件 Value2 == null");
    }
    else
    {
      Vector3 vector3_1 = this.Value1.GetValue(uid);
      Vector3 vector3_2 = this.Value2.GetValue(uid);
      SharedPBool rAbsResult = this.R_absResult;
      bool flag = rAbsResult != null && rAbsResult.GetValue(uid);
      switch (this._calType)
      {
        case SpecifyCalType.Multi:
          Vector3 vector3_3;
          vector3_3.x = vector3_1.x * vector3_2.x;
          vector3_3.y = vector3_1.y * vector3_2.y;
          vector3_3.z = vector3_1.z * vector3_2.z;
          vector3_3.x = flag ? Mathf.Abs(vector3_3.x) : vector3_3.x;
          vector3_3.y = flag ? Mathf.Abs(vector3_3.y) : vector3_3.y;
          vector3_3.z = flag ? Mathf.Abs(vector3_3.z) : vector3_3.z;
          this.R_result.SetValue(uid, vector3_3);
          break;
        case SpecifyCalType.Add:
          Vector3 vector3_4 = vector3_1 + vector3_2;
          vector3_4.x = flag ? Mathf.Abs(vector3_4.x) : vector3_4.x;
          vector3_4.y = flag ? Mathf.Abs(vector3_4.y) : vector3_4.y;
          vector3_4.z = flag ? Mathf.Abs(vector3_4.z) : vector3_4.z;
          this.R_result.SetValue(uid, vector3_4);
          break;
        case SpecifyCalType.Subtract:
          Vector3 vector3_5 = vector3_1 - vector3_2;
          vector3_5.x = flag ? Mathf.Abs(vector3_5.x) : vector3_5.x;
          vector3_5.y = flag ? Mathf.Abs(vector3_5.y) : vector3_5.y;
          vector3_5.z = flag ? Mathf.Abs(vector3_5.z) : vector3_5.z;
          this.R_result.SetValue(uid, vector3_5);
          break;
        case SpecifyCalType.Divide:
          if ((double) vector3_2.x == 0.0 || (double) vector3_2.y == 0.0 || (double) vector3_2.z == 0.0)
          {
            LogManager.LogError($"@策划 @ID:{context.ExcelID} [CommonSharedPVec3CalComponent] 组件 除数 Value2 == 0");
            break;
          }
          Vector3 vector3_6;
          vector3_6.x = vector3_1.x / vector3_2.x;
          vector3_6.y = vector3_1.y / vector3_2.y;
          vector3_6.z = vector3_1.z / vector3_2.z;
          vector3_6.x = flag ? Mathf.Abs(vector3_6.x) : vector3_6.x;
          vector3_6.y = flag ? Mathf.Abs(vector3_6.y) : vector3_6.y;
          vector3_6.z = flag ? Mathf.Abs(vector3_6.z) : vector3_6.z;
          this.R_result.SetValue(uid, vector3_6);
          break;
        case SpecifyCalType.Additive:
          Vector3 vector3_7;
          vector3_7.x = vector3_1.x * (1f + vector3_2.x);
          vector3_7.y = vector3_1.y * (1f + vector3_2.y);
          vector3_7.z = vector3_1.z * (1f + vector3_2.z);
          vector3_7.x = flag ? Mathf.Abs(vector3_7.x) : vector3_7.x;
          vector3_7.y = flag ? Mathf.Abs(vector3_7.y) : vector3_7.y;
          vector3_7.z = flag ? Mathf.Abs(vector3_7.z) : vector3_7.z;
          this.R_result.SetValue(uid, vector3_7);
          break;
        case SpecifyCalType.Pow:
          LogManager.LogError("通用vec3计算组件 不支持Pow");
          break;
        default:
          LogManager.LogError($"未实现{this._calType}");
          break;
      }
    }
  }
}
