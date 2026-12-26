// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SharpTags.Nodes.Html.Attributes.Values;

/// <summary>
/// Union of possible values for an HTML datetime attribute, which optionally
/// has a time, but never time zone information.
/// </summary>
/// <remarks>
/// This is a non-boxing union implementation. Uninitialized data (from
/// <see langword="stackalloc" />, <see cref="GC.AllocateUninitializedArray" />,
/// or similar) may be invalid and will result in undefined behavior.<br />
/// <see cref="System.DateTime" /> values are always stored with a
/// <see cref="System.DateTime.Kind" /> of
/// <see cref="DateTimeKind.Unspecified" />. Keep this in mind if attempting
/// round-trip conversion.
/// </remarks>
[Union]
public readonly struct PlainDateTimeAttributeValue : IUnion
{
	private const ulong ticksMask = 0x3FFFFFFFFFFFFFFF;
	private const ulong dateOnlyBits = 0x4000000000000000;
	private const ulong dateTimeBits = 0x8000000000000000;
	private const ulong typeMask = 0xC000000000000000;

	private readonly ulong data;

	/// <summary>
	/// A <see langword="null" /> <see cref="PlainDateTimeAttributeValue" />.
	/// </summary>
	public static readonly PlainDateTimeAttributeValue Null = default;

	/// <summary>
	/// If this <see cref="PlainDateTimeAttributeValue" /> does not wrap <see langword="null" />.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Value))]
	[MemberNotNullWhen(true, nameof(Date))]
	[MemberNotNullWhen(true, nameof(DateTime))]
	[MemberNotNullWhen(true, nameof(Text))]
	public bool HasValue => (this.data & typeMask) is dateOnlyBits or dateTimeBits;

	/// <inheritdoc />
	public object? Value
	{
		get
		{
			var type = this.data & typeMask;
			if (type == dateTimeBits)
			{
				return new DateTime(
					unchecked((long)(this.data & ticksMask)),
					DateTimeKind.Unspecified
				);
			}
			else if (type == dateOnlyBits)
			{
				return DateOnly.FromDayNumber(unchecked((int)(this.data & ticksMask)));
			}
			else
			{
				return null;
			}
		}
	}

	/// <summary>
	/// This <see cref="PlainDateTimeAttributeValue" /> as a <see cref="PlainText" />.
	/// </summary>
	public PlainText? Text
	{
		get
		{
			return this switch
			{
				DateTime dt => new(dt),
				DateOnly d => new(d),
				null => null,
			};
		}
	}

	/// <summary>
	/// This <see cref="PlainDateTimeAttributeValue" /> as a
	/// <see cref="System.DateTime" />. If it stores a <see cref="DateOnly" />,
	/// it will be converted to midnight.
	/// </summary>
	public DateTime? DateTime
	{
		get
		{
			return this switch
			{
				DateTime dt => dt,
				DateOnly d => d.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified),
				null => null,
			};
		}
	}

	/// <summary>
	/// This <see cref="PlainDateTimeAttributeValue" /> as a
	/// <see cref="DateOnly" />. If it stores a <see cref="System.DateTime" />,
	/// the <see cref="System.DateTime.TimeOfDay" /> and
	/// <see cref="System.DateTime.Kind" /> are discarded.
	/// </summary>
	public DateOnly? Date
	{
		get
		{
			return this switch
			{
				DateTime dt => DateOnly.FromDateTime(dt),
				DateOnly d => d,
				null => null,
			};
		}
	}

	/// <summary>
	/// Construct a <see cref="PlainDateTimeAttributeValue" /> from a nullable
	/// <see cref="System.DateTime" />.
	/// </summary>
	/// <param name="dateTime">The <see cref="System.DateTime" /> to store.</param>
	public PlainDateTimeAttributeValue(DateTime? dateTime)
	{
		if (dateTime is DateTime dt)
		{
			this.data = unchecked((ulong)dt.Ticks | dateTimeBits);
		}
	}

	/// <summary>
	/// Construct a <see cref="PlainDateTimeAttributeValue" /> from a nullable
	/// <see cref="DateOnly" />.
	/// </summary>
	/// <param name="date">The <see cref="DateOnly" /> to store.</param>
	public PlainDateTimeAttributeValue(DateOnly? date)
	{
		if (date is DateOnly d)
		{
			this.data = unchecked((uint)d.DayNumber) | dateOnlyBits;
		}
	}

	/// <summary>
	/// Try to get this <see cref="PlainDateTimeAttributeValue" /> as a
	/// <see cref="System.DateTime" />.
	/// </summary>
	/// <param name="value">The <see cref="System.DateTime" />.</param>
	/// <returns>
	/// <see langword="true" /> if this
	/// <see cref="PlainDateTimeAttributeValue" /> wraps a
	/// <see cref="System.DateTime" />, or <see langword="false" /> if it does
	/// not.
	/// </returns>
	[MemberNotNullWhen(true, nameof(Value))]
	[MemberNotNullWhen(true, nameof(Date))]
	[MemberNotNullWhen(true, nameof(DateTime))]
	[MemberNotNullWhen(true, nameof(Text))]
	public bool TryGetValue(out DateTime value)
	{
		if ((this.data & typeMask) == dateTimeBits)
		{
			value = new(unchecked((long)(this.data & ticksMask)));
#pragma warning disable CS8775
			return true;
#pragma warning restore CS8775
		}
		else
		{
			value = default;
			return false;
		}
	}

	/// <summary>
	/// Try to get this <see cref="PlainDateTimeAttributeValue" /> as a <see cref="DateOnly" />.
	/// </summary>
	/// <param name="value">The <see cref="DateOnly" />.</param>
	/// <returns>
	/// <see langword="true" /> if this
	/// <see cref="PlainDateTimeAttributeValue" /> wraps a
	/// <see cref="DateOnly" />, or <see langword="false" /> if it does not.
	/// </returns>
	[MemberNotNullWhen(true, nameof(Value))]
	[MemberNotNullWhen(true, nameof(Date))]
	[MemberNotNullWhen(true, nameof(DateTime))]
	[MemberNotNullWhen(true, nameof(Text))]
	public bool TryGetValue(out DateOnly value)
	{
		if ((this.data & typeMask) == dateOnlyBits)
		{
			value = DateOnly.FromDayNumber(unchecked((int)(this.data & ticksMask)));
#pragma warning disable CS8775
			return true;
#pragma warning restore CS8775
		}
		else
		{
			value = default;
			return false;
		}
	}

	/// <summary>
	/// Implicitly convert a nullable <see cref="System.DateTime" /> to a
	/// <see cref="PlainDateTimeAttributeValue" />.
	/// </summary>
	public static implicit operator PlainDateTimeAttributeValue(DateTime? dateTime)
	{
		return new(dateTime);
	}

	/// <summary>
	/// Implicitly convert a nullable <see cref="DateOnly" /> to a
	/// <see cref="PlainDateTimeAttributeValue" />.
	/// </summary>
	public static implicit operator PlainDateTimeAttributeValue(DateOnly? date) => new(date);
}
