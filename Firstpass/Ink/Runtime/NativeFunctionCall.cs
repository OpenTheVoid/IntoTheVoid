// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.NativeFunctionCall
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class NativeFunctionCall : Object
{
  public const string Add = "+";
  public const string Subtract = "-";
  public const string Divide = "/";
  public const string Multiply = "*";
  public const string Mod = "%";
  public const string Negate = "_";
  public const string Equal = "==";
  public const string Greater = ">";
  public const string Less = "<";
  public const string GreaterThanOrEquals = ">=";
  public const string LessThanOrEquals = "<=";
  public const string NotEquals = "!=";
  public const string Not = "!";
  public const string And = "&&";
  public const string Or = "||";
  public const string Min = "MIN";
  public const string Max = "MAX";
  public const string Pow = "POW";
  public const string Floor = "FLOOR";
  public const string Ceiling = "CEILING";
  public const string Int = "INT";
  public const string Float = "FLOAT";
  public const string Has = "?";
  public const string Hasnt = "!?";
  public const string Intersect = "^";
  public const string ListMin = "LIST_MIN";
  public const string ListMax = "LIST_MAX";
  public const string All = "LIST_ALL";
  public const string Count = "LIST_COUNT";
  public const string ValueOfList = "LIST_VALUE";
  public const string Invert = "LIST_INVERT";
  private string _name;
  private int _numberOfParameters;
  private NativeFunctionCall _prototype;
  private bool _isPrototype;
  private Dictionary<ValueType, object> _operationFuncs;
  private static Dictionary<string, NativeFunctionCall> _nativeFunctions;

  public static NativeFunctionCall CallWithName(string functionName)
  {
    return new NativeFunctionCall(functionName);
  }

  public static bool CallExistsWithName(string functionName)
  {
    NativeFunctionCall.GenerateNativeFunctionsIfNecessary();
    return NativeFunctionCall._nativeFunctions.ContainsKey(functionName);
  }

  public string name
  {
    get => this._name;
    protected set
    {
      this._name = value;
      if (this._isPrototype)
        return;
      this._prototype = NativeFunctionCall._nativeFunctions[this._name];
    }
  }

  public int numberOfParameters
  {
    get
    {
      return (bool) (Object) this._prototype ? this._prototype.numberOfParameters : this._numberOfParameters;
    }
    protected set => this._numberOfParameters = value;
  }

  public Object Call(List<Object> parameters)
  {
    if ((bool) (Object) this._prototype)
      return this._prototype.Call(parameters);
    if (this.numberOfParameters != parameters.Count)
      throw new Exception("Unexpected number of parameters");
    bool flag = false;
    foreach (Object parameter in parameters)
    {
      if (parameter is Void)
        throw new StoryException("Attempting to perform operation on a void value. Did you forget to 'return' a value from a function you called here?");
      if (parameter is ListValue)
        flag = true;
    }
    if (parameters.Count == 2 & flag)
      return (Object) this.CallBinaryListOperation(parameters);
    List<Value> singleType = this.CoerceValuesToSingleType(parameters);
    switch (singleType[0].valueType)
    {
      case ValueType.Int:
        return (Object) this.Call<int>(singleType);
      case ValueType.Float:
        return (Object) this.Call<float>(singleType);
      case ValueType.List:
        return (Object) this.Call<InkList>(singleType);
      case ValueType.String:
        return (Object) this.Call<string>(singleType);
      case ValueType.DivertTarget:
        return (Object) this.Call<Path>(singleType);
      default:
        return (Object) null;
    }
  }

  private Value Call<T>(List<Value> parametersOfSingleType)
  {
    Value obj1 = parametersOfSingleType[0];
    ValueType valueType = obj1.valueType;
    Value<T> obj2 = (Value<T>) obj1;
    int count = parametersOfSingleType.Count;
    switch (count)
    {
      case 1:
      case 2:
        object obj3 = (object) null;
        if (!this._operationFuncs.TryGetValue(valueType, out obj3))
          throw new StoryException($"Cannot perform operation '{this.name}' on {valueType.ToString()}");
        if (count != 2)
          return Value.Create(((NativeFunctionCall.UnaryOp<T>) obj3)(obj2.value));
        Value<T> obj4 = (Value<T>) parametersOfSingleType[1];
        return Value.Create(((NativeFunctionCall.BinaryOp<T>) obj3)(obj2.value, obj4.value));
      default:
        throw new Exception("Unexpected number of parameters to NativeFunctionCall: " + parametersOfSingleType.Count.ToString());
    }
  }

  private Value CallBinaryListOperation(List<Object> parameters)
  {
    if ((this.name == "+" || this.name == "-") && parameters[0] is ListValue && parameters[1] is IntValue)
      return this.CallListIncrementOperation(parameters);
    Value parameter1 = parameters[0] as Value;
    Value parameter2 = parameters[1] as Value;
    if ((this.name == "&&" || this.name == "||") && (parameter1.valueType != ValueType.List || parameter2.valueType != ValueType.List))
      return (Value) new BoolValue((bool) (this._operationFuncs[ValueType.Int] as NativeFunctionCall.BinaryOp<int>)(parameter1.isTruthy ? 1 : 0, parameter2.isTruthy ? 1 : 0));
    if (parameter1.valueType == ValueType.List && parameter2.valueType == ValueType.List)
      return this.Call<InkList>(new List<Value>()
      {
        parameter1,
        parameter2
      });
    throw new StoryException($"Can not call use '{this.name}' operation on {parameter1.valueType.ToString()} and {parameter2.valueType.ToString()}");
  }

  private Value CallListIncrementOperation(List<Object> listIntParams)
  {
    ListValue listIntParam1 = (ListValue) listIntParams[0];
    IntValue listIntParam2 = (IntValue) listIntParams[1];
    InkList list = new InkList();
    foreach (KeyValuePair<InkListItem, int> keyValuePair in (Dictionary<InkListItem, int>) listIntParam1.value)
    {
      InkListItem key1 = keyValuePair.Key;
      int val = (int) ((NativeFunctionCall.BinaryOp<int>) this._operationFuncs[ValueType.Int])(keyValuePair.Value, listIntParam2.value);
      ListDefinition listDefinition = (ListDefinition) null;
      foreach (ListDefinition origin in listIntParam1.value.origins)
      {
        if (origin.name == key1.originName)
        {
          listDefinition = origin;
          break;
        }
      }
      InkListItem key2;
      if (listDefinition != null && listDefinition.TryGetItemWithValue(val, out key2))
        list.Add(key2, val);
    }
    return (Value) new ListValue(list);
  }

  private List<Value> CoerceValuesToSingleType(List<Object> parametersIn)
  {
    ValueType newType = ValueType.Int;
    ListValue listValue1 = (ListValue) null;
    foreach (Value obj in parametersIn)
    {
      if (obj.valueType > newType)
        newType = obj.valueType;
      if (obj.valueType == ValueType.List)
        listValue1 = obj as ListValue;
    }
    List<Value> singleType = new List<Value>();
    if (newType == ValueType.List)
    {
      foreach (Value obj in parametersIn)
      {
        if (obj.valueType == ValueType.List)
        {
          singleType.Add(obj);
        }
        else
        {
          int num = obj.valueType == ValueType.Int ? (int) obj.valueObject : throw new StoryException($"Cannot mix Lists and {obj.valueType.ToString()} values in this operation");
          ListDefinition originOfMaxItem = listValue1.value.originOfMaxItem;
          InkListItem singleItem;
          ListValue listValue2 = originOfMaxItem.TryGetItemWithValue(num, out singleItem) ? new ListValue(singleItem, num) : throw new StoryException($"Could not find List item with the value {num.ToString()} in {originOfMaxItem.name}");
          singleType.Add((Value) listValue2);
        }
      }
    }
    else
    {
      foreach (Value obj1 in parametersIn)
      {
        Value obj2 = obj1.Cast(newType);
        singleType.Add(obj2);
      }
    }
    return singleType;
  }

  public NativeFunctionCall(string name)
  {
    NativeFunctionCall.GenerateNativeFunctionsIfNecessary();
    this.name = name;
  }

  public NativeFunctionCall() => NativeFunctionCall.GenerateNativeFunctionsIfNecessary();

  private NativeFunctionCall(string name, int numberOfParameters)
  {
    this._isPrototype = true;
    this.name = name;
    this.numberOfParameters = numberOfParameters;
  }

  private static object Identity<T>(T t) => (object) t;

  private static void GenerateNativeFunctionsIfNecessary()
  {
    if (NativeFunctionCall._nativeFunctions != null)
      return;
    NativeFunctionCall._nativeFunctions = new Dictionary<string, NativeFunctionCall>();
    NativeFunctionCall.AddIntBinaryOp("+", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x + y)));
    NativeFunctionCall.AddIntBinaryOp("-", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x - y)));
    NativeFunctionCall.AddIntBinaryOp("*", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x * y)));
    NativeFunctionCall.AddIntBinaryOp("/", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x / y)));
    NativeFunctionCall.AddIntBinaryOp("%", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x % y)));
    NativeFunctionCall.AddIntUnaryOp("_", (NativeFunctionCall.UnaryOp<int>) (x => (object) -x));
    NativeFunctionCall.AddIntBinaryOp("==", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x == y)));
    NativeFunctionCall.AddIntBinaryOp(">", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x > y)));
    NativeFunctionCall.AddIntBinaryOp("<", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x < y)));
    NativeFunctionCall.AddIntBinaryOp(">=", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x >= y)));
    NativeFunctionCall.AddIntBinaryOp("<=", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x <= y)));
    NativeFunctionCall.AddIntBinaryOp("!=", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (x != y)));
    NativeFunctionCall.AddIntUnaryOp("!", (NativeFunctionCall.UnaryOp<int>) (x => (object) (x == 0)));
    NativeFunctionCall.AddIntBinaryOp("&&", (NativeFunctionCall.BinaryOp<int>) ((x, y) => x == 0 ? (object) false : (y != 0 ? (object) true : (object) false)));
    NativeFunctionCall.AddIntBinaryOp("||", (NativeFunctionCall.BinaryOp<int>) ((x, y) => x != 0 ? (object) true : (y != 0 ? (object) true : (object) false)));
    NativeFunctionCall.AddIntBinaryOp("MAX", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) Math.Max(x, y)));
    NativeFunctionCall.AddIntBinaryOp("MIN", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) Math.Min(x, y)));
    NativeFunctionCall.AddIntBinaryOp("POW", (NativeFunctionCall.BinaryOp<int>) ((x, y) => (object) (float) Math.Pow((double) x, (double) y)));
    NativeFunctionCall.AddIntUnaryOp("FLOOR", new NativeFunctionCall.UnaryOp<int>(NativeFunctionCall.Identity<int>));
    NativeFunctionCall.AddIntUnaryOp("CEILING", new NativeFunctionCall.UnaryOp<int>(NativeFunctionCall.Identity<int>));
    NativeFunctionCall.AddIntUnaryOp("INT", new NativeFunctionCall.UnaryOp<int>(NativeFunctionCall.Identity<int>));
    NativeFunctionCall.AddIntUnaryOp("FLOAT", (NativeFunctionCall.UnaryOp<int>) (x => (object) (float) x));
    NativeFunctionCall.AddFloatBinaryOp("+", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) (x + y)));
    NativeFunctionCall.AddFloatBinaryOp("-", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) (x - y)));
    NativeFunctionCall.AddFloatBinaryOp("*", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) (x * y)));
    NativeFunctionCall.AddFloatBinaryOp("/", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) (x / y)));
    NativeFunctionCall.AddFloatBinaryOp("%", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) (x % y)));
    NativeFunctionCall.AddFloatUnaryOp("_", (NativeFunctionCall.UnaryOp<float>) (x => (object) -x));
    NativeFunctionCall.AddFloatBinaryOp("==", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) ((double) x == (double) y)));
    NativeFunctionCall.AddFloatBinaryOp(">", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) ((double) x > (double) y)));
    NativeFunctionCall.AddFloatBinaryOp("<", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) ((double) x < (double) y)));
    NativeFunctionCall.AddFloatBinaryOp(">=", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) ((double) x >= (double) y)));
    NativeFunctionCall.AddFloatBinaryOp("<=", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) ((double) x <= (double) y)));
    NativeFunctionCall.AddFloatBinaryOp("!=", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) ((double) x != (double) y)));
    NativeFunctionCall.AddFloatUnaryOp("!", (NativeFunctionCall.UnaryOp<float>) (x => (object) ((double) x == 0.0)));
    NativeFunctionCall.AddFloatBinaryOp("&&", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (double) x == 0.0 ? (object) false : ((double) y != 0.0 ? (object) true : (object) false)));
    NativeFunctionCall.AddFloatBinaryOp("||", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (double) x != 0.0 ? (object) true : ((double) y != 0.0 ? (object) true : (object) false)));
    NativeFunctionCall.AddFloatBinaryOp("MAX", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) Math.Max(x, y)));
    NativeFunctionCall.AddFloatBinaryOp("MIN", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) Math.Min(x, y)));
    NativeFunctionCall.AddFloatBinaryOp("POW", (NativeFunctionCall.BinaryOp<float>) ((x, y) => (object) (float) Math.Pow((double) x, (double) y)));
    NativeFunctionCall.AddFloatUnaryOp("FLOOR", (NativeFunctionCall.UnaryOp<float>) (x => (object) (float) Math.Floor((double) x)));
    NativeFunctionCall.AddFloatUnaryOp("CEILING", (NativeFunctionCall.UnaryOp<float>) (x => (object) (float) Math.Ceiling((double) x)));
    NativeFunctionCall.AddFloatUnaryOp("INT", (NativeFunctionCall.UnaryOp<float>) (x => (object) (int) x));
    NativeFunctionCall.AddFloatUnaryOp("FLOAT", new NativeFunctionCall.UnaryOp<float>(NativeFunctionCall.Identity<float>));
    NativeFunctionCall.AddStringBinaryOp("+", (NativeFunctionCall.BinaryOp<string>) ((x, y) => (object) (x + y)));
    NativeFunctionCall.AddStringBinaryOp("==", (NativeFunctionCall.BinaryOp<string>) ((x, y) => (object) x.Equals(y)));
    NativeFunctionCall.AddStringBinaryOp("!=", (NativeFunctionCall.BinaryOp<string>) ((x, y) => (object) !x.Equals(y)));
    NativeFunctionCall.AddStringBinaryOp("?", (NativeFunctionCall.BinaryOp<string>) ((x, y) => (object) x.Contains(y)));
    NativeFunctionCall.AddStringBinaryOp("!?", (NativeFunctionCall.BinaryOp<string>) ((x, y) => (object) !x.Contains(y)));
    NativeFunctionCall.AddListBinaryOp("+", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.Union(y)));
    NativeFunctionCall.AddListBinaryOp("-", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.Without(y)));
    NativeFunctionCall.AddListBinaryOp("?", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.Contains(y)));
    NativeFunctionCall.AddListBinaryOp("!?", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) !x.Contains(y)));
    NativeFunctionCall.AddListBinaryOp("^", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.Intersect(y)));
    NativeFunctionCall.AddListBinaryOp("==", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.Equals((object) y)));
    NativeFunctionCall.AddListBinaryOp(">", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.GreaterThan(y)));
    NativeFunctionCall.AddListBinaryOp("<", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.LessThan(y)));
    NativeFunctionCall.AddListBinaryOp(">=", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.GreaterThanOrEquals(y)));
    NativeFunctionCall.AddListBinaryOp("<=", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) x.LessThanOrEquals(y)));
    NativeFunctionCall.AddListBinaryOp("!=", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => (object) !x.Equals((object) y)));
    NativeFunctionCall.AddListBinaryOp("&&", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => x.Count <= 0 ? (object) false : (y.Count > 0 ? (object) true : (object) false)));
    NativeFunctionCall.AddListBinaryOp("||", (NativeFunctionCall.BinaryOp<InkList>) ((x, y) => x.Count > 0 ? (object) true : (y.Count > 0 ? (object) true : (object) false)));
    NativeFunctionCall.AddListUnaryOp("!", (NativeFunctionCall.UnaryOp<InkList>) (x => x.Count == 0 ? (object) 1 : (object) 0));
    NativeFunctionCall.AddListUnaryOp("LIST_INVERT", (NativeFunctionCall.UnaryOp<InkList>) (x => (object) x.inverse));
    NativeFunctionCall.AddListUnaryOp("LIST_ALL", (NativeFunctionCall.UnaryOp<InkList>) (x => (object) x.all));
    NativeFunctionCall.AddListUnaryOp("LIST_MIN", (NativeFunctionCall.UnaryOp<InkList>) (x => (object) x.MinAsList()));
    NativeFunctionCall.AddListUnaryOp("LIST_MAX", (NativeFunctionCall.UnaryOp<InkList>) (x => (object) x.MaxAsList()));
    NativeFunctionCall.AddListUnaryOp("LIST_COUNT", (NativeFunctionCall.UnaryOp<InkList>) (x => (object) x.Count));
    NativeFunctionCall.AddListUnaryOp("LIST_VALUE", (NativeFunctionCall.UnaryOp<InkList>) (x => (object) x.maxItem.Value));
    NativeFunctionCall.BinaryOp<Path> op1 = (NativeFunctionCall.BinaryOp<Path>) ((d1, d2) => (object) d1.Equals(d2));
    NativeFunctionCall.BinaryOp<Path> op2 = (NativeFunctionCall.BinaryOp<Path>) ((d1, d2) => (object) !d1.Equals(d2));
    NativeFunctionCall.AddOpToNativeFunc("==", 2, ValueType.DivertTarget, (object) op1);
    NativeFunctionCall.AddOpToNativeFunc("!=", 2, ValueType.DivertTarget, (object) op2);
  }

  private void AddOpFuncForType(ValueType valType, object op)
  {
    if (this._operationFuncs == null)
      this._operationFuncs = new Dictionary<ValueType, object>();
    this._operationFuncs[valType] = op;
  }

  private static void AddOpToNativeFunc(string name, int args, ValueType valType, object op)
  {
    NativeFunctionCall nativeFunctionCall = (NativeFunctionCall) null;
    if (!NativeFunctionCall._nativeFunctions.TryGetValue(name, out nativeFunctionCall))
    {
      nativeFunctionCall = new NativeFunctionCall(name, args);
      NativeFunctionCall._nativeFunctions[name] = nativeFunctionCall;
    }
    nativeFunctionCall.AddOpFuncForType(valType, op);
  }

  private static void AddIntBinaryOp(string name, NativeFunctionCall.BinaryOp<int> op)
  {
    NativeFunctionCall.AddOpToNativeFunc(name, 2, ValueType.Int, (object) op);
  }

  private static void AddIntUnaryOp(string name, NativeFunctionCall.UnaryOp<int> op)
  {
    NativeFunctionCall.AddOpToNativeFunc(name, 1, ValueType.Int, (object) op);
  }

  private static void AddFloatBinaryOp(string name, NativeFunctionCall.BinaryOp<float> op)
  {
    NativeFunctionCall.AddOpToNativeFunc(name, 2, ValueType.Float, (object) op);
  }

  private static void AddStringBinaryOp(string name, NativeFunctionCall.BinaryOp<string> op)
  {
    NativeFunctionCall.AddOpToNativeFunc(name, 2, ValueType.String, (object) op);
  }

  private static void AddListBinaryOp(string name, NativeFunctionCall.BinaryOp<InkList> op)
  {
    NativeFunctionCall.AddOpToNativeFunc(name, 2, ValueType.List, (object) op);
  }

  private static void AddListUnaryOp(string name, NativeFunctionCall.UnaryOp<InkList> op)
  {
    NativeFunctionCall.AddOpToNativeFunc(name, 1, ValueType.List, (object) op);
  }

  private static void AddFloatUnaryOp(string name, NativeFunctionCall.UnaryOp<float> op)
  {
    NativeFunctionCall.AddOpToNativeFunc(name, 1, ValueType.Float, (object) op);
  }

  public override string ToString() => $"Native '{this.name}'";

  private delegate object BinaryOp<T>(T left, T right);

  private delegate object UnaryOp<T>(T val);
}
