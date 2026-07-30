// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Json
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Ink.Runtime;

public static class Json
{
  private static string[] _controlCommandNames = new string[24];

  public static List<T> JArrayToRuntimeObjList<T>(List<object> jArray, bool skipLast = false) where T : Object
  {
    int count = jArray.Count;
    if (skipLast)
      --count;
    List<T> runtimeObjList = new List<T>(jArray.Count);
    for (int index = 0; index < count; ++index)
    {
      T runtimeObject = Json.JTokenToRuntimeObject(jArray[index]) as T;
      runtimeObjList.Add(runtimeObject);
    }
    return runtimeObjList;
  }

  public static List<Object> JArrayToRuntimeObjList(List<object> jArray, bool skipLast = false)
  {
    return Json.JArrayToRuntimeObjList<Object>(jArray, skipLast);
  }

  public static void WriteDictionaryRuntimeObjs(
    SimpleJson.Writer writer,
    Dictionary<string, Object> dictionary)
  {
    writer.WriteObjectStart();
    foreach (KeyValuePair<string, Object> keyValuePair in dictionary)
    {
      writer.WritePropertyStart(keyValuePair.Key);
      Json.WriteRuntimeObject(writer, keyValuePair.Value);
      writer.WritePropertyEnd();
    }
    writer.WriteObjectEnd();
  }

  public static void WriteListRuntimeObjs(SimpleJson.Writer writer, List<Object> list)
  {
    writer.WriteArrayStart();
    foreach (Object @object in list)
      Json.WriteRuntimeObject(writer, @object);
    writer.WriteArrayEnd();
  }

  public static void WriteIntDictionary(SimpleJson.Writer writer, Dictionary<string, int> dict)
  {
    writer.WriteObjectStart();
    foreach (KeyValuePair<string, int> keyValuePair in dict)
      writer.WriteProperty(keyValuePair.Key, keyValuePair.Value);
    writer.WriteObjectEnd();
  }

  public static void WriteRuntimeObject(SimpleJson.Writer writer, Object obj)
  {
    Container container = obj as Container;
    if ((bool) (Object) container)
    {
      Json.WriteRuntimeContainer(writer, container);
    }
    else
    {
      Divert divert = obj as Divert;
      if ((bool) (Object) divert)
      {
        string name = "->";
        if (divert.isExternal)
          name = "x()";
        else if (divert.pushesToStack)
        {
          if (divert.stackPushType == PushPopType.Function)
            name = "f()";
          else if (divert.stackPushType == PushPopType.Tunnel)
            name = "->t->";
        }
        string content = !divert.hasVariableTarget ? divert.targetPathString : divert.variableDivertName;
        writer.WriteObjectStart();
        writer.WriteProperty(name, content);
        if (divert.hasVariableTarget)
          writer.WriteProperty("var", true);
        if (divert.isConditional)
          writer.WriteProperty("c", true);
        if (divert.externalArgs > 0)
          writer.WriteProperty("exArgs", divert.externalArgs);
        writer.WriteObjectEnd();
      }
      else
      {
        ChoicePoint choicePoint = obj as ChoicePoint;
        if ((bool) (Object) choicePoint)
        {
          writer.WriteObjectStart();
          writer.WriteProperty("*", choicePoint.pathStringOnChoice);
          writer.WriteProperty("flg", choicePoint.flags);
          writer.WriteObjectEnd();
        }
        else
        {
          BoolValue boolValue = obj as BoolValue;
          if ((bool) (Object) boolValue)
          {
            writer.Write(boolValue.value);
          }
          else
          {
            IntValue intValue = obj as IntValue;
            if ((bool) (Object) intValue)
            {
              writer.Write(intValue.value);
            }
            else
            {
              FloatValue floatValue = obj as FloatValue;
              if ((bool) (Object) floatValue)
              {
                writer.Write(floatValue.value);
              }
              else
              {
                StringValue stringValue = obj as StringValue;
                if ((bool) (Object) stringValue)
                {
                  if (stringValue.isNewline)
                  {
                    writer.Write("\\n", false);
                  }
                  else
                  {
                    writer.WriteStringStart();
                    writer.WriteStringInner("^");
                    writer.WriteStringInner(stringValue.value);
                    writer.WriteStringEnd();
                  }
                }
                else
                {
                  ListValue listVal = obj as ListValue;
                  if ((bool) (Object) listVal)
                  {
                    Json.WriteInkList(writer, listVal);
                  }
                  else
                  {
                    DivertTargetValue divertTargetValue = obj as DivertTargetValue;
                    if ((bool) (Object) divertTargetValue)
                    {
                      writer.WriteObjectStart();
                      writer.WriteProperty("^->", divertTargetValue.value.componentsString);
                      writer.WriteObjectEnd();
                    }
                    else
                    {
                      VariablePointerValue variablePointerValue = obj as VariablePointerValue;
                      if ((bool) (Object) variablePointerValue)
                      {
                        writer.WriteObjectStart();
                        writer.WriteProperty("^var", variablePointerValue.value);
                        writer.WriteProperty("ci", variablePointerValue.contextIndex);
                        writer.WriteObjectEnd();
                      }
                      else if ((bool) (Object) (obj as Glue))
                      {
                        writer.Write("<>");
                      }
                      else
                      {
                        ControlCommand controlCommand = obj as ControlCommand;
                        if ((bool) (Object) controlCommand)
                        {
                          writer.Write(Json._controlCommandNames[(int) controlCommand.commandType]);
                        }
                        else
                        {
                          NativeFunctionCall nativeFunctionCall = obj as NativeFunctionCall;
                          if ((bool) (Object) nativeFunctionCall)
                          {
                            string str = nativeFunctionCall.name;
                            if (str == "^")
                              str = "L^";
                            writer.Write(str);
                          }
                          else
                          {
                            VariableReference variableReference = obj as VariableReference;
                            if ((bool) (Object) variableReference)
                            {
                              writer.WriteObjectStart();
                              string pathStringForCount = variableReference.pathStringForCount;
                              if (pathStringForCount != null)
                                writer.WriteProperty("CNT?", pathStringForCount);
                              else
                                writer.WriteProperty("VAR?", variableReference.name);
                              writer.WriteObjectEnd();
                            }
                            else
                            {
                              VariableAssignment variableAssignment = obj as VariableAssignment;
                              if ((bool) (Object) variableAssignment)
                              {
                                writer.WriteObjectStart();
                                string name = variableAssignment.isGlobal ? "VAR=" : "temp=";
                                writer.WriteProperty(name, variableAssignment.variableName);
                                if (!variableAssignment.isNewDeclaration)
                                  writer.WriteProperty("re", true);
                                writer.WriteObjectEnd();
                              }
                              else if ((bool) (Object) (obj as Void))
                              {
                                writer.Write("void");
                              }
                              else
                              {
                                Tag tag = obj as Tag;
                                if ((bool) (Object) tag)
                                {
                                  writer.WriteObjectStart();
                                  writer.WriteProperty("#", tag.text);
                                  writer.WriteObjectEnd();
                                }
                                else
                                {
                                  Choice choice = obj as Choice;
                                  if (!(bool) (Object) choice)
                                    throw new Exception("Failed to write runtime object to JSON: " + obj?.ToString());
                                  Json.WriteChoice(writer, choice);
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }

  public static Dictionary<string, Object> JObjectToDictionaryRuntimeObjs(
    Dictionary<string, object> jObject)
  {
    Dictionary<string, Object> dictionaryRuntimeObjs = new Dictionary<string, Object>(jObject.Count);
    foreach (KeyValuePair<string, object> keyValuePair in jObject)
      dictionaryRuntimeObjs[keyValuePair.Key] = Json.JTokenToRuntimeObject(keyValuePair.Value);
    return dictionaryRuntimeObjs;
  }

  public static Dictionary<string, int> JObjectToIntDictionary(Dictionary<string, object> jObject)
  {
    Dictionary<string, int> intDictionary = new Dictionary<string, int>(jObject.Count);
    foreach (KeyValuePair<string, object> keyValuePair in jObject)
      intDictionary[keyValuePair.Key] = (int) keyValuePair.Value;
    return intDictionary;
  }

  public static Object JTokenToRuntimeObject(object token)
  {
    if (token is int || token is float || token is bool)
      return (Object) Value.Create(token);
    if (token is string)
    {
      string functionName = (string) token;
      switch (functionName[0])
      {
        case '\n':
          if (functionName.Length == 1)
            return (Object) new StringValue("\n");
          break;
        case '^':
          return (Object) new StringValue(functionName.Substring(1));
      }
      if (functionName == "<>")
        return (Object) new Glue();
      for (int index = 0; index < Json._controlCommandNames.Length; ++index)
      {
        string controlCommandName = Json._controlCommandNames[index];
        if (functionName == controlCommandName)
          return (Object) new ControlCommand((ControlCommand.CommandType) index);
      }
      if (functionName == "L^")
        functionName = "^";
      if (NativeFunctionCall.CallExistsWithName(functionName))
        return (Object) NativeFunctionCall.CallWithName(functionName);
      switch (functionName)
      {
        case "->->":
          return (Object) ControlCommand.PopTunnel();
        case "~ret":
          return (Object) ControlCommand.PopFunction();
        case "void":
          return (Object) new Void();
      }
    }
    if (token is Dictionary<string, object>)
    {
      Dictionary<string, object> jObj = (Dictionary<string, object>) token;
      object obj;
      if (jObj.TryGetValue("^->", out obj))
        return (Object) new DivertTargetValue(new Path((string) obj));
      if (jObj.TryGetValue("^var", out obj))
      {
        VariablePointerValue runtimeObject = new VariablePointerValue((string) obj);
        if (jObj.TryGetValue("ci", out obj))
          runtimeObject.contextIndex = (int) obj;
        return (Object) runtimeObject;
      }
      bool flag1 = false;
      bool flag2 = false;
      PushPopType pushPopType = PushPopType.Function;
      bool flag3 = false;
      if (jObj.TryGetValue("->", out obj))
        flag1 = true;
      else if (jObj.TryGetValue("f()", out obj))
      {
        flag1 = true;
        flag2 = true;
        pushPopType = PushPopType.Function;
      }
      else if (jObj.TryGetValue("->t->", out obj))
      {
        flag1 = true;
        flag2 = true;
        pushPopType = PushPopType.Tunnel;
      }
      else if (jObj.TryGetValue("x()", out obj))
      {
        flag1 = true;
        flag3 = true;
        flag2 = false;
        pushPopType = PushPopType.Function;
      }
      if (flag1)
      {
        Divert runtimeObject = new Divert();
        runtimeObject.pushesToStack = flag2;
        runtimeObject.stackPushType = pushPopType;
        runtimeObject.isExternal = flag3;
        string str = obj.ToString();
        if (jObj.TryGetValue("var", out obj))
          runtimeObject.variableDivertName = str;
        else
          runtimeObject.targetPathString = str;
        runtimeObject.isConditional = jObj.TryGetValue("c", out obj);
        if (flag3 && jObj.TryGetValue("exArgs", out obj))
          runtimeObject.externalArgs = (int) obj;
        return (Object) runtimeObject;
      }
      if (jObj.TryGetValue("*", out obj))
      {
        ChoicePoint runtimeObject = new ChoicePoint();
        runtimeObject.pathStringOnChoice = obj.ToString();
        if (jObj.TryGetValue("flg", out obj))
          runtimeObject.flags = (int) obj;
        return (Object) runtimeObject;
      }
      if (jObj.TryGetValue("VAR?", out obj))
        return (Object) new VariableReference(obj.ToString());
      if (jObj.TryGetValue("CNT?", out obj))
        return (Object) new VariableReference()
        {
          pathStringForCount = obj.ToString()
        };
      bool flag4 = false;
      bool flag5 = false;
      if (jObj.TryGetValue("VAR=", out obj))
      {
        flag4 = true;
        flag5 = true;
      }
      else if (jObj.TryGetValue("temp=", out obj))
      {
        flag4 = true;
        flag5 = false;
      }
      if (flag4)
        return (Object) new VariableAssignment(obj.ToString(), !jObj.TryGetValue("re", out obj))
        {
          isGlobal = flag5
        };
      if (jObj.TryGetValue("#", out obj))
        return (Object) new Tag((string) obj);
      if (jObj.TryGetValue("list", out obj))
      {
        Dictionary<string, object> dictionary = (Dictionary<string, object>) obj;
        InkList list = new InkList();
        if (jObj.TryGetValue("origins", out obj))
        {
          List<object> source = (List<object>) obj;
          list.SetInitialOriginNames(source.Cast<string>().ToList<string>());
        }
        foreach (KeyValuePair<string, object> keyValuePair in dictionary)
        {
          InkListItem key = new InkListItem(keyValuePair.Key);
          int num = (int) keyValuePair.Value;
          list.Add(key, num);
        }
        return (Object) new ListValue(list);
      }
      if (jObj["originalChoicePath"] != null)
        return (Object) Json.JObjectToChoice(jObj);
    }
    if (token is List<object>)
      return (Object) Json.JArrayToContainer((List<object>) token);
    if (token == null)
      return (Object) null;
    throw new Exception("Failed to convert token to runtime object: " + token?.ToString());
  }

  public static void WriteRuntimeContainer(
    SimpleJson.Writer writer,
    Container container,
    bool withoutName = false)
  {
    writer.WriteArrayStart();
    foreach (Object @object in container.content)
      Json.WriteRuntimeObject(writer, @object);
    Dictionary<string, Object> namedOnlyContent = container.namedOnlyContent;
    int countFlags = container.countFlags;
    bool flag1 = container.name != null && !withoutName;
    bool flag2 = ((namedOnlyContent != null ? 1 : (countFlags > 0 ? 1 : 0)) | (flag1 ? 1 : 0)) != 0;
    if (flag2)
      writer.WriteObjectStart();
    if (namedOnlyContent != null)
    {
      foreach (KeyValuePair<string, Object> keyValuePair in namedOnlyContent)
      {
        string key = keyValuePair.Key;
        Container container1 = keyValuePair.Value as Container;
        writer.WritePropertyStart(key);
        Json.WriteRuntimeContainer(writer, container1, true);
        writer.WritePropertyEnd();
      }
    }
    if (countFlags > 0)
      writer.WriteProperty("#f", countFlags);
    if (flag1)
      writer.WriteProperty("#n", container.name);
    if (flag2)
      writer.WriteObjectEnd();
    else
      writer.WriteNull();
    writer.WriteArrayEnd();
  }

  private static Container JArrayToContainer(List<object> jArray)
  {
    Container container1 = new Container();
    container1.content = Json.JArrayToRuntimeObjList(jArray, true);
    if (jArray[jArray.Count - 1] is Dictionary<string, object> j)
    {
      Dictionary<string, Object> dictionary = new Dictionary<string, Object>(j.Count);
      foreach (KeyValuePair<string, object> keyValuePair in j)
      {
        if (keyValuePair.Key == "#f")
          container1.countFlags = (int) keyValuePair.Value;
        else if (keyValuePair.Key == "#n")
        {
          container1.name = keyValuePair.Value.ToString();
        }
        else
        {
          Object runtimeObject = Json.JTokenToRuntimeObject(keyValuePair.Value);
          Container container2 = runtimeObject as Container;
          if ((bool) (Object) container2)
            container2.name = keyValuePair.Key;
          dictionary[keyValuePair.Key] = runtimeObject;
        }
      }
      container1.namedOnlyContent = dictionary;
    }
    return container1;
  }

  private static Choice JObjectToChoice(Dictionary<string, object> jObj)
  {
    return new Choice()
    {
      text = jObj["text"].ToString(),
      index = (int) jObj["index"],
      sourcePath = jObj["originalChoicePath"].ToString(),
      originalThreadIndex = (int) jObj["originalThreadIndex"],
      pathStringOnChoice = jObj["targetPath"].ToString()
    };
  }

  public static void WriteChoice(SimpleJson.Writer writer, Choice choice)
  {
    writer.WriteObjectStart();
    writer.WriteProperty("text", choice.text);
    writer.WriteProperty("index", choice.index);
    writer.WriteProperty("originalChoicePath", choice.sourcePath);
    writer.WriteProperty("originalThreadIndex", choice.originalThreadIndex);
    writer.WriteProperty("targetPath", choice.pathStringOnChoice);
    writer.WriteObjectEnd();
  }

  private static void WriteInkList(SimpleJson.Writer writer, ListValue listVal)
  {
    InkList inkList = listVal.value;
    writer.WriteObjectStart();
    writer.WritePropertyStart("list");
    writer.WriteObjectStart();
    foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) inkList)
    {
      InkListItem key = keyValuePair.Key;
      int i = keyValuePair.Value;
      writer.WritePropertyNameStart();
      writer.WritePropertyNameInner(key.originName ?? "?");
      writer.WritePropertyNameInner(".");
      writer.WritePropertyNameInner(key.itemName);
      writer.WritePropertyNameEnd();
      writer.Write(i);
      writer.WritePropertyEnd();
    }
    writer.WriteObjectEnd();
    writer.WritePropertyEnd();
    if (inkList.Count == 0 && inkList.originNames != null && inkList.originNames.Count > 0)
    {
      writer.WritePropertyStart("origins");
      writer.WriteArrayStart();
      foreach (string originName in inkList.originNames)
        writer.Write(originName);
      writer.WriteArrayEnd();
      writer.WritePropertyEnd();
    }
    writer.WriteObjectEnd();
  }

  public static ListDefinitionsOrigin JTokenToListDefinitions(object obj)
  {
    Dictionary<string, object> dictionary1 = (Dictionary<string, object>) obj;
    List<ListDefinition> lists = new List<ListDefinition>();
    foreach (KeyValuePair<string, object> keyValuePair1 in dictionary1)
    {
      string key = keyValuePair1.Key;
      Dictionary<string, object> dictionary2 = (Dictionary<string, object>) keyValuePair1.Value;
      Dictionary<string, int> items = new Dictionary<string, int>();
      foreach (KeyValuePair<string, object> keyValuePair2 in dictionary2)
        items.Add(keyValuePair2.Key, (int) keyValuePair2.Value);
      ListDefinition listDefinition = new ListDefinition(key, items);
      lists.Add(listDefinition);
    }
    return new ListDefinitionsOrigin(lists);
  }

  static Json()
  {
    Json._controlCommandNames[0] = "ev";
    Json._controlCommandNames[1] = "out";
    Json._controlCommandNames[2] = "/ev";
    Json._controlCommandNames[3] = "du";
    Json._controlCommandNames[4] = "pop";
    Json._controlCommandNames[5] = "~ret";
    Json._controlCommandNames[6] = "->->";
    Json._controlCommandNames[7] = "str";
    Json._controlCommandNames[8] = "/str";
    Json._controlCommandNames[9] = "nop";
    Json._controlCommandNames[10] = "choiceCnt";
    Json._controlCommandNames[11] = "turn";
    Json._controlCommandNames[12] = "turns";
    Json._controlCommandNames[13] = "readc";
    Json._controlCommandNames[14] = "rnd";
    Json._controlCommandNames[15] = "srnd";
    Json._controlCommandNames[16 /*0x10*/] = "visit";
    Json._controlCommandNames[17] = "seq";
    Json._controlCommandNames[18] = "thread";
    Json._controlCommandNames[19] = "done";
    Json._controlCommandNames[20] = "end";
    Json._controlCommandNames[21] = "listInt";
    Json._controlCommandNames[22] = "range";
    Json._controlCommandNames[23] = "lrnd";
    for (int index = 0; index < 24; ++index)
    {
      if (Json._controlCommandNames[index] == null)
        throw new Exception("Control command not accounted for in serialisation");
    }
  }
}
