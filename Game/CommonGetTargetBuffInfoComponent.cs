// Decompiled with JetBrains decompiler
// Type: CommonGetTargetBuffInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetTargetBuffInfoComponent : CommonComponentBase
{
  public SharedPInt BuffID;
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
  public SharedPFloat R_Val11;
  public SharedPFloat R_Val12;
  public SharedPFloat R_Val13;
  public SharedPFloat R_Val14;
  public SharedPFloat R_Val15;
  public SharedPFloat R_Val16;
  public SharedPFloat R_Val17;
  public SharedPFloat R_Val18;
  public SharedPFloat R_Val19;
  public SharedPFloat R_Val20;

  public override void OnAwake(int uid)
  {
    this.BuffID?.SafeSetReferenceID(uid);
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
    this.R_Val11?.SafeSetReferenceID(uid);
    this.R_Val12?.SafeSetReferenceID(uid);
    this.R_Val13?.SafeSetReferenceID(uid);
    this.R_Val14?.SafeSetReferenceID(uid);
    this.R_Val15?.SafeSetReferenceID(uid);
    this.R_Val16?.SafeSetReferenceID(uid);
    this.R_Val17?.SafeSetReferenceID(uid);
    this.R_Val18?.SafeSetReferenceID(uid);
    this.R_Val19?.SafeSetReferenceID(uid);
    this.R_Val20?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetTargetBuffInfoComponent buffInfoComponent = ReferencePool.Acquire<CommonGetTargetBuffInfoComponent>();
    buffInfoComponent.BuffID = this.BuffID?.Copy();
    buffInfoComponent.R_Val1 = this.R_Val1?.Copy();
    buffInfoComponent.R_Val2 = this.R_Val2?.Copy();
    buffInfoComponent.R_Val3 = this.R_Val3?.Copy();
    buffInfoComponent.R_Val4 = this.R_Val4?.Copy();
    buffInfoComponent.R_Val5 = this.R_Val5?.Copy();
    buffInfoComponent.R_Val6 = this.R_Val6?.Copy();
    buffInfoComponent.R_Val7 = this.R_Val7?.Copy();
    buffInfoComponent.R_Val8 = this.R_Val8?.Copy();
    buffInfoComponent.R_Val9 = this.R_Val9?.Copy();
    buffInfoComponent.R_Val10 = this.R_Val10?.Copy();
    buffInfoComponent.R_Val11 = this.R_Val11?.Copy();
    buffInfoComponent.R_Val12 = this.R_Val12?.Copy();
    buffInfoComponent.R_Val13 = this.R_Val13?.Copy();
    buffInfoComponent.R_Val14 = this.R_Val14?.Copy();
    buffInfoComponent.R_Val15 = this.R_Val15?.Copy();
    buffInfoComponent.R_Val16 = this.R_Val16?.Copy();
    buffInfoComponent.R_Val17 = this.R_Val17?.Copy();
    buffInfoComponent.R_Val18 = this.R_Val18?.Copy();
    buffInfoComponent.R_Val19 = this.R_Val19?.Copy();
    buffInfoComponent.R_Val20 = this.R_Val20?.Copy();
    return (IComponent) buffInfoComponent;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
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
    SharedPFloat rVal11 = this.R_Val11;
    if (rVal11 != null)
      ((IReference) rVal11).Release();
    SharedPFloat rVal12 = this.R_Val12;
    if (rVal12 != null)
      ((IReference) rVal12).Release();
    SharedPFloat rVal13 = this.R_Val13;
    if (rVal13 != null)
      ((IReference) rVal13).Release();
    SharedPFloat rVal14 = this.R_Val14;
    if (rVal14 != null)
      ((IReference) rVal14).Release();
    SharedPFloat rVal15 = this.R_Val15;
    if (rVal15 != null)
      ((IReference) rVal15).Release();
    SharedPFloat rVal16 = this.R_Val16;
    if (rVal16 != null)
      ((IReference) rVal16).Release();
    SharedPFloat rVal17 = this.R_Val17;
    if (rVal17 != null)
      ((IReference) rVal17).Release();
    SharedPFloat rVal18 = this.R_Val18;
    if (rVal18 != null)
      ((IReference) rVal18).Release();
    SharedPFloat rVal19 = this.R_Val19;
    if (rVal19 != null)
      ((IReference) rVal19).Release();
    SharedPFloat rVal20 = this.R_Val20;
    if (rVal20 == null)
      return;
    ((IReference) rVal20).Release();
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
    this.R_Val11?.SetValue(0.0f);
    this.R_Val12?.SetValue(0.0f);
    this.R_Val13?.SetValue(0.0f);
    this.R_Val14?.SetValue(0.0f);
    this.R_Val15?.SetValue(0.0f);
    this.R_Val16?.SetValue(0.0f);
    this.R_Val17?.SetValue(0.0f);
    this.R_Val18?.SetValue(0.0f);
    this.R_Val19?.SetValue(0.0f);
    this.R_Val20?.SetValue(0.0f);
    SharedPInt buffId = this.BuffID;
    int key = buffId != null ? buffId.Value : 0;
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(key);
    if (allValueSht == null)
      return false;
    this.R_Val1?.SetValue(allValueSht.Val_1);
    this.R_Val2?.SetValue(allValueSht.Val_2);
    this.R_Val3?.SetValue(allValueSht.Val_3);
    this.R_Val4?.SetValue(allValueSht.Val_4);
    this.R_Val5?.SetValue(allValueSht.Val_5);
    this.R_Val6?.SetValue(allValueSht.Val_6);
    this.R_Val7?.SetValue(allValueSht.Val_7);
    this.R_Val8?.SetValue(allValueSht.Val_8);
    this.R_Val9?.SetValue(allValueSht.Val_9);
    this.R_Val10?.SetValue(allValueSht.Val_10);
    this.R_Val11?.SetValue(allValueSht.Val_11);
    this.R_Val12?.SetValue(allValueSht.Val_12);
    this.R_Val13?.SetValue(allValueSht.Val_13);
    this.R_Val14?.SetValue(allValueSht.Val_14);
    this.R_Val15?.SetValue(allValueSht.Val_15);
    this.R_Val16?.SetValue(allValueSht.Val_16);
    this.R_Val17?.SetValue(allValueSht.Val_17);
    this.R_Val18?.SetValue(allValueSht.Val_18);
    this.R_Val19?.SetValue(allValueSht.Val_19);
    this.R_Val20?.SetValue(allValueSht.Val_20);
    return true;
  }

  public override bool OnExit() => true;
}
