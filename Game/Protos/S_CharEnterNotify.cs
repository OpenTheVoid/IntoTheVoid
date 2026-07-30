// Decompiled with JetBrains decompiler
// Type: Protos.S_CharEnterNotify
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_CharEnterNotify : 
  IMessage<S_CharEnterNotify>,
  IMessage,
  IEquatable<S_CharEnterNotify>,
  IDeepCloneable<S_CharEnterNotify>
{
  private static readonly MessageParser<S_CharEnterNotify> _parser = new MessageParser<S_CharEnterNotify>((Func<S_CharEnterNotify>) (() => new S_CharEnterNotify()));
  private UnknownFieldSet _unknownFields;
  public const int CharNetIdFieldNumber = 1;
  private int charNetId_;
  public const int ObjNetIdFieldNumber = 2;
  private int objNetId_;

  [DebuggerNonUserCode]
  public static MessageParser<S_CharEnterNotify> Parser => S_CharEnterNotify._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[48 /*0x30*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_CharEnterNotify.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_CharEnterNotify()
  {
  }

  [DebuggerNonUserCode]
  public S_CharEnterNotify(S_CharEnterNotify other)
    : this()
  {
    this.charNetId_ = other.charNetId_;
    this.objNetId_ = other.objNetId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_CharEnterNotify Clone() => new S_CharEnterNotify(this);

  [DebuggerNonUserCode]
  public int CharNetId
  {
    get => this.charNetId_;
    set => this.charNetId_ = value;
  }

  [DebuggerNonUserCode]
  public int ObjNetId
  {
    get => this.objNetId_;
    set => this.objNetId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_CharEnterNotify);

  [DebuggerNonUserCode]
  public bool Equals(S_CharEnterNotify other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CharNetId == other.CharNetId && this.ObjNetId == other.ObjNetId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CharNetId != 0)
    {
      int num2 = hashCode1;
      num1 = this.CharNetId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ObjNetId != 0)
    {
      int num3 = hashCode1;
      num1 = this.ObjNetId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CharNetId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CharNetId);
    }
    if (this.ObjNetId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ObjNetId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CharNetId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CharNetId);
    if (this.ObjNetId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ObjNetId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_CharEnterNotify other)
  {
    if (other == null)
      return;
    if (other.CharNetId != 0)
      this.CharNetId = other.CharNetId;
    if (other.ObjNetId != 0)
      this.ObjNetId = other.ObjNetId;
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
        case 8:
          this.CharNetId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ObjNetId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
