// Decompiled with JetBrains decompiler
// Type: ExampleLoadData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

#nullable disable
public class ExampleLoadData : MonoBehaviour
{
  private readonly EEDataManager _eeDataManager = new EEDataManager();

  private void Awake()
  {
    this._eeDataManager.Load();
    this.FindDataExample();
  }

  private void FindDataExample()
  {
  }

  private void OnGUI() => ExampleLoadData.gui(this._eeDataManager);

  public static void gui(EEDataManager eeDataManager)
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = num1 + 1;
    GUI.Label(new Rect(10f, (float) (num2 + num3 * 40), 800f, 40f), "API examples:");
    int num4 = num3 + 1;
    GUI.Label(new Rect(30f, (float) (num2 + num4 * 40), 800f, 40f), "1.Load all data:\n    <color=#569CD6>EEDataManager.Load();</color>");
    int num5 = num4 + 1;
    GUI.Label(new Rect(30f, (float) (num2 + num5 * 40), 800f, 40f), "2.Find a XXXData by id (int or string):\n    <color=#569CD6>EEDataManager.Get<XXXData>(id);</color>");
    int num6 = num5 + 1;
    GUI.Label(new Rect(30f, (float) (num2 + num6 * 40), 800f, 40f), "3.Find XXXData list:\n    <color=#569CD6>EEDataManager.GetList<XXXData>();</color>");
    int num7 = num6 + 1;
    Assembly sourceAssembly = EEUtility.GetSourceAssembly();
    IEnumerable<System.Type> source1 = ((IEnumerable<System.Type>) sourceAssembly.GetTypes()).Where<System.Type>((Func<System.Type, bool>) (t => t.IsSubclassOf(typeof (EERowDataCollection))));
    if (!(source1 is System.Type[] typeArray))
      typeArray = source1.ToArray<System.Type>();
    System.Type[] source2 = typeArray;
    if (!((IEnumerable<System.Type>) source2).Any<System.Type>())
    {
      GUI.Label(new Rect(10f, (float) (num7 * 40), 800f, 100f), "<color=#FF5555>No data loaded, you need to import excel files first by Tools->EasyExcel->Import.</color>");
    }
    else
    {
      int y = num7 * 40 + 20;
      GUI.Label(new Rect(10f, (float) y, 800f, 30f), $"Loaded <color=#569CD6>{((IEnumerable<System.Type>) source2).Count<System.Type>()}</color> sheets:");
      int num8 = y + 30;
      int num9 = 0;
      foreach (System.Type sheetClassType in source2)
      {
        string[] strArray = sheetClassType.FullName.Split('.', StringSplitOptions.None);
        string fileName = strArray.Length == 1 ? (string) null : strArray[0].Substring(EESettings.Current.NameSpacePrefix.Length);
        string str = strArray.Length == 1 ? strArray[0] : strArray[1];
        string sheetName = EESettings.Current.GetSheetName(sheetClassType);
        string rowDataClassName1 = EESettings.Current.GetRowDataClassName(fileName, sheetName, true);
        System.Type type = sourceAssembly.GetType(rowDataClassName1);
        List<EERowData> list = eeDataManager.GetList(type);
        string rowDataClassName2 = EESettings.Current.GetRowDataClassName(fileName, sheetName);
        GUI.Label(new Rect(30f, (float) (num8 + num9 * 20), 380f, 20f), $"Sheet Class: <color=#569CD6>{str}</color>");
        GUI.Label(new Rect(410f, (float) (num8 + num9 * 20), 250f, 20f), $"RowData Class: <color=#569CD6>{rowDataClassName2}</color>");
        GUI.Label(new Rect(660f, (float) (num8 + num9 * 20), 200f, 20f), $"Rows: <color=#569CD6>{(list != null ? (object) list.Count.ToString() : (object) "empty")}</color>");
        ++num9;
      }
    }
  }
}
