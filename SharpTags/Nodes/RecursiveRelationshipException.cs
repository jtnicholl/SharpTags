// SPDX-License-Identifier: LGPL-3.0-or-later

namespace SharpTags.Nodes;

/// <summary>
/// Thrown when a <see cref="MarkupNode{TModel}" /> is parented to itself,
/// either directly or indirectly.
/// </summary>
public sealed class RecursiveRelationshipException : Exception
{
	/// <summary>
	/// Construct a <see cref="RecursiveRelationshipException" />.
	/// </summary>
	public RecursiveRelationshipException() : base("Cannot parent a node to itself.") { }

	/// <summary>
	/// Construct a <see cref="RecursiveRelationshipException" />.
	/// </summary>
	/// <param name="parent">The name of the type of node which was being parented to.</param>
	/// <param name="added">The name of the type of node which was being added as a child.</param>
	public RecursiveRelationshipException(string parent, string added)
		: base($"{added} is already an ancestor of this {parent}.")
	{ }
}
