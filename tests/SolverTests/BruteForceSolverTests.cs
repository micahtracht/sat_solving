using sat_solving.booleans;
using Xunit;

public class BruteForceSolverTests
{
    [Fact]
    public void BruteforceSolver_AndExpression_ReturnsSatisfyingAssignment()
    {
        var expression = new BooleanExpression(
            new BooleanExpression(new Node(false)),
            new BooleanExpression(new Node(false)),
            new Operator(OperatorKind.And));

        var result = BruteForce.BruteforceSolver(expression);

        Assert.NotNull(result);
        Assert.All(result, node => Assert.True(node.TruthValue));
    }

    [Fact]
    public void BruteforceSolver_OrExpression_ReturnsAssignmentWithAtLeastOneTrueNode()
    {
        var expression = new BooleanExpression(
            new BooleanExpression(new Node(false)),
            new BooleanExpression(new Node(false)),
            new Operator(OperatorKind.Or));

        var result = BruteForce.BruteforceSolver(expression);

        Assert.NotNull(result);
        Assert.Contains(result, node => node.TruthValue);
    }

    [Fact]
    public void BruteforceSolver_DoesNotMutateOriginalExpression()
    {
        var expression = new BooleanExpression(
            new BooleanExpression(new Node(false)),
            new BooleanExpression(new Node(false)),
            new Operator(OperatorKind.And));

        BruteForce.BruteforceSolver(expression);

        Assert.False(expression.Evaluate());
        Assert.All(expression.Nodes, node => Assert.False(node.TruthValue));
    }

    [Fact]
    public void BruteforceSolver_RepeatedNode_AssignsVariableOnce()
    {
        var node = new Node(false);
        var expression = new BooleanExpression(
            new BooleanExpression(node),
            new BooleanExpression(node),
            new Operator(OperatorKind.And));

        var result = BruteForce.BruteforceSolver(expression);

        Assert.NotNull(result);
        var assignment = Assert.Single(result);
        Assert.True(assignment.TruthValue);
        Assert.False(node.TruthValue);
    }
}
