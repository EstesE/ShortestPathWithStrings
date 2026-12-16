using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;


namespace ShortestPathWithStrings
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variable to hold nodes and each node's neighbors
            string nodes = "_ABI_BACD_CBDE_DBCG_ECF_FEI_GDH_HGMN_IAFK_JKL_KIJL_LJKN_MHN_NHLMP_OPQS_PNOS_QORS_RQS_SOPQR_";

            // Get source node
            string src;
            if (!TryReadNode("Enter source: ", nodes, out src))
            {
                Console.WriteLine("\nInvalid source node.");
                Console.ReadLine();
                return;
            }

            // Get destination node
            string dst;
            if (!TryReadNode("\nEnter destination: ", nodes, out dst))
            {
                Console.WriteLine("\nInvalid destination node.");
                Console.ReadLine();
                return;
            }

            // Variable to keep track of visited nodes
            string visitedNodes = src;

            // Variable to keep track of paths from source to destination
            List<string> paths = new List<string>();

            // Call ShortestPath method
            ShortestPath(src, dst, nodes, visitedNodes, paths);

            Console.WriteLine();
            if (paths.Count == 0)
            {
                Console.WriteLine("No paths found from {0} to {1}.", src, dst);
                Console.WriteLine("\nTotal paths: 0");
                Console.ReadLine();
                return;
            }

            var vNodes = "";
            var vNodesPath = 0;
            // Write the paths
            var sNodes = string.Empty;
            foreach (string path in paths)
            {
                Console.Write(path);

                // Write the value of the path (optional)
                Console.Write(" - " + GetPathValue(path) + "\n");
                if (sNodes.Length == 0)
                {
                    sNodes = path;
                }
                else if (path.Length < sNodes.Length)
                {
                    sNodes = path;
                }

                if(paths.First() == path)
                {
                    vNodes = path;
                    vNodesPath = GetPathValue(vNodes);
                }
                else
                {
                    if (vNodesPath > GetPathValue(path))
                    {
                        vNodes = path;
                        vNodesPath = GetPathValue(path);
                    }
                }                
            }

            vNodesPath = GetPathValue(vNodes);

            // Write total path count
            Console.WriteLine("\nShortest Physical Path: {0} ({1})", sNodes, GetPathValue(sNodes));
            Console.WriteLine("Shortest value Path: {0} ({1})", vNodes, vNodesPath);
            Console.WriteLine("\nTotal paths: {0}", paths.Count);


            

            // Pause...so the window doesn't close
            Console.ReadLine();

        }


        public static void ShortestPath(string src, string dst, string nodes, string visitedNodes, List<string> paths)
        {
            if (string.IsNullOrEmpty(visitedNodes) || !IsValidNode(src, nodes) || !IsValidNode(dst, nodes))
            {
                return;
            }

            // Make sure paths doesn't already contain the visitedNodes and make sure the last character in visitedNodes is the destination
            if (!paths.Contains(visitedNodes) && visitedNodes.Last().ToString() == dst)
            {
                // Add visitedNodes to paths
                paths.Add(visitedNodes);
                return;
            }

            // Get the source node's neighbors
            string neighbors = GetNeighbors(src, nodes);
            
            // Go through each of the node's neighbors...
            foreach (char neighbor in neighbors)
            {
                if (!visitedNodes.Contains(neighbor))
                {
                    // Add the neighbor to the visitedNodes variable
                    visitedNodes = visitedNodes + neighbor;

                    // Recursive Call...
                    ShortestPath(neighbor.ToString(), dst, nodes, visitedNodes, paths);

                    visitedNodes = visitedNodes.Substring(0, visitedNodes.Length - 1);
                }
            }
        }


        // Prompt for and validate a single-character node name
        private static bool TryReadNode(string prompt, string nodes, out string node)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            node = input == null ? string.Empty : input.Trim().ToUpperInvariant();
            return IsValidNode(node, nodes);
        }


        // Check whether node is a valid single-character node in nodes
        public static bool IsValidNode(string node, string nodes)
        {
            if (string.IsNullOrEmpty(node) || node.Length != 1)
            {
                return false;
            }

            char upper = char.ToUpperInvariant(node[0]);
            return upper != '_' && nodes.IndexOf("_" + upper, StringComparison.Ordinal) >= 0;
        }


        // Get neighbors of node in nodes
        public static string GetNeighbors(string node, string nodes)
        {
            if (!IsValidNode(node, nodes))
            {
                return string.Empty;
            }

            int srcStart = nodes.IndexOf("_" + char.ToUpperInvariant(node[0]), StringComparison.Ordinal);
            int next = nodes.IndexOf("_", srcStart + 1, StringComparison.Ordinal);
            string neighbors = nodes.Substring(srcStart + 2, next - srcStart - 2);

            return neighbors;
        }


        // Get value of path
        public static int GetPathValue(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return 0;
            }

            // Variable to hold values between nodes and their neighbors
            string values = "_AB70,I100_BA70,C10,D25_CB10,D15,E5_DB25,C15,G45_EC5,F5_FE5,I35_GD45,H10_HG10,M45,N160_IA100,F35,K30_JK20,L7_KI30,J20,L90_LJ7,K90,N60_MH45,N210_NH160,L60,M210,P12_OP180,Q65,S300_PN12,O180,S10_QO65,R10,S75_RQ10,S60_SO300,P10,Q75,R60_";

            int position = 0;
            int value = 0;
            foreach (char node in path)
            {
                position++;
                int startPos = values.IndexOf("_" + char.ToUpperInvariant(node), StringComparison.Ordinal);
                if (startPos < 0)
                {
                    throw new ArgumentException("Invalid node in path.", "path");
                }

                int endPos = values.IndexOf("_", startPos + 1, StringComparison.Ordinal);
                if (endPos < 0)
                {
                    throw new ArgumentException("Malformed values table.", "path");
                }
                string nodeValues = values.Substring(startPos, endPos - startPos);
                nodeValues = nodeValues.Substring(2, nodeValues.Length - 2);
                string[] nodesNeighborsValues = nodeValues.Split(',');

                if (node != path.Last())
                {
                    foreach (string val in nodesNeighborsValues)
                    {
                        if (val != "" && val.First() == path[position])
                        {
                            value = value + Int32.Parse(val.Substring(1, val.Length - 1));
                        }
                    }
                }
            }

            // Return the path's weight...
            return value;
        }
    }
}
