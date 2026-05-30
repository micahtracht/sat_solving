using sat_solving.booleans;
using Xunit;

public class ExpressionTests
{
    [Fact]
    public void Evaluate_LeafExpression_ReturnsLeafTruthValue()
    {
        var expression = new BooleanExpression(new Node(true));

        var result = expression.Evaluate();

        Assert.True(result);
    }

    [Fact]
    public void Evaluate_NestedExpression_ReturnsExpectedValue()
    {
        var andOperator = new Operator(OperatorKind.And);
        var orOperator = new Operator(OperatorKind.Or);

        var leftExpression = new BooleanExpression(
            new BooleanExpression(new Node(true)),
            new BooleanExpression(new Node(false)),
            orOperator);
        var rightExpression = new BooleanExpression(
            new BooleanExpression(new Node(true)),
            new BooleanExpression(new Node(true)),
            andOperator);
        var expression = new BooleanExpression(leftExpression, rightExpression, andOperator);

        var result = expression.Evaluate();

        Assert.True(result);
    }

    [Fact]
    public void OperatorApply_LeafOperands_ReturnsExpectedValue()
    {
        var left = new Node(true);
        var right = new Node(false);
        var op = new Operator(OperatorKind.Or);

        var result = op.Apply(left, right);

        Assert.True(result);
    }

    [Fact]
    public void ToString_NestedExpression_ReturnsParenthesizedExpression()
    {
        var expression = new BooleanExpression(
            new BooleanExpression(
                new BooleanExpression(new Node(true)),
                new BooleanExpression(new Node(false)),
                new Operator(OperatorKind.Or)),
            new BooleanExpression(new Node(false)),
            new Operator(OperatorKind.And));

        var result = expression.ToString();

        Assert.Equal("((T) Or (F)) And (F)", result);
    }

    [Fact]
    public void Constructor_RepeatedNode_KeepsDuplicateOccurrences()
    {
        var node = new Node(false);
        var expression = new BooleanExpression(
            new BooleanExpression(node),
            new BooleanExpression(node),
            new Operator(OperatorKind.And));

        Assert.Equal(2, expression.Nodes.Count);
        Assert.Same(expression.Nodes[0], expression.Nodes[1]);
    }

    [Fact]
    public void CopyConstructor_RepeatedNode_ReusesCopiedNodeForEachOccurrence()
    {
        var node = new Node(false);
        var expression = new BooleanExpression(
            new BooleanExpression(node),
            new BooleanExpression(node),
            new Operator(OperatorKind.And));

        var copy = new BooleanExpression(expression);

        Assert.Equal(2, copy.Nodes.Count);
        Assert.Same(copy.Nodes[0], copy.Nodes[1]);
        Assert.NotSame(node, copy.Nodes[0]);
    }
}
