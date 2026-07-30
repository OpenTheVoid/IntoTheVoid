// Decompiled with JetBrains decompiler
// Type: XLua.OverloadMethodWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using XLua.LuaDLL;

#nullable disable
namespace XLua;

public class OverloadMethodWrap
{
  private ObjectTranslator translator;
  private Type targetType;
  private MethodBase method;
  private ObjectCheck[] checkArray;
  private ObjectCast[] castArray;
  private int[] inPosArray;
  private int[] outPosArray;
  private bool[] isOptionalArray;
  private object[] defaultValueArray;
  private bool isVoid = true;
  private int luaStackPosStart = 1;
  private bool targetNeeded;
  private object[] args;
  private int[] refPos;
  private Type paramsType;

  public bool HasDefalutValue { get; private set; }

  public OverloadMethodWrap(ObjectTranslator translator, Type targetType, MethodBase method)
  {
    this.translator = translator;
    this.targetType = targetType;
    this.method = method;
    this.HasDefalutValue = false;
  }

  public void Init(ObjectCheckers objCheckers, ObjectCasters objCasters)
  {
    if (typeof (Delegate) != this.targetType && typeof (Delegate).IsAssignableFrom(this.targetType) || !this.method.IsStatic || this.method.IsConstructor)
    {
      this.luaStackPosStart = 2;
      if (!this.method.IsConstructor)
        this.targetNeeded = true;
    }
    ParameterInfo[] parameters = this.method.GetParameters();
    this.refPos = new int[parameters.Length];
    List<int> intList1 = new List<int>();
    List<int> intList2 = new List<int>();
    List<ObjectCheck> objectCheckList = new List<ObjectCheck>();
    List<ObjectCast> objectCastList = new List<ObjectCast>();
    List<bool> boolList = new List<bool>();
    List<object> objectList = new List<object>();
    for (int index = 0; index < parameters.Length; ++index)
    {
      this.refPos[index] = -1;
      if (!parameters[index].IsIn && parameters[index].IsOut)
      {
        intList2.Add(index);
      }
      else
      {
        if (parameters[index].ParameterType.IsByRef)
        {
          Type elementType = parameters[index].ParameterType.GetElementType();
          if (CopyByValue.IsStruct(elementType) && elementType != typeof (Decimal))
            this.refPos[index] = intList1.Count;
          intList2.Add(index);
        }
        intList1.Add(index);
        Type type = parameters[index].IsDefined(typeof (ParamArrayAttribute), false) || !parameters[index].ParameterType.IsArray && parameters[index].ParameterType.IsByRef ? parameters[index].ParameterType.GetElementType() : parameters[index].ParameterType;
        objectCheckList.Add(objCheckers.GetChecker(type));
        objectCastList.Add(objCasters.GetCaster(type));
        boolList.Add(parameters[index].IsOptional);
        object obj = parameters[index].DefaultValue;
        if (parameters[index].IsOptional)
        {
          if (obj != null && obj.GetType() != parameters[index].ParameterType)
            obj = obj.GetType() == typeof (Missing) ? (parameters[index].ParameterType.IsValueType() ? Activator.CreateInstance(parameters[index].ParameterType) : (object) Missing.Value) : Convert.ChangeType(obj, parameters[index].ParameterType);
          this.HasDefalutValue = true;
        }
        objectList.Add(parameters[index].IsOptional ? obj : (object) null);
      }
    }
    this.checkArray = objectCheckList.ToArray();
    this.castArray = objectCastList.ToArray();
    this.inPosArray = intList1.ToArray();
    this.outPosArray = intList2.ToArray();
    this.isOptionalArray = boolList.ToArray();
    this.defaultValueArray = objectList.ToArray();
    if (parameters.Length != 0 && parameters[parameters.Length - 1].IsDefined(typeof (ParamArrayAttribute), false))
      this.paramsType = parameters[parameters.Length - 1].ParameterType.GetElementType();
    this.args = new object[parameters.Length];
    if ((object) (this.method as MethodInfo) != null)
    {
      this.isVoid = (this.method as MethodInfo).ReturnType == typeof (void);
    }
    else
    {
      if ((object) (this.method as ConstructorInfo) == null)
        return;
      this.isVoid = false;
    }
  }

  public bool Check(IntPtr L)
  {
    int num = Lua.lua_gettop(L);
    int luaStackPosStart = this.luaStackPosStart;
    for (int index = 0; index < this.checkArray.Length && (index != this.checkArray.Length - 1 || !(this.paramsType != (Type) null)); ++index)
    {
      if (luaStackPosStart > num && !this.isOptionalArray[index] || luaStackPosStart <= num && !this.checkArray[index](L, luaStackPosStart))
        return false;
      if (luaStackPosStart <= num || !this.isOptionalArray[index])
        ++luaStackPosStart;
    }
    if (!(this.paramsType != (Type) null))
      return luaStackPosStart == num + 1;
    return luaStackPosStart >= num + 1 || this.checkArray[this.checkArray.Length - 1](L, luaStackPosStart);
  }

  public int Call(IntPtr L)
  {
    try
    {
      object obj = (object) null;
      MethodBase method = this.method;
      if (this.luaStackPosStart > 1)
      {
        obj = this.translator.FastGetCSObj(L, 1);
        if ((object) (obj as Delegate) != null)
          method = (MethodBase) ((Delegate) obj).Method;
      }
      int num1 = Lua.lua_gettop(L);
      int luaStackPosStart = this.luaStackPosStart;
      for (int index = 0; index < this.castArray.Length; ++index)
      {
        if (luaStackPosStart > num1)
        {
          this.args[this.inPosArray[index]] = !(this.paramsType != (Type) null) || index != this.castArray.Length - 1 ? this.defaultValueArray[index] : (object) Array.CreateInstance(this.paramsType, 0);
        }
        else
        {
          this.args[this.inPosArray[index]] = !(this.paramsType != (Type) null) || index != this.castArray.Length - 1 ? this.castArray[index](L, luaStackPosStart, (object) null) : (object) this.translator.GetParams(L, luaStackPosStart, this.paramsType);
          ++luaStackPosStart;
        }
      }
      object o = method.IsConstructor ? ((ConstructorInfo) this.method).Invoke(this.args) : this.method.Invoke(this.targetNeeded ? obj : (object) null, this.args);
      if (this.targetNeeded && this.targetType.IsValueType())
        this.translator.Update(L, 1, obj);
      int num2 = 0;
      if (!this.isVoid)
      {
        this.translator.PushAny(L, o);
        ++num2;
      }
      for (int index = 0; index < this.outPosArray.Length; ++index)
      {
        if (this.refPos[this.outPosArray[index]] != -1)
          this.translator.Update(L, this.luaStackPosStart + this.refPos[this.outPosArray[index]], this.args[this.outPosArray[index]]);
        this.translator.PushAny(L, this.args[this.outPosArray[index]]);
        ++num2;
      }
      return num2;
    }
    finally
    {
      for (int index = 0; index < this.args.Length; ++index)
        this.args[index] = (object) null;
    }
  }
}
