// SPDX-License-Identifier: LGPL-3.0-or-later

using SharpTags.Nodes.Html.Attributes.Values;

namespace SharpTags.UnitTests.Nodes.Html.Attributes.Values;

[TestFixture]
internal sealed class PlainDateTimeAttributeValueTests
{
	private static IEnumerable<TestCaseDataWithReturn<PlainDateTimeAttributeValue, bool>>
		HasValueTestCases() =>
	[
		new TestCaseData<PlainDateTimeAttributeValue>(new DateTime(2026, 1, 2)).Returns(true),
		new TestCaseData<PlainDateTimeAttributeValue>(new DateOnly(2026, 1, 2)).Returns(true),
		new TestCaseData<PlainDateTimeAttributeValue>(PlainDateTimeAttributeValue.Null)
			.Returns(false),
	];

	private static IEnumerable<TestCaseData<DateTime>> DateTimeValueCases() =>
	[
		new(new(2026, 1, 2)),
		new(new(DateTime.MinValue.Ticks, DateTimeKind.Unspecified)),
		new(new(DateTime.MaxValue.Ticks, DateTimeKind.Unspecified)),
		new(new(DateTime.MinValue.Ticks, DateTimeKind.Utc)),
		new(new(DateTime.MaxValue.Ticks, DateTimeKind.Utc)),
	];

	private static IEnumerable<TestCaseData<DateOnly>> DateOnlyValueCases() =>
	[
		new(new(2026, 1, 2)),
		new(DateOnly.MinValue),
		new(DateOnly.MaxValue),
	];

	private static IEnumerable<TestCaseDataWithReturn<PlainDateTimeAttributeValue, PlainText?>>
		TextTestCases()
	{
		DateTime?[] dateTimes = [
			null,
			new DateTime(2026, 1, 2),
			new DateTime(2026, 1, 2, 12, 15, 0),
			new DateTime(2026, 1, 2, 12, 15, 1),
			new DateTime(2026, 1, 2, 12, 15, 0, 100),
			new DateTime(2026, 1, 2, 12, 15, 0, 1),
			new DateTime(2026, 1, 2, 12, 15, 0, 0, 1),
		];

		return dateTimes
			.Select(
				dt => new TestCaseData<PlainDateTimeAttributeValue>(dt)
					.Returns<PlainText?>(dt == null ? null : new PlainText(dt.Value))
			)
			.Append(
				new TestCaseData<PlainDateTimeAttributeValue>(new DateOnly(2026, 1, 2))
					.Returns<PlainText?>("2026-01-02"u8)
			);
	}

	private static IEnumerable<TestCaseDataWithReturn<PlainDateTimeAttributeValue, DateTime?>>
		DateTimeTestCases()
	{
		DateTime?[] dateTimes = [
			null,
			new DateTime(2026, 1, 2),
			new DateTime(2026, 1, 2, 12, 15, 0),
			new DateTime(2026, 1, 2, 12, 15, 1),
			new DateTime(2026, 1, 2, 12, 15, 0, 100),
			new DateTime(2026, 1, 2, 12, 15, 0, 1),
			new DateTime(2026, 1, 2, 12, 15, 0, 0, 1),
		];

		return dateTimes
			.Select(dt => new TestCaseData<PlainDateTimeAttributeValue>(dt).Returns(dt))
			.Append(
				new TestCaseData<PlainDateTimeAttributeValue>(new DateOnly(2026, 1, 2))
					.Returns<DateTime?>(new DateTime(2026, 1, 2))
			);
	}

	private static IEnumerable<TestCaseDataWithReturn<PlainDateTimeAttributeValue, DateOnly?>>
		DateTestCases()
	{
		DateTime?[] dateTimes = [
			null,
			new DateTime(2026, 1, 2),
			new DateTime(2026, 1, 2, 12, 15, 0),
			new DateTime(2026, 1, 2, 12, 15, 1),
			new DateTime(2026, 1, 2, 12, 15, 0, 100),
			new DateTime(2026, 1, 2, 12, 15, 0, 1),
			new DateTime(2026, 1, 2, 12, 15, 0, 0, 1),
		];

		return dateTimes
			.Select(
				dt => new TestCaseData<PlainDateTimeAttributeValue>(dt)
					.Returns<DateOnly?>(dt == null ? null : DateOnly.FromDateTime(dt.Value))
			)
			.Append(
				new TestCaseData<PlainDateTimeAttributeValue>(new DateOnly(2026, 1, 2))
					.Returns<DateOnly?>(new DateOnly(2026, 1, 2))
			);
	}

	[Test]
	public void Value_FromDateTime_IsDateTime()
	{
		DateTime expected = new(2026, 1, 2, 12, 15, 7, DateTimeKind.Unspecified);

		PlainDateTimeAttributeValue value = expected;

		Assert.That(value.Value, Is.InstanceOf<DateTime>());
		var dateTime = (DateTime)value.Value;
		Assert.That(dateTime, Is.EqualTo(expected));
	}

	[Test]
	public void Value_FromUtcDateTime_BecomesUnspecifiedKind()
	{
		DateTime expected = new(2026, 1, 2, 12, 15, 7, DateTimeKind.Unspecified);

		PlainDateTimeAttributeValue value = new DateTime(expected.Ticks, DateTimeKind.Utc);

		Assert.That(value.Value, Is.InstanceOf<DateTime>());
		var dateTime = (DateTime)value.Value;
		Assert.That(dateTime, Is.EqualTo(expected));
	}

	[Test]
	public void Value_FromDateOnly_IsDateOnly()
	{
		DateOnly expected = new(2026, 1, 2);

		PlainDateTimeAttributeValue value = expected;

		Assert.That(value.Value, Is.InstanceOf<DateOnly>());
		var date = (DateOnly)value.Value;
		Assert.That(date, Is.EqualTo(expected));
	}

	[Test, DependsOnTest(nameof(Value_FromDateTime_IsDateTime))]
	public void TryGetValueDateTime_FromDateTime_ReturnsTrueAndOutputsValue()
	{
		DateTime expected = new(2026, 1, 2, 12, 15, 7, DateTimeKind.Unspecified);
		PlainDateTimeAttributeValue value = expected;

		var success = value.TryGetValue(out DateTime actual);

		using var _ = Assert.EnterMultipleScope();
		Assert.That(success, Is.True);
		Assert.That(actual, Is.EqualTo(expected));
	}

	[Test, DependsOnTest(nameof(Value_FromDateOnly_IsDateOnly))]
	public void TryGetValueDateTime_FromDateOnly_ReturnsFalse()
	{
		PlainDateTimeAttributeValue value = new DateOnly(12, 11, 2);

		var success = value.TryGetValue(out DateTime _);

		Assert.That(success, Is.False);
	}

	[Test]
	public void TryGetValueDateTime_FromNull_ReturnsFalse()
	{
		PlainDateTimeAttributeValue value = PlainDateTimeAttributeValue.Null;

		var success = value.TryGetValue(out DateTime _);

		Assert.That(success, Is.False);
	}

	[Test, DependsOnTest(nameof(Value_FromDateOnly_IsDateOnly))]
	public void TryGetValueDateOnly_FromDateOnly_ReturnsTrueAndOutputsValue()
	{
		DateOnly expected = new(2026, 1, 2);
		PlainDateTimeAttributeValue value = expected;

		var success = value.TryGetValue(out DateOnly actual);

		using var _ = Assert.EnterMultipleScope();
		Assert.That(success, Is.True);
		Assert.That(actual, Is.EqualTo(expected));
	}

	[Test, DependsOnTest(nameof(Value_FromDateTime_IsDateTime))]
	public void TryGetValueDateOnly_FromDateTime_ReturnsFalse()
	{
		PlainDateTimeAttributeValue value = new DateTime(2026, 1, 2, 12, 15, 7);

		var success = value.TryGetValue(out DateOnly _);

		Assert.That(success, Is.False);
	}

	[Test]
	public void TryGetValueDateOnly_FromNull_ReturnsFalse()
	{
		PlainDateTimeAttributeValue value = PlainDateTimeAttributeValue.Null;

		var success = value.TryGetValue(out DateOnly _);

		Assert.That(success, Is.False);
	}

	[Test]
	public void HasValue_FromNull_IsFalse()
	{
		Assert.That(PlainDateTimeAttributeValue.Null.HasValue, Is.False);
	}

	[Test]
	public void Value_FromNull_IsNull()
	{
		Assert.That(PlainDateTimeAttributeValue.Null.Value, Is.Null);
	}

	[TestCaseSource(nameof(HasValueTestCases))]
	public bool TestHasValue(PlainDateTimeAttributeValue value) => value.HasValue;

	[TestCaseSource(nameof(DateTimeValueCases))]
	public void TestValue(DateTime dateTime)
	{
		DateTime expected = new(dateTime.Ticks, DateTimeKind.Unspecified);

		PlainDateTimeAttributeValue actual = dateTime;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(actual is DateTime);
			Assert.That(actual.Value, Is.InstanceOf<DateTime>());
		}
		var actualValue = (DateTime)actual.Value!;
		Assert.That(actualValue, Is.EqualTo(expected));
	}

	[TestCaseSource(nameof(DateOnlyValueCases))]
	public void TestValue(DateOnly date)
	{
		PlainDateTimeAttributeValue actual = date;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(actual is DateOnly);
			Assert.That(actual.Value, Is.InstanceOf<DateOnly>());
		}
		var actualValue = (DateOnly)actual.Value!;
		Assert.That(actualValue, Is.EqualTo(date));
	}

	[TestCaseSource(nameof(TextTestCases))]
	public PlainText? TestText(PlainDateTimeAttributeValue value) => value.Text;

	[TestCaseSource(nameof(DateTimeTestCases))]
	public DateTime? TestDateTime(PlainDateTimeAttributeValue value) => value.DateTime;

	[TestCaseSource(nameof(DateTestCases))]
	public DateOnly? TestDate(PlainDateTimeAttributeValue value) => value.Date;
}
