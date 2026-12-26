// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Buffers;
using System.IO.Pipelines;
using System.Text;
using SharpTags.Nodes;
using SharpTags.Nodes.Html.Elements;

namespace SharpTags.UnitTests.Nodes.Html;

[TestFixture]
internal sealed class HtmlElementTests
{
	private static CancellationToken Cancel => TestContext.CurrentContext.CancellationToken;

	private static IEnumerable<TestCaseData> RenderTestCases() =>
	[
		new(
			new Div(new ContentSpan(), new ContentSpan()),
			"<div><span></span><span></span></div>"
		),
		new(
			new Div(),
			"<div></div>"
		),
		new(
			new Break(),
			"<br/>"
		),
		new(
			new Div
			{
				Id = "id",
			},
			"<div id=\"id\"></div>"
		),
		new(
			new Div
			{
				TabIndex = 1,
			},
			"<div tabindex=\"1\"></div>"
		),
		new(
			new Div
			{
				AccessKey = 'C',
			},
			"<div accesskey=\"C\"></div>"
		),
		new(
			new Div
			{
				AutoFocus = true,
			},
			"<div autofocus></div>"
		),
		new(
			new Div
			{
				AutoFocus = false,
			},
			"<div></div>"
		),
		new(
			new Div
			{
				Draggable = true,
			},
			"<div draggable=\"true\"></div>"
		),
		new(
			new Div
			{
				Draggable = false,
			},
			"<div draggable=\"false\"></div>"
		),
		new(
			new Inserted
			{
				DateTime = new DateOnly(2026, 1, 1),
			},
			"<ins datetime=\"2026-01-01\"></ins>"
		),
		new(
			new Inserted
			{
				DateTime = new DateTime(2026, 1, 1),
			},
			"<ins datetime=\"2026-01-01T00:00\"></ins>"
		),
	];

	[Test]
	public void ChildrenAdd_AddSelf_Throws()
	{
		var node = new Div();

		var ex = Assert.Throws<RecursiveRelationshipException>(() => node.Children.Add(node));
		Assert.That(ex.Message, Is.EqualTo("Cannot parent a node to itself."));
	}

	[Test]
	public void ChildrenAdd_AddParent_Throws()
	{
		var div = new Div();
		var span = new ContentSpan();
		div.Children.Add(span);

		var ex = Assert.Throws<RecursiveRelationshipException>(() => span.Children.Add(div));
		Assert.That(ex.Message, Is.EqualTo("item is already an ancestor of this span."));
	}

	[Test]
	public void ChildrenAdd_AddGrandparent_Throws()
	{
		var node1 = new ContentSpan();
		var node2 = new Paragraph();
		var node3 = new Div();
		node1.Children.Add(node2);
		node2.Children.Add(node3);

		var ex = Assert.Throws<RecursiveRelationshipException>(() => node3.Children.Add(node1));
		Assert.That(ex.Message, Is.EqualTo("item is already an ancestor of this div."));
	}

	[Test]
	public void ChildrenInsert_InsertSelf_Throws()
	{
		var node = new Div();

		var ex = Assert.Throws<RecursiveRelationshipException>(() => node.Children.Insert(0, node));
		Assert.That(ex.Message, Is.EqualTo("Cannot parent a node to itself."));
	}

	[Test]
	public void ChildrenInsert_InsertParent_Throws()
	{
		var div = new Div();
		var span = new ContentSpan();
		div.Children.Add(span);

		var ex = Assert.Throws<RecursiveRelationshipException>(
			() => span.Children.Insert(0, div)
		);
		Assert.That(ex.Message, Is.EqualTo("item is already an ancestor of this span."));
	}

	[Test]
	public void ChildrenInsert_InsertGrandparent_Throws()
	{
		var node1 = new ContentSpan();
		var node2 = new Paragraph();
		var node3 = new Div();
		node1.Children.Add(node2);
		node2.Children.Add(node3);

		var ex = Assert.Throws<RecursiveRelationshipException>(
			() => node3.Children.Insert(0, node1)
		);
		Assert.That(ex.Message, Is.EqualTo("item is already an ancestor of this div."));
	}

	[TestCaseSource(nameof(RenderTestCases))]
	public async Task RenderStream(HtmlElement node, string expected)
	{
		await using MemoryStream memStream = new();

		await node.Render(memStream, Cancel);
		var result = Encoding.UTF8.GetString(memStream.ToArray());

		Assert.That(result, Is.EqualTo(expected));
	}

	[TestCaseSource(nameof(RenderTestCases))]
	public async Task RenderPipeWriter(HtmlElement node, string expected)
	{
		await using MemoryStream memStream = new();

		await node.Render(PipeWriter.Create(memStream), Cancel);
		var result = Encoding.UTF8.GetString(memStream.ToArray());

		Assert.That(result, Is.EqualTo(expected));
	}

	[TestCaseSource(nameof(RenderTestCases))]
	public void RenderBufferWriter(HtmlElement node, string expected)
	{
		ArrayBufferWriter<byte> buffer = new();

		node.Render(buffer);
		var result = Encoding.UTF8.GetString(buffer.WrittenSpan);

		Assert.That(result, Is.EqualTo(expected));
	}
}
