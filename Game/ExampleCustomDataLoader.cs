// Decompiled with JetBrains decompiler
// Type: ExampleCustomDataLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using UnityEngine;

#nullable disable
public class ExampleCustomDataLoader : MonoBehaviour
{
  private EEDataManager _eeDataManager;

  private void Start()
  {
  }

  private void OnGUI() => ExampleLoadData.gui(this._eeDataManager);
}
