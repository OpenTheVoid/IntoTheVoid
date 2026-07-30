// Decompiled with JetBrains decompiler
// Type: Protos.Generic10ArgsLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class Generic10ArgsLog : 
  IMessage<Generic10ArgsLog>,
  IMessage,
  IEquatable<Generic10ArgsLog>,
  IDeepCloneable<Generic10ArgsLog>
{
  private static readonly MessageParser<Generic10ArgsLog> _parser = new MessageParser<Generic10ArgsLog>((Func<Generic10ArgsLog>) (() => new Generic10ArgsLog()));
  private UnknownFieldSet _unknownFields;
  public const int DataTypeFieldNumber = 1;
  private int dataType_;
  public const int Arg1FieldNumber = 2;
  private string arg1_ = "";
  public const int Arg2FieldNumber = 3;
  private string arg2_ = "";
  public const int Arg3FieldNumber = 4;
  private string arg3_ = "";
  public const int Arg4FieldNumber = 5;
  private string arg4_ = "";
  public const int Arg5FieldNumber = 6;
  private string arg5_ = "";
  public const int Arg6FieldNumber = 7;
  private string arg6_ = "";
  public const int Arg7FieldNumber = 8;
  private string arg7_ = "";
  public const int Arg8FieldNumber = 9;
  private string arg8_ = "";
  public const int Arg9FieldNumber = 10;
  private string arg9_ = "";
  public const int Arg10FieldNumber = 11;
  private string arg10_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<Generic10ArgsLog> Parser => Generic10ArgsLog._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => LogReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => Generic10ArgsLog.Descriptor;
  }

  [DebuggerNonUserCode]
  public Generic10ArgsLog()
  {
  }

  [DebuggerNonUserCode]
  public Generic10ArgsLog(Generic10ArgsLog other)
    : this()
  {
    this.dataType_ = other.dataType_;
    this.arg1_ = other.arg1_;
    this.arg2_ = other.arg2_;
    this.arg3_ = other.arg3_;
    this.arg4_ = other.arg4_;
    this.arg5_ = other.arg5_;
    this.arg6_ = other.arg6_;
    this.arg7_ = other.arg7_;
    this.arg8_ = other.arg8_;
    this.arg9_ = other.arg9_;
    this.arg10_ = other.arg10_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public Generic10ArgsLog Clone() => new Generic10ArgsLog(this);

  [DebuggerNonUserCode]
  public int DataType
  {
    get => this.dataType_;
    set => this.dataType_ = value;
  }

  [DebuggerNonUserCode]
  public string Arg1
  {
    get => this.arg1_;
    set => this.arg1_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg2
  {
    get => this.arg2_;
    set => this.arg2_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg3
  {
    get => this.arg3_;
    set => this.arg3_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg4
  {
    get => this.arg4_;
    set => this.arg4_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg5
  {
    get => this.arg5_;
    set => this.arg5_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg6
  {
    get => this.arg6_;
    set => this.arg6_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg7
  {
    get => this.arg7_;
    set => this.arg7_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg8
  {
    get => this.arg8_;
    set => this.arg8_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg9
  {
    get => this.arg9_;
    set => this.arg9_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Arg10
  {
    get => this.arg10_;
    set => this.arg10_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as Generic10ArgsLog);

  [DebuggerNonUserCode]
  public bool Equals(Generic10ArgsLog other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.DataType == other.DataType && !(this.Arg1 != other.Arg1) && !(this.Arg2 != other.Arg2) && !(this.Arg3 != other.Arg3) && !(this.Arg4 != other.Arg4) && !(this.Arg5 != other.Arg5) && !(this.Arg6 != other.Arg6) && !(this.Arg7 != other.Arg7) && !(this.Arg8 != other.Arg8) && !(this.Arg9 != other.Arg9) && !(this.Arg10 != other.Arg10) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.DataType != 0)
      hashCode ^= this.DataType.GetHashCode();
    if (this.Arg1.Length != 0)
      hashCode ^= this.Arg1.GetHashCode();
    if (this.Arg2.Length != 0)
      hashCode ^= this.Arg2.GetHashCode();
    if (this.Arg3.Length != 0)
      hashCode ^= this.Arg3.GetHashCode();
    if (this.Arg4.Length != 0)
      hashCode ^= this.Arg4.GetHashCode();
    if (this.Arg5.Length != 0)
      hashCode ^= this.Arg5.GetHashCode();
    if (this.Arg6.Length != 0)
      hashCode ^= this.Arg6.GetHashCode();
    if (this.Arg7.Length != 0)
      hashCode ^= this.Arg7.GetHashCode();
    if (this.Arg8.Length != 0)
      hashCode ^= this.Arg8.GetHashCode();
    if (this.Arg9.Length != 0)
      hashCode ^= this.Arg9.GetHashCode();
    if (this.Arg10.Length != 0)
      hashCode ^= this.Arg10.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.DataType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.DataType);
    }
    if (this.Arg1.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Arg1);
    }
    if (this.Arg2.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Arg2);
    }
    if (this.Arg3.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Arg3);
    }
    if (this.Arg4.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.Arg4);
    }
    if (this.Arg5.Length != 0)
    {
      output.WriteRawTag((byte) 50);
      output.WriteString(this.Arg5);
    }
    if (this.Arg6.Length != 0)
    {
      output.WriteRawTag((byte) 58);
      output.WriteString(this.Arg6);
    }
    if (this.Arg7.Length != 0)
    {
      output.WriteRawTag((byte) 66);
      output.WriteString(this.Arg7);
    }
    if (this.Arg8.Length != 0)
    {
      output.WriteRawTag((byte) 74);
      output.WriteString(this.Arg8);
    }
    if (this.Arg9.Length != 0)
    {
      output.WriteRawTag((byte) 82);
      output.WriteString(this.Arg9);
    }
    if (this.Arg10.Length != 0)
    {
      output.WriteRawTag((byte) 90);
      output.WriteString(this.Arg10);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.DataType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.DataType);
    if (this.Arg1.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg1);
    if (this.Arg2.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg2);
    if (this.Arg3.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg3);
    if (this.Arg4.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg4);
    if (this.Arg5.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg5);
    if (this.Arg6.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg6);
    if (this.Arg7.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg7);
    if (this.Arg8.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg8);
    if (this.Arg9.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg9);
    if (this.Arg10.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Arg10);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(Generic10ArgsLog other)
  {
    if (other == null)
      return;
    if (other.DataType != 0)
      this.DataType = other.DataType;
    if (other.Arg1.Length != 0)
      this.Arg1 = other.Arg1;
    if (other.Arg2.Length != 0)
      this.Arg2 = other.Arg2;
    if (other.Arg3.Length != 0)
      this.Arg3 = other.Arg3;
    if (other.Arg4.Length != 0)
      this.Arg4 = other.Arg4;
    if (other.Arg5.Length != 0)
      this.Arg5 = other.Arg5;
    if (other.Arg6.Length != 0)
      this.Arg6 = other.Arg6;
    if (other.Arg7.Length != 0)
      this.Arg7 = other.Arg7;
    if (other.Arg8.Length != 0)
      this.Arg8 = other.Arg8;
    if (other.Arg9.Length != 0)
      this.Arg9 = other.Arg9;
    if (other.Arg10.Length != 0)
      this.Arg10 = other.Arg10;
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
          this.DataType = input.ReadInt32();
          continue;
        case 18:
          this.Arg1 = input.ReadString();
          continue;
        case 26:
          this.Arg2 = input.ReadString();
          continue;
        case 34:
          this.Arg3 = input.ReadString();
          continue;
        case 42:
          this.Arg4 = input.ReadString();
          continue;
        case 50:
          this.Arg5 = input.ReadString();
          continue;
        case 58:
          this.Arg6 = input.ReadString();
          continue;
        case 66:
          this.Arg7 = input.ReadString();
          continue;
        case 74:
          this.Arg8 = input.ReadString();
          continue;
        case 82:
          this.Arg9 = input.ReadString();
          continue;
        case 90:
          this.Arg10 = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
