// Decompiled with JetBrains decompiler
// Type: EasyExcel.EESettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.IO;
using UnityEngine;

#nullable disable
namespace EasyExcel;

public class EESettings : ScriptableObject
{
  private const string EESettingsSavedFileName = "EasyExcelSettings";
  private const string EESettingsFileExtension = ".asset";
  private const string EESettingsSavedPath = "Assets/Resources/EasyExcelSettings.asset";
  [EEComment("This row of an excel sheet is Name (starting from 0)", "指定这一行作为字段名（行号从0开始）")]
  [SerializeField]
  private int nameRowIndex;
  [EEComment("This row of an excel sheet is Type (starting from 0)", "指定这一行作为字段类型（行号从0开始）")]
  [SerializeField]
  private int typeRowIndex;
  [EEComment("This row of an excel sheet is where real data starts (starting from 0)", "指定这一行作为数据开始的行（行号从0开始）")]
  [SerializeField]
  private int dataStartIndex;
  [EEComment("This is where the generated ScriptableObject files will be", "生成的ScriptableObject文件的目标路径")]
  [SerializeField]
  private string generatedAssetPath;
  [EEComment("This is where the generated csharp files will be", "生成的C#文件的目标路径")]
  [SerializeField]
  private string generatedScriptPath;
  [EEComment("Postfix of generated sheet data classes", "生成的Excel页数据类名的前缀")]
  [SerializeField]
  private string sheetDataPostfix;
  [EEComment("Postfix of generated row data classes", "生成的Excel行数据类名的后缀")]
  [SerializeField]
  private string rowDataPostfix;
  [EEComment("The namespace of generated classes from excel files", "生成的C#类的命名空间")]
  [SerializeField]
  private string nameSpace;
  [EEComment("Use the name of the excel file as the namespace of generated classes from that excel file", "使用Excel文件名作为生成的C#类的命名空间（用于不同文件中包含相同数据页名）")]
  [SerializeField]
  private bool useFileNameAsNameSpace;
  [EEComment("Prefix of the namespace from the name of the excel file", "Excel文件名命名空间附加前缀（防止命名冲突）")]
  [SerializeField]
  private string nameSpacePrefix;
  [SerializeField]
  private EELang lang;
  [NonSerialized]
  public bool ShowHelp = true;
  private static EESettings _current;

  private bool modified
  {
    set
    {
    }
  }

  public int NameRowIndex
  {
    get => this.nameRowIndex;
    set
    {
      if (this.nameRowIndex == value)
        return;
      this.nameRowIndex = value;
      this.modified = true;
    }
  }

  public int TypeRowIndex
  {
    get => this.typeRowIndex;
    set
    {
      if (this.typeRowIndex == value)
        return;
      this.typeRowIndex = value;
      this.modified = true;
    }
  }

  public int DataStartIndex
  {
    get => this.dataStartIndex;
    set
    {
      if (this.dataStartIndex == value)
        return;
      this.dataStartIndex = value;
      this.modified = true;
    }
  }

  public string GeneratedAssetPath
  {
    get => this.generatedAssetPath;
    set
    {
      if (this.generatedAssetPath == value)
        return;
      this.generatedAssetPath = value;
      this.modified = true;
    }
  }

  public string GeneratedScriptPath
  {
    get => this.generatedScriptPath;
    set
    {
      if (this.generatedScriptPath == value)
        return;
      this.generatedScriptPath = value;
      this.modified = true;
    }
  }

  public string SheetDataPostfix
  {
    get => this.sheetDataPostfix;
    set
    {
      if (this.sheetDataPostfix == value)
        return;
      this.sheetDataPostfix = value;
      this.modified = true;
    }
  }

  public string RowDataPostfix
  {
    get => this.rowDataPostfix;
    set
    {
      if (this.rowDataPostfix == value)
        return;
      this.rowDataPostfix = value;
      this.modified = true;
    }
  }

  public string NameSpace
  {
    get => this.nameSpace;
    set
    {
      if (this.nameSpace == value)
        return;
      this.nameSpace = value;
      this.modified = true;
    }
  }

  public string NameSpacePrefix
  {
    get => this.nameSpacePrefix;
    set
    {
      if (this.nameSpacePrefix == value)
        return;
      this.nameSpacePrefix = value;
      this.modified = true;
    }
  }

  public bool UseFileNameAsNameSpace
  {
    get => this.useFileNameAsNameSpace;
    set
    {
      if (this.useFileNameAsNameSpace == value)
        return;
      this.useFileNameAsNameSpace = value;
      this.modified = true;
    }
  }

  public EELang Lang
  {
    get => this.lang;
    set
    {
      if (this.lang == value)
        return;
      this.lang = value;
      this.modified = true;
    }
  }

  public string GetNameSpace(string fileName)
  {
    return !this.UseFileNameAsNameSpace ? this.NameSpace : this.NameSpacePrefix + Path.GetFileNameWithoutExtension(fileName);
  }

  public void ResetAll()
  {
    this.NameRowIndex = 0;
    this.TypeRowIndex = 1;
    this.DataStartIndex = 2;
    this.GeneratedAssetPath = "Assets/ABResources/Data/Xlsl/";
    this.GeneratedScriptPath = "Assets/CODEROR/Scripts/TableData/";
    this.SheetDataPostfix = "Sheet";
    this.RowDataPostfix = "";
    this.NameSpace = "TPSData";
    this.NameSpacePrefix = "EasyExcel_";
    this.UseFileNameAsNameSpace = false;
  }

  public static EESettings Current
  {
    get
    {
      if ((UnityEngine.Object) EESettings._current != (UnityEngine.Object) null)
        return EESettings._current;
      EESettings._current = ResourceManager.LoadAssetSync<EESettings>("Assets/Resources/EasyExcelSettings.asset");
      return EESettings._current;
    }
  }

  public string GetRowDataClassName(string fileName, string sheetName, bool includeNameSpace = false)
  {
    return (includeNameSpace ? this.GetNameSpace(fileName) + "." : (string) null) + sheetName + this.RowDataPostfix;
  }

  public string GetSheetClassName(string fileName, string sheetName)
  {
    return $"{Path.GetFileNameWithoutExtension(fileName)}_{sheetName}{this.SheetDataPostfix}";
  }

  public string GetSheetInspectorClassName(string fileName, string sheetName)
  {
    return $"{Path.GetFileNameWithoutExtension(fileName)}_{sheetName}Inspector";
  }

  public string GetAssetFileName(string fileName, string sheetName)
  {
    return $"{Path.GetFileNameWithoutExtension(fileName)}_{sheetName}{this.SheetDataPostfix}.asset";
  }

  public string GetCSharpFileName(string fileName, string sheetName)
  {
    return this.GetSheetClassName(fileName, sheetName) + ".cs";
  }

  public string GetSheetInspectorFileName(string fileName, string sheetName)
  {
    return this.GetSheetInspectorClassName(fileName, sheetName) + ".cs";
  }

  public string GetSheetName(System.Type sheetClassType)
  {
    string[] strArray = sheetClassType.Name.Split('.', StringSplitOptions.None);
    string str1 = strArray[strArray.Length - 1];
    string str2 = str1.Substring(str1.IndexOf('_') + 1);
    return !string.IsNullOrEmpty(this.SheetDataPostfix) ? str2.Substring(0, str2.IndexOf(this.SheetDataPostfix, StringComparison.Ordinal)) : str2;
  }
}
