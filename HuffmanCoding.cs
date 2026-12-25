using System;
using System.Collections.Generic;
using System.Linq;

// Represents a single node in the Huffman Tree
public class HuffmanNode
{
    // The character being stored (nullable for parent nodes)
    public char? Symbol { get; set; } 
    // How many times this character appears in the text
    public int Frequency { get; set; } 
    // Pointer to the left child node
    public HuffmanNode Left { get; set; } 
    // Pointer to the right child node
    public HuffmanNode Right { get; set; } 
}

public class HuffmanCoding
{
    // Builds the tree and generates the binary dictionary
    public static Dictionary<char, string> GenerateCodes(string text)
    {
        // Count the frequency of each character in the input string
        // GroupBy groups identical chars, ToDictionary maps the char to its count
        var frequencies = text.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

        // Create a Priority Queue (.NET 6+) to keep the nodes sorted by lowest frequency
        var priorityQueue = new PriorityQueue<HuffmanNode, int>();

        // Loop through the frequency dictionary to create leaf nodes for each character
        foreach (var kvp in frequencies)
        {
            // Create a new node with the character and its frequency
            var node = new HuffmanNode { Symbol = kvp.Key, Frequency = kvp.Value };
            // Add the node to the queue, using its frequency as the sorting priority
            priorityQueue.Enqueue(node, node.Frequency);
        }

        // Merge nodes until only one root node remains in the queue
        while (priorityQueue.Count > 1)
        {
            // Remove the node with the absolute lowest frequency
            var left = priorityQueue.Dequeue();
            // Remove the node with the second lowest frequency
            var right = priorityQueue.Dequeue();

            // Create a new parent node connecting the two smallest nodes
            // Its frequency is the sum of both children. It holds no specific character.
            var parent = new HuffmanNode
            {
                Frequency = left.Frequency + right.Frequency,
                Left = left,
                Right = right
            };

            // Put the new parent node back into the queue
            priorityQueue.Enqueue(parent, parent.Frequency);
        }

        // The last remaining node is the root of the entire Huffman Tree
        var root = priorityQueue.Dequeue();

        // Prepare a dictionary to hold the final 'character -> binary string' mapping
        var codes = new Dictionary<char, string>();
        
        // Start the recursive function to traverse the tree and assign 0s and 1s
        GenerateCodesRecursive(root, "", codes);
        
        // Return the final lookup dictionary
        return codes;
    }

    // Recursively travels down the tree to build the binary codes
    private static void GenerateCodesRecursive(HuffmanNode node, string currentCode, Dictionary<char, string> codes)
    {
        // If the node is null, we hit a dead end, so exit this branch
        if (node == null) return;

        // If the node has a Symbol, it's a leaf node containing an actual character
        if (node.Symbol.HasValue)
        {
            // Save the accumulated binary string to the dictionary for this character
            codes[node.Symbol.Value] = currentCode;
        }

        // Travel down the left branch, appending a '0' to the current code
        GenerateCodesRecursive(node.Left, currentCode + "0", codes);
        
        // Travel down the right branch, appending a '1' to the current code
        GenerateCodesRecursive(node.Right, currentCode + "1", codes);
    }
}