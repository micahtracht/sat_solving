using System;
using sat_solving.booleans;
public class BruteForce
{
    public static List<Node>? BruteforceSolver(BooleanExpression boolExp)
    {
        BooleanExpression boolExpCopy = new BooleanExpression(boolExp);
        List<Node> nodeList = boolExpCopy.Nodes.Distinct().ToList();
        int listLength = nodeList.Count;
        
        for(int mask = 0; mask < (1 << listLength); mask++)
        {
            for(int i = 0; i < listLength; i++)
            {
                nodeList[i].TruthValue = (mask & (1 << i)) != 0;
            }
            if(boolExpCopy.Evaluate())
            {
                return nodeList;
            }
        }
        return null;
    }
}
