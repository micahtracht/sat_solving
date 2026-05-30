using sat_solving.booleans;
using Xunit;

public class ExpressionTests
{
    [Fact]
    public void Evaluate_LeafExpression_ReturnsLeafTruthValue()
    {
        var expression = new BooleanExpression(true);

        var result = expression.Evaluate();

        Assert.True(result);
    }

    [Fact]
    public void Evaluate_NestedExpression_ReturnsExpectedValue()
    {
        var andOperator = new Operator(OperatorKind.And);
        var orOperator = new Operator(OperatorKind.Or);

        var leftExpression = new BooleanExpression(
            new BooleanExpression(true),
            new BooleanExpression(false),
            orOperator);
        var rightExpression = new BooleanExpression(
            new BooleanExpression(true),
            new BooleanExpression(true),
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
                new BooleanExpression(true),
                new BooleanExpression(false),
                new Operator(OperatorKind.Or)),
            new BooleanExpression(false),
            new Operator(OperatorKind.And));

        var result = expression.ToString();

        Assert.Equal("((T) Or (F)) And (F)", result);
    }
}
