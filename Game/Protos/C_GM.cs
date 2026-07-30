// Decompiled with JetBrains decompiler
// Type: Protos.C_GM
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class C_GM : IMessage<C_GM>, IMessage, IEquatable<C_GM>, IDeepCloneable<C_GM>
{
  private static readonly MessageParser<C_GM> _parser = new MessageParser<C_GM>((Func<C_GM>) (() => new C_GM()));
  private UnknownFieldSet _unknownFields;
  public const int CmdFieldNumber = 1;
  private string cmd_ = "";
  public const int ParamFieldNumber = 2;
  private string param_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<C_GM> Parser => C_GM._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[29];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_GM.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_GM()
  {
  }

  [DebuggerNonUserCode]
  public C_GM(C_GM other)
    : this()
  {
    this.cmd_ = other.cmd_;
    this.param_ = other.param_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_GM Clone() => new C_GM(this);

  [DebuggerNonUserCode]
  public string Cmd
  {
    get => this.cmd_;
    set => this.cmd_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Param
  {
    get => this.param_;
    set => this.param_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_GM);

  [DebuggerNonUserCode]
  public bool Equals(C_GM other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Cmd != other.Cmd) && !(this.Param != other.Param) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Cmd.Length != 0)
      hashCode ^= this.Cmd.GetHashCode();
    if (this.Param.Length != 0)
      hashCode ^= this.Param.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Cmd.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Cmd);
    }
    if (this.Param.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Param);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Cmd.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Cmd);
    if (this.Param.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Param);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_GM other)
  {
    if (other == null)
      return;
    if (other.Cmd.Length != 0)
      this.Cmd = other.Cmd;
    if (other.Param.Length != 0)
      this.Param = other.Param;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.Cmd = input.ReadString();
          continue;
        case 18:
          this.Param = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
