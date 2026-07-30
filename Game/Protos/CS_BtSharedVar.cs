// Decompiled with JetBrains decompiler
// Type: Protos.CS_BtSharedVar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_BtSharedVar : 
  IMessage<CS_BtSharedVar>,
  IMessage,
  IEquatable<CS_BtSharedVar>,
  IDeepCloneable<CS_BtSharedVar>
{
  private static readonly MessageParser<CS_BtSharedVar> _parser = new MessageParser<CS_BtSharedVar>((Func<CS_BtSharedVar>) (() => new CS_BtSharedVar()));
  private UnknownFieldSet _unknownFields;
  public const int VarFieldNumber = 1;
  private BtSharedVar var_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_BtSharedVar> Parser => CS_BtSharedVar._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[23];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_BtSharedVar.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_BtSharedVar()
  {
  }

  [DebuggerNonUserCode]
  public CS_BtSharedVar(CS_BtSharedVar other)
    : this()
  {
    this.var_ = other.var_ != null ? other.var_.Clone() : (BtSharedVar) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_BtSharedVar Clone() => new CS_BtSharedVar(this);

  [DebuggerNonUserCode]
  public BtSharedVar Var
  {
    get => this.var_;
    set => this.var_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_BtSharedVar);

  [DebuggerNonUserCode]
  public bool Equals(CS_BtSharedVar other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Var, (object) other.Var) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.var_ != null)
      hashCode ^= this.Var.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.var_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Var);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.var_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Var);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_BtSharedVar other)
  {
    if (other == null)
      return;
    if (other.var_ != null)
    {
      if (this.var_ == null)
        this.Var = new BtSharedVar();
      this.Var.MergeFrom(other.Var);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.var_ == null)
          this.Var = new BtSharedVar();
        input.ReadMessage((IMessage) this.Var);
      }
    }
  }
}
