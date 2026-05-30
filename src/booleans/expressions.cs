using System;
namespace sat_solving.booleans;
/*
Boolean variables can be my primitive.
I think I'm struggling from not being sure how to define this or scope it, so let me do that
What should this be?
It should represent a boolean expression, like ((A AND B) OR NOT c) AND D.

We should also be able to do a few things to it, like:
-Test the boolean value given some settings of its variables
-Print it
-Construct it
-Construct it from other boolean expressions

Okay, so we need a few things to be doable:
-We need to represent the variables within it and their truth values.
-We can merge them fairly easily I think.
-We need some way to represent the operators as well.

Okay, maybe we define it recursively.
Leafs have only a single boolean variable, and we track whether they're a leaf.
Then, each expression has an operation, a left tree, and a right tree.
This is just a boolean expression tree, but this works.
Then we can pretty easily build everything else.

This ultimately will have to be performant so this recursive definition is a bad idea, but let's just get it working for now.

Great! It works. Now we can work on making a solver.

Basically what I want for boolean expressions is for them to be expressions, which may not have a truth value, because
they contain variables.
So I should make a variable object, which it will contain, then I can run evaluate on assignments of those variables.
*/
public enum OperatorKind
{
    And,
    Or
}
public class Operator
{
    public OperatorKind Kind { get; }

    public Operator(OperatorKind kind)
    {
        Kind = kind;
    }


    public bool Apply(Node left, Node right) 
    {
        return Kind switch
        {
            OperatorKind.And => left.TruthValue && right.TruthValue!,
            OperatorKind.Or => left.TruthValue || right.TruthValue,
            _ => throw new InvalidOperationException("Operator is in an invalid state.")
        };
    }

    public bool Apply(bool left, bool right)
    {
        return Kind switch
        {
            OperatorKind.And => left && right,
            OperatorKind.Or => left || right,
            _ => throw new InvalidOperationException("Operator is in an invalid state.")  
        };
    }

    public override string ToString()
    {
        return Kind switch
        {
            OperatorKind.And => "And",
            OperatorKind.Or => "Or",
            _ => throw new InvalidOperationException("Operator is in an invalid state.")
        };
    }
}

public class Node
{
    public bool TruthValue { get; set; }
    public Node(bool val)
    {
        TruthValue = val;
    }

    public Node(Node ToCopy)
    {
        TruthValue = ToCopy.TruthValue;
    }

}
public class BooleanExpression
{
    public bool IsLeaf { get; }
    public Node? Leaf {get; }
    public BooleanExpression? LeftExpression { get; }
    public BooleanExpression? RightExpression { get; }
    public Operator? Op { get; }
    public List<Node> Nodes { get; }
    public BooleanExpression(Node node)
    {
        IsLeaf = true;
        Leaf = node;
        Nodes = new List<Node> { node };
        LeftExpression = null;
        RightExpression = null;
        Op = null;
    }
    public BooleanExpression(BooleanExpression LeftExp, BooleanExpression RightExp, Operator op)
    {
        IsLeaf = false;
        Leaf = null;
        Nodes = [.. LeftExp.Nodes.Concat(RightExp.Nodes).Distinct()];
        LeftExpression = LeftExp;  
        RightExpression = RightExp; 
        Op = op;
    }

    public BooleanExpression(BooleanExpression ToCopy)
    {
        IsLeaf = ToCopy.IsLeaf;
        if(IsLeaf)
        {
            Leaf = new Node(ToCopy.Leaf!);
            Nodes = new List<Node> { Leaf };
            LeftExpression = null;
            RightExpression = null;
            Op = null;
        } 
        else
        {
            Leaf = null;
            LeftExpression = new BooleanExpression(ToCopy.LeftExpression!);
            RightExpression = new BooleanExpression(ToCopy.RightExpression!); 
            Op = new Operator(ToCopy.Op!.Kind);
            Nodes = [.. LeftExpression.Nodes, .. RightExpression.Nodes];

        }
    }

    public bool Evaluate()
    {
        if(IsLeaf)
        {
            return Leaf!.TruthValue;
        }
        return Op!.Apply(LeftExpression!.Evaluate(), RightExpression!.Evaluate());
    }

    public override string ToString()
    {
        if(IsLeaf)
        {
            return Leaf!.TruthValue switch
            {
                true => "T",
                false => "F"
            };
        }
        return "(" + LeftExpression!.ToString() + ") " + Op!.ToString() + " (" + RightExpression!.ToString() + ")";
    }
}