// Decompiled with JetBrains decompiler
// Type: Protos.BtSharedVar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BtSharedVar : 
  IMessage<BtSharedVar>,
  IMessage,
  IEquatable<BtSharedVar>,
  IDeepCloneable<BtSharedVar>
{
  private static readonly MessageParser<BtSharedVar> _parser = new MessageParser<BtSharedVar>((Func<BtSharedVar>) (() => new BtSharedVar()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int NameFieldNumber = 2;
  private string name_ = "";
  public const int TypeFieldNumber = 3;
  private int type_;
  public const int IntValueFieldNumber = 4;
  private int intValue_;
  public const int StringValueFieldNumber = 5;
  private string stringValue_ = "";
  public const int V3XFieldNumber = 6;
  private float v3X_;
  public const int V3YFieldNumber = 7;
  private float v3Y_;
  public const int V3ZFieldNumber = 8;
  private float v3Z_;
  public const int BoolValueFieldNumber = 9;
  private bool boolValue_;

  [DebuggerNonUserCode]
  public static MessageParser<BtSharedVar> Parser => BtSharedVar._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[9];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BtSharedVar.Descriptor;
  }

  [DebuggerNonUserCode]
  public BtSharedVar()
  {
  }

  [DebuggerNonUserCode]
  public BtSharedVar(BtSharedVar other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.name_ = other.name_;
    this.type_ = other.type_;
    this.intValue_ = other.intValue_;
    this.stringValue_ = other.stringValue_;
    this.v3X_ = other.v3X_;
    this.v3Y_ = other.v3Y_;
    this.v3Z_ = other.v3Z_;
    this.boolValue_ = other.boolValue_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BtSharedVar Clone() => new BtSharedVar(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public int IntValue
  {
    get => this.intValue_;
    set => this.intValue_ = value;
  }

  [DebuggerNonUserCode]
  public string StringValue
  {
    get => this.stringValue_;
    set => this.stringValue_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public float V3X
  {
    get => this.v3X_;
    set => this.v3X_ = value;
  }

  [DebuggerNonUserCode]
  public float V3Y
  {
    get => this.v3Y_;
    set => this.v3Y_ = value;
  }

  [DebuggerNonUserCode]
  public float V3Z
  {
    get => this.v3Z_;
    set => this.v3Z_ = value;
  }

  [DebuggerNonUserCode]
  public bool BoolValue
  {
    get => this.boolValue_;
    set => this.boolValue_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BtSharedVar);

  [DebuggerNonUserCode]
  public bool Equals(BtSharedVar other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && !(this.Name != other.Name) && this.Type == other.Type && this.IntValue == other.IntValue && !(this.StringValue != other.StringValue) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.V3X, other.V3X) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.V3Y, other.V3Y) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.V3Z, other.V3Z) && this.BoolValue == other.BoolValue && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetworkedId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetworkedId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Name.Length != 0)
      hashCode1 ^= this.Name.GetHashCode();
    if (this.Type != 0)
    {
      int num3 = hashCode1;
      num1 = this.Type;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.IntValue != 0)
    {
      int num4 = hashCode1;
      num1 = this.IntValue;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.StringValue.Length != 0)
      hashCode1 ^= this.StringValue.GetHashCode();
    if ((double) this.V3X != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.V3X);
    if ((double) this.V3Y != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.V3Y);
    if ((double) this.V3Z != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.V3Z);
    if (this.BoolValue)
      hashCode1 ^= this.BoolValue.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Name);
    }
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Type);
    }
    if (this.IntValue != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.IntValue);
    }
    if (this.StringValue.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.StringValue);
    }
    if ((double) this.V3X != 0.0)
    {
      output.WriteRawTag((byte) 53);
      output.WriteFloat(this.V3X);
    }
    if ((double) this.V3Y != 0.0)
    {
      output.WriteRawTag((byte) 61);
      output.WriteFloat(this.V3Y);
    }
    if ((double) this.V3Z != 0.0)
    {
      output.WriteRawTag((byte) 69);
      output.WriteFloat(this.V3Z);
    }
    if (this.BoolValue)
    {
      output.WriteRawTag((byte) 72);
      output.WriteBool(this.BoolValue);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.Type != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.IntValue != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.IntValue);
    if (this.StringValue.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.StringValue);
    if ((double) this.V3X != 0.0)
      size += 5;
    if ((double) this.V3Y != 0.0)
      size += 5;
    if ((double) this.V3Z != 0.0)
      size += 5;
    if (this.BoolValue)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BtSharedVar other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.Type != 0)
      this.Type = other.Type;
    if (other.IntValue != 0)
      this.IntValue = other.IntValue;
    if (other.StringValue.Length != 0)
      this.StringValue = other.StringValue;
    if ((double) other.V3X != 0.0)
      this.V3X = other.V3X;
    if ((double) other.V3Y != 0.0)
      this.V3Y = other.V3Y;
    if ((double) other.V3Z != 0.0)
      this.V3Z = other.V3Z;
    if (other.BoolValue)
      this.BoolValue = other.BoolValue;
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 18:
          this.Name = input.ReadString();
          continue;
        case 24:
          this.Type = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.IntValue = input.ReadInt32();
          continue;
        case 42:
          this.StringValue = input.ReadString();
          continue;
        case 53:
          this.V3X = input.ReadFloat();
          continue;
        case 61:
          this.V3Y = input.ReadFloat();
          continue;
        case 69:
          this.V3Z = input.ReadFloat();
          continue;
        case 72:
          this.BoolValue = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
