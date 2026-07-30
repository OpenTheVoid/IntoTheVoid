// Decompiled with JetBrains decompiler
// Type: Protos.S_CreateDrop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_CreateDrop : 
  IMessage<S_CreateDrop>,
  IMessage,
  IEquatable<S_CreateDrop>,
  IDeepCloneable<S_CreateDrop>
{
  private static readonly MessageParser<S_CreateDrop> _parser = new MessageParser<S_CreateDrop>((Func<S_CreateDrop>) (() => new S_CreateDrop()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int FromNetworkedIdFieldNumber = 2;
  private int fromNetworkedId_;
  public const int DropEntityIdFieldNumber = 3;
  private int dropEntityId_;
  public const int DropItemIdFieldNumber = 4;
  private int dropItemId_;
  public const int DropItemNumFieldNumber = 5;
  private int dropItemNum_;
  public const int PosFieldNumber = 6;
  private v3 pos_;
  public const int ToPlayerIdFieldNumber = 7;
  private string toPlayerId_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<S_CreateDrop> Parser => S_CreateDrop._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[18];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_CreateDrop.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_CreateDrop()
  {
  }

  [DebuggerNonUserCode]
  public S_CreateDrop(S_CreateDrop other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.fromNetworkedId_ = other.fromNetworkedId_;
    this.dropEntityId_ = other.dropEntityId_;
    this.dropItemId_ = other.dropItemId_;
    this.dropItemNum_ = other.dropItemNum_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this.toPlayerId_ = other.toPlayerId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_CreateDrop Clone() => new S_CreateDrop(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int FromNetworkedId
  {
    get => this.fromNetworkedId_;
    set => this.fromNetworkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int DropEntityId
  {
    get => this.dropEntityId_;
    set => this.dropEntityId_ = value;
  }

  [DebuggerNonUserCode]
  public int DropItemId
  {
    get => this.dropItemId_;
    set => this.dropItemId_ = value;
  }

  [DebuggerNonUserCode]
  public int DropItemNum
  {
    get => this.dropItemNum_;
    set => this.dropItemNum_ = value;
  }

  [DebuggerNonUserCode]
  public v3 Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public string ToPlayerId
  {
    get => this.toPlayerId_;
    set => this.toPlayerId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_CreateDrop);

  [DebuggerNonUserCode]
  public bool Equals(S_CreateDrop other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.FromNetworkedId == other.FromNetworkedId && this.DropEntityId == other.DropEntityId && this.DropItemId == other.DropItemId && this.DropItemNum == other.DropItemNum && object.Equals((object) this.Pos, (object) other.Pos) && !(this.ToPlayerId != other.ToPlayerId) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.FromNetworkedId != 0)
    {
      int num3 = hashCode1;
      num1 = this.FromNetworkedId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.DropEntityId != 0)
    {
      int num4 = hashCode1;
      num1 = this.DropEntityId;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.DropItemId != 0)
    {
      int num5 = hashCode1;
      num1 = this.DropItemId;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.DropItemNum != 0)
    {
      int num6 = hashCode1;
      num1 = this.DropItemNum;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
    }
    if (this.pos_ != null)
      hashCode1 ^= this.Pos.GetHashCode();
    if (this.ToPlayerId.Length != 0)
      hashCode1 ^= this.ToPlayerId.GetHashCode();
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
    if (this.FromNetworkedId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.FromNetworkedId);
    }
    if (this.DropEntityId != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.DropEntityId);
    }
    if (this.DropItemId != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.DropItemId);
    }
    if (this.DropItemNum != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.DropItemNum);
    }
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 50);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this.ToPlayerId.Length != 0)
    {
      output.WriteRawTag((byte) 58);
      output.WriteString(this.ToPlayerId);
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
    if (this.FromNetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FromNetworkedId);
    if (this.DropEntityId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.DropEntityId);
    if (this.DropItemId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.DropItemId);
    if (this.DropItemNum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.DropItemNum);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.ToPlayerId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ToPlayerId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_CreateDrop other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.FromNetworkedId != 0)
      this.FromNetworkedId = other.FromNetworkedId;
    if (other.DropEntityId != 0)
      this.DropEntityId = other.DropEntityId;
    if (other.DropItemId != 0)
      this.DropItemId = other.DropItemId;
    if (other.DropItemNum != 0)
      this.DropItemNum = other.DropItemNum;
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new v3();
      this.Pos.MergeFrom(other.Pos);
    }
    if (other.ToPlayerId.Length != 0)
      this.ToPlayerId = other.ToPlayerId;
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
        case 16 /*0x10*/:
          this.FromNetworkedId = input.ReadInt32();
          continue;
        case 24:
          this.DropEntityId = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.DropItemId = input.ReadInt32();
          continue;
        case 40:
          this.DropItemNum = input.ReadInt32();
          continue;
        case 50:
          if (this.pos_ == null)
            this.Pos = new v3();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 58:
          this.ToPlayerId = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
