using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        // --- HAMMING (7,4) TEST ---
        Console.WriteLine("=== Hamming (7,4) Test ===");
        
        // 4 bits of original data
        int[] originalData = { 1, 0, 1, 1 };
        Console.WriteLine("Original Data:      " + string.Join(", ", originalData));

        // Encode the data
        int[] encoded = Hamming74.Encode(originalData);
        Console.WriteLine("Encoded (7 bits):   " + string.Join(", ", encoded));

        // Simulate transmission noise: flip the bit at index 3
        encoded[3] ^= 1; 
        Console.WriteLine("Corrupted (7 bits): " + string.Join(", ", encoded));

        // Decode and correct the error
        int[] decoded = Hamming74.Decode(encoded);
        Console.WriteLine("Corrected Data:     " + string.Join(", ", decoded));
        Console.WriteLine();

        // --- HUFFMAN CODING TEST ---
        Console.WriteLine("=== Huffman Coding Test ===");
        
        // Sample text with repeating characters
        string text = "BASKETBALL";
        Console.WriteLine($"Input Text: {text}\n");

        // Generate the dictionary of binary codes
        Dictionary<char, string> huffmanCodes = HuffmanCoding.GenerateCodes(text);
        
        // Print the resulting prefix codes
        Console.WriteLine("Generated Codes:");
        foreach (var kvp in huffmanCodes)
        {
            Console.WriteLine($"'{kvp.Key}' : {kvp.Value}");
        }
    }
}