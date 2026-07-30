// Decompiled with JetBrains decompiler
// Type: XLua.LuaEnv
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using XLua.TemplateEngine;
using XLuaBase;

#nullable disable
namespace XLua;

public class LuaEnv : IDisposable
{
  public const string CSHARP_NAMESPACE = "xlua_csharp_namespace";
  public const string MAIN_SHREAD = "xlua_main_thread";
  internal IntPtr rawL;
  private LuaTable _G;
  internal ObjectTranslator translator;
  internal int errorFuncRef = -1;
  private const int LIB_VERSION_EXPECT = 105;
  private static List<Action<LuaEnv, ObjectTranslator>> initers;
  private int last_check_point;
  private int max_check_per_tick = 40;
  private Func<object, bool> object_valid_checker = new Func<object, bool>(LuaEnv.ObjectValidCheck);
  private bool disposed;
  private Queue<LuaEnv.GCAction> refQueue = new Queue<LuaEnv.GCAction>();
  private string init_xlua = "\r\n            local metatable = {}\r\n            local rawget = rawget\r\n            local setmetatable = setmetatable\r\n            local import_type = xlua.import_type\r\n            local import_generic_type = xlua.import_generic_type\r\n            local load_assembly = xlua.load_assembly\r\n\r\n            function metatable:__index(key)\r\n                local fqn = rawget(self,'.fqn')\r\n                fqn = ((fqn and fqn .. '.') or '') .. key\r\n\r\n                local obj = import_type(fqn)\r\n\r\n                if obj == nil then\r\n                    -- It might be an assembly, so we load it too.\r\n                    obj = { ['.fqn'] = fqn }\r\n                    setmetatable(obj, metatable)\r\n                elseif obj == true then\r\n                    return rawget(self, key)\r\n                end\r\n\r\n                -- Cache this lookup\r\n                rawset(self, key, obj)\r\n                return obj\r\n            end\r\n\r\n            function metatable:__newindex()\r\n                error('No such type: ' .. rawget(self,'.fqn'), 2)\r\n            end\r\n\r\n            -- A non-type has been called; e.g. foo = System.Foo()\r\n            function metatable:__call(...)\r\n                local n = select('#', ...)\r\n                local fqn = rawget(self,'.fqn')\r\n                if n > 0 then\r\n                    local gt = import_generic_type(fqn, ...)\r\n                    if gt then\r\n                        return rawget(CS, gt)\r\n                    end\r\n                end\r\n                error('No such type: ' .. fqn, 2)\r\n            end\r\n\r\n            CS = CS or {}\r\n            setmetatable(CS, metatable)\r\n\r\n            typeof = function(t) return t.UnderlyingSystemType end\r\n            cast = xlua.cast\r\n            if not setfenv or not getfenv then\r\n                local function getfunction(level)\r\n                    local info = debug.getinfo(level + 1, 'f')\r\n                    return info and info.func\r\n                end\r\n\r\n                function setfenv(fn, env)\r\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\r\n                  local i = 1\r\n                  while true do\r\n                    local name = debug.getupvalue(fn, i)\r\n                    if name == '_ENV' then\r\n                      debug.upvaluejoin(fn, i, (function()\r\n                        return env\r\n                      end), 1)\r\n                      break\r\n                    elseif not name then\r\n                      break\r\n                    end\r\n\r\n                    i = i + 1\r\n                  end\r\n\r\n                  return fn\r\n                end\r\n\r\n                function getfenv(fn)\r\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\r\n                  local i = 1\r\n                  while true do\r\n                    local name, val = debug.getupvalue(fn, i)\r\n                    if name == '_ENV' then\r\n                      return val\r\n                    elseif not name then\r\n                      break\r\n                    end\r\n                    i = i + 1\r\n                  end\r\n                end\r\n            end\r\n\r\n            xlua.hotfix = function(cs, field, func)\r\n                if func == nil then func = false end\r\n                local tbl = (type(field) == 'table') and field or {[field] = func}\r\n                for k, v in pairs(tbl) do\r\n                    local cflag = ''\r\n                    if k == '.ctor' then\r\n                        cflag = '_c'\r\n                        k = 'ctor'\r\n                    end\r\n                    local f = type(v) == 'function' and v or nil\r\n                    xlua.access(cs, cflag .. '__Hotfix0_'..k, f) -- at least one\r\n                    pcall(function()\r\n                        for i = 1, 99 do\r\n                            xlua.access(cs, cflag .. '__Hotfix'..i..'_'..k, f)\r\n                        end\r\n                    end)\r\n                end\r\n                xlua.private_accessible(cs)\r\n            end\r\n            xlua.getmetatable = function(cs)\r\n                return xlua.metatable_operation(cs)\r\n            end\r\n            xlua.setmetatable = function(cs, mt)\r\n                return xlua.metatable_operation(cs, mt)\r\n            end\r\n            xlua.setclass = function(parent, name, impl)\r\n                impl.UnderlyingSystemType = parent[name].UnderlyingSystemType\r\n                rawset(parent, name, impl)\r\n            end\r\n\r\n            local base_mt = {\r\n                __index = function(t, k)\r\n                    local csobj = t['__csobj']\r\n                    local func = csobj['<>xLuaBaseProxy_'..k]\r\n                    return function(_, ...)\r\n                         return func(csobj, ...)\r\n                    end\r\n                end\r\n            }\r\n            base = function(csobj)\r\n                return setmetatable({__csobj = csobj}, base_mt)\r\n            end\r\n            ";
  internal List<LuaEnv.CustomLoader> customLoaders = new List<LuaEnv.CustomLoader>();
  internal Dictionary<string, lua_CSFunction> buildin_initer = new Dictionary<string, lua_CSFunction>();

  internal IntPtr L
  {
    get
    {
      return !(this.rawL == IntPtr.Zero) ? this.rawL : throw new InvalidOperationException("this lua env had disposed!");
    }
  }

  public LuaEnv()
  {
    if (XLua.LuaDLL.Lua.xlua_get_lib_version() != 105)
      throw new InvalidProgramException($"wrong lib version expect:{105.ToString()} but got:{XLua.LuaDLL.Lua.xlua_get_lib_version().ToString()}");
    LuaIndexes.LUA_REGISTRYINDEX = XLua.LuaDLL.Lua.xlua_get_registry_index();
    this.rawL = XLua.LuaDLL.Lua.luaL_newstate();
    XLua.LuaDLL.Lua.luaopen_xlua(this.rawL);
    XLua.LuaDLL.Lua.luaopen_i64lib(this.rawL);
    this.translator = new ObjectTranslator(this, this.rawL);
    this.translator.createFunctionMetatable(this.rawL);
    this.translator.OpenLib(this.rawL);
    ObjectTranslatorPool.Instance.Add(this.rawL, this.translator);
    XLua.LuaDLL.Lua.lua_atpanic(this.rawL, new lua_CSFunction(StaticLuaCallbacks.Panic));
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(this.rawL, new lua_CSFunction(StaticLuaCallbacks.Print));
    if (XLua.LuaDLL.Lua.xlua_setglobal(this.rawL, "print") != 0)
      throw new Exception("call xlua_setglobal fail!");
    LuaTemplate.OpenLib(this.rawL);
    this.AddSearcher(new lua_CSFunction(StaticLuaCallbacks.LoadBuiltinLib), 2);
    this.AddSearcher(new lua_CSFunction(StaticLuaCallbacks.LoadFromCustomLoaders), 3);
    this.AddSearcher(new lua_CSFunction(StaticLuaCallbacks.LoadFromResource), 4);
    this.AddSearcher(new lua_CSFunction(StaticLuaCallbacks.LoadFromStreamingAssetsPath), -1);
    this.DoString(this.init_xlua, "Init");
    this.init_xlua = (string) null;
    this.AddBuildin("socket.core", new lua_CSFunction(StaticLuaCallbacks.LoadSocketCore));
    this.AddBuildin("socket", new lua_CSFunction(StaticLuaCallbacks.LoadSocketCore));
    this.AddBuildin("CS", new lua_CSFunction(StaticLuaCallbacks.LoadCS));
    XLua.LuaDLL.Lua.lua_newtable(this.rawL);
    XLua.LuaDLL.Lua.xlua_pushasciistring(this.rawL, "__index");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(this.rawL, new lua_CSFunction(StaticLuaCallbacks.MetaFuncIndex));
    XLua.LuaDLL.Lua.lua_rawset(this.rawL, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(this.rawL, "LuaIndexs");
    XLua.LuaDLL.Lua.lua_newtable(this.rawL);
    XLua.LuaDLL.Lua.lua_pushvalue(this.rawL, -3);
    XLua.LuaDLL.Lua.lua_setmetatable(this.rawL, -2);
    XLua.LuaDLL.Lua.lua_rawset(this.rawL, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.xlua_pushasciistring(this.rawL, "LuaNewIndexs");
    XLua.LuaDLL.Lua.lua_newtable(this.rawL);
    XLua.LuaDLL.Lua.lua_pushvalue(this.rawL, -3);
    XLua.LuaDLL.Lua.lua_setmetatable(this.rawL, -2);
    XLua.LuaDLL.Lua.lua_rawset(this.rawL, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.xlua_pushasciistring(this.rawL, "LuaClassIndexs");
    XLua.LuaDLL.Lua.lua_newtable(this.rawL);
    XLua.LuaDLL.Lua.lua_pushvalue(this.rawL, -3);
    XLua.LuaDLL.Lua.lua_setmetatable(this.rawL, -2);
    XLua.LuaDLL.Lua.lua_rawset(this.rawL, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.xlua_pushasciistring(this.rawL, "LuaClassNewIndexs");
    XLua.LuaDLL.Lua.lua_newtable(this.rawL);
    XLua.LuaDLL.Lua.lua_pushvalue(this.rawL, -3);
    XLua.LuaDLL.Lua.lua_setmetatable(this.rawL, -2);
    XLua.LuaDLL.Lua.lua_rawset(this.rawL, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.lua_pop(this.rawL, 1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(this.rawL, "xlua_main_thread");
    XLua.LuaDLL.Lua.lua_pushthread(this.rawL);
    XLua.LuaDLL.Lua.lua_rawset(this.rawL, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.xlua_pushasciistring(this.rawL, "xlua_csharp_namespace");
    if (XLua.LuaDLL.Lua.xlua_getglobal(this.rawL, "CS") != 0)
      throw new Exception("get CS fail!");
    XLua.LuaDLL.Lua.lua_rawset(this.rawL, LuaIndexes.LUA_REGISTRYINDEX);
    this.translator.Alias(typeof (System.Type), "System.MonoType");
    if (XLua.LuaDLL.Lua.xlua_getglobal(this.rawL, nameof (_G)) != 0)
      throw new Exception("get _G fail!");
    this.translator.Get<LuaTable>(this.rawL, -1, out this._G);
    XLua.LuaDLL.Lua.lua_pop(this.rawL, 1);
    this.errorFuncRef = XLua.LuaDLL.Lua.get_error_func_ref(this.rawL);
    if (LuaEnv.initers != null)
    {
      for (int index = 0; index < LuaEnv.initers.Count; ++index)
        LuaEnv.initers[index](this, this.translator);
    }
    this.translator.CreateArrayMetatable(this.rawL);
    this.translator.CreateDelegateMetatable(this.rawL);
    this.translator.CreateEnumerablePairs(this.rawL);
  }

  public static void AddIniter(Action<LuaEnv, ObjectTranslator> initer)
  {
    if (LuaEnv.initers == null)
      LuaEnv.initers = new List<Action<LuaEnv, ObjectTranslator>>();
    LuaEnv.initers.Add(initer);
  }

  public LuaTable Global => this._G;

  public T LoadString<T>(byte[] chunk, string chunkName = "chunk", LuaTable env = null)
  {
    if (typeof (T) != typeof (LuaFunction) && !typeof (T).IsSubclassOf(typeof (Delegate)))
      throw new InvalidOperationException(typeof (T).Name + " is not a delegate type nor LuaFunction");
    IntPtr l = this.L;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    if (XLua.LuaDLL.Lua.xluaL_loadbuffer(l, chunk, chunk.Length, chunkName) != 0)
      this.ThrowExceptionFromError(num);
    if (env != null)
    {
      env.push(l);
      XLua.LuaDLL.Lua.lua_setfenv(l, -2);
    }
    T obj = (T) this.translator.GetObject(l, -1, typeof (T));
    XLua.LuaDLL.Lua.lua_settop(l, num);
    return obj;
  }

  public T LoadString<T>(string chunk, string chunkName = "chunk", LuaTable env = null)
  {
    return this.LoadString<T>(Encoding.UTF8.GetBytes(chunk), chunkName, env);
  }

  public LuaFunction LoadString(string chunk, string chunkName = "chunk", LuaTable env = null)
  {
    return this.LoadString<LuaFunction>(chunk, chunkName, env);
  }

  public object[] DoString(byte[] chunk, string chunkName = "chunk", LuaTable env = null)
  {
    IntPtr l = this.L;
    int oldTop = XLua.LuaDLL.Lua.lua_gettop(l);
    int num = XLua.LuaDLL.Lua.load_error_func(l, this.errorFuncRef);
    if (XLua.LuaDLL.Lua.xluaL_loadbuffer(l, chunk, chunk.Length, chunkName) == 0)
    {
      if (env != null)
      {
        env.push(l);
        XLua.LuaDLL.Lua.lua_setfenv(l, -2);
      }
      if (XLua.LuaDLL.Lua.lua_pcall(l, 0, -1, num) == 0)
      {
        XLua.LuaDLL.Lua.lua_remove(l, num);
        return this.translator.popValues(l, oldTop);
      }
      this.ThrowExceptionFromError(oldTop);
    }
    else
      this.ThrowExceptionFromError(oldTop);
    return (object[]) null;
  }

  public object[] DoString(string chunk, string chunkName = "chunk", LuaTable env = null)
  {
    return this.DoString(Encoding.UTF8.GetBytes(chunk), chunkName, env);
  }

  private void AddSearcher(lua_CSFunction searcher, int index)
  {
    IntPtr l = this.L;
    XLua.LuaDLL.Lua.xlua_getloaders(l);
    uint num = XLua.LuaDLL.Lua.lua_istable(l, -1) ? XLua.LuaDLL.Lua.xlua_objlen(l, -1) : throw new Exception("Can not set searcher!");
    index = index < 0 ? (int) ((long) num + (long) index + 2L) : index;
    for (int index1 = (int) num + 1; index1 > index; --index1)
    {
      XLua.LuaDLL.Lua.xlua_rawgeti(l, -1, (long) (index1 - 1));
      XLua.LuaDLL.Lua.xlua_rawseti(l, -2, (long) index1);
    }
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(l, searcher);
    XLua.LuaDLL.Lua.xlua_rawseti(l, -2, (long) index);
    XLua.LuaDLL.Lua.lua_pop(l, 1);
  }

  public void Alias(System.Type type, string alias) => this.translator.Alias(type, alias);

  private static bool ObjectValidCheck(object obj)
  {
    return (object) (obj as UnityEngine.Object) == null || obj as UnityEngine.Object != (UnityEngine.Object) null;
  }

  public void Tick()
  {
    IntPtr l = this.L;
    lock (this.refQueue)
    {
      while (this.refQueue.Count > 0)
      {
        LuaEnv.GCAction gcAction = this.refQueue.Dequeue();
        this.translator.ReleaseLuaBase(l, gcAction.Reference, gcAction.IsDelegate);
      }
    }
    this.last_check_point = this.translator.objects.Check(this.last_check_point, this.max_check_per_tick, this.object_valid_checker, this.translator.reverseMap);
  }

  public void GC() => this.Tick();

  public LuaTable NewTable()
  {
    IntPtr l = this.L;
    int stackPos = XLua.LuaDLL.Lua.lua_gettop(l);
    XLua.LuaDLL.Lua.lua_newtable(l);
    LuaTable luaTable = (LuaTable) this.translator.GetObject(l, -1, typeof (LuaTable));
    XLua.LuaDLL.Lua.lua_settop(l, stackPos);
    return luaTable;
  }

  public void Dispose()
  {
    this.FullGc();
    System.GC.Collect();
    System.GC.WaitForPendingFinalizers();
    this.Dispose(true);
    System.GC.Collect();
    System.GC.WaitForPendingFinalizers();
  }

  public virtual void Dispose(bool dispose)
  {
    if (this.disposed)
      return;
    this.Tick();
    if (!this.translator.AllDelegateBridgeReleased())
      throw new InvalidOperationException("try to dispose a LuaEnv with C# callback!");
    ObjectTranslatorPool.Instance.Remove(this.L);
    XLua.LuaDLL.Lua.lua_close(this.L);
    this.translator = (ObjectTranslator) null;
    this.rawL = IntPtr.Zero;
    this.disposed = true;
  }

  public void ThrowExceptionFromError(int oldTop)
  {
    object obj = this.translator.GetObject(this.L, -1);
    XLua.LuaDLL.Lua.lua_settop(this.L, oldTop);
    if (obj is Exception exception)
      throw exception;
    if (obj == null)
      obj = (object) "Unknown Lua Error";
    Debug.LogError((object) obj.ToString());
  }

  internal void equeueGCAction(LuaEnv.GCAction action)
  {
    lock (this.refQueue)
      this.refQueue.Enqueue(action);
  }

  public void AddLoader(LuaEnv.CustomLoader loader) => this.customLoaders.Add(loader);

  public void AddBuildin(string name, lua_CSFunction initer)
  {
    if (!Utils.IsStaticPInvokeCSFunction(initer))
      throw new Exception("initer must be static and has MonoPInvokeCallback Attribute!");
    this.buildin_initer.Add(name, initer);
  }

  public int GcPause
  {
    get
    {
      int data = XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSETPAUSE, 200);
      XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSETPAUSE, data);
      return data;
    }
    set => XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSETPAUSE, value);
  }

  public int GcStepmul
  {
    get
    {
      int data = XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSETSTEPMUL, 200);
      XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSETSTEPMUL, data);
      return data;
    }
    set => XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSETSTEPMUL, value);
  }

  public void FullGc() => XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCCOLLECT, 0);

  public void StopGc() => XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSTOP, 0);

  public void RestartGc() => XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCRESTART, 0);

  public bool GcStep(int data) => XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCSTEP, data) != 0;

  public int Memroy => XLua.LuaDLL.Lua.lua_gc(this.L, LuaGCOptions.LUA_GCCOUNT, 0);

  internal struct GCAction
  {
    public int Reference;
    public bool IsDelegate;
  }

  public delegate byte[] CustomLoader(ref string filepath);
}
