// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Text;
using SharpTags.Nodes.Html.Elements;

namespace SharpTags.Nodes.Html;

/// <summary>
/// The direct children of an <see cref="HtmlElement" />.
/// </summary>
public sealed class HtmlElementChildren : IList<MarkupNode>
{
	/// <summary>
	/// The child <see cref="HtmlElement" /> at the specified <paramref name="index" />.
	/// </summary>
	/// <param name="index">The zero-based index of the element.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// If <paramref name="index" /> is not an existing valid index in the list.
	/// </exception>
	/// <exception cref="RecursiveRelationshipException">
	/// Thrown when setting if it would result in an <see cref="HtmlElement" />
	/// being parented to itself, either as a direct child or indirect
	/// descendant.
	/// </exception>
	public MarkupNode this[int index]
	{
		get => this.implementation[index];
		set
		{
			RecursionCheck(value);
			this.implementation[index] = value;
		}
	}

	/// <inheritdoc />
	public int Count => this.implementation.Count;

	/// <inheritdoc />
	bool ICollection<MarkupNode>.IsReadOnly => false;

	private readonly HtmlElement node;
	private readonly List<MarkupNode> implementation;

	internal HtmlElementChildren(
		HtmlElement node,
		IEnumerable<MarkupNode> children
	)
	{
		this.node = node;
		this.implementation = [..children];
	}

	internal HtmlElementChildren(
		HtmlElement node,
		params ReadOnlySpan<MarkupNode> children
	)
	{
		this.node = node;
		this.implementation = [..children];
	}

	/// <inheritdoc />
	[Pure]
	public IEnumerator<MarkupNode> GetEnumerator() => this.implementation.GetEnumerator();

	/// <inheritdoc />
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	/// <summary>
	/// Add a new child <see cref="MarkupNode" /> to the <see cref="HtmlElement" />.
	/// </summary>
	/// <param name="item">The <see cref="MarkupNode" /> to add.</param>
	/// <exception cref="RecursiveRelationshipException">
	/// If the <paramref name="item" /> is an <see cref="HtmlElement" />, and
	/// would become its own parent or ancestor.
	/// </exception>
	public void Add(MarkupNode item)
	{
		RecursionCheck(item);
		this.implementation.Add(item);
	}

	/// <inheritdoc />
	public void Clear() => this.implementation.Clear();

	/// <inheritdoc />
	[Pure]
	public bool Contains(MarkupNode item) => this.implementation.Contains(item);

	/// <inheritdoc />
	public void CopyTo(MarkupNode[] array, int arrayIndex)
	{
		this.implementation.CopyTo(array, arrayIndex);
	}

	/// <inheritdoc />
	public bool Remove(MarkupNode item) => this.implementation.Remove(item);

	/// <inheritdoc />
	[Pure]
	public int IndexOf(MarkupNode item) => this.implementation.IndexOf(item);

	/// <summary>
	/// Add a new child <see cref="MarkupNode" /> to the
	/// <see cref="HtmlElement" />, inserted at the specified
	/// <paramref name="index" />.
	/// </summary>
	/// <param name="index">
	/// The zero-based index at which <paramref name="item" /> should be inserted.
	/// </param>
	/// <param name="item">The <see cref="MarkupNode" /> to insert as a new child.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// If <paramref name="index" /> is not an existing valid index in the list,
	/// nor would it insert at the end of the list.
	/// </exception>
	/// <exception cref="RecursiveRelationshipException">
	/// If the <paramref name="item" /> is an <see cref="HtmlElement" />, and
	/// would become its own parent or ancestor.
	/// </exception>
	public void Insert(int index, MarkupNode item)
	{
		RecursionCheck(item);
		this.implementation.Insert(index, item);
	}

	/// <inheritdoc />
	public void RemoveAt(int index) => this.implementation.RemoveAt(index);

	[Pure]
	internal bool RecursivelyContains(object item)
	{
		return this.implementation.Any(c => ReferenceEquals(c, item) || c.AncestorOf(item));
	}

	private void RecursionCheck(
		MarkupNode item,
		[CallerArgumentExpression(nameof(item))] string? paramName = null
	)
	{
		if (ReferenceEquals(item, this.node))
		{
			throw new RecursiveRelationshipException();
		}
		else if (item.AncestorOf(this.node))
		{
			throw new RecursiveRelationshipException(
				Encoding.UTF8.GetString(this.node.name.Span),
				paramName ?? nameof(item)
			);
		}
	}
}
