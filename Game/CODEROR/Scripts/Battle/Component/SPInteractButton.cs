// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.SPInteractButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class SPInteractButton : 
  IFormat<int>,
  IDynamicReference,
  IDynamicCopy<IFormat<int>>,
  IReference
{
  public void SafeSetReferenceID(int uid)
  {
  }

  public IFormat<int> Copy() => (IFormat<int>) ReferencePool.Acquire<SPInteractButton>();

  public void Clear()
  {
  }

  public string Output(int input)
  {
    if (input <= 0)
      return LanguageManager.GetText(43198652);
    return input < 10 ? input.ToString() + "次" : "10次";
  }
}
