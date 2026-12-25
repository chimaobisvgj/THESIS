using System;

public class Hamming74
{
    // Encodes a 4-bit array into a 7-bit array
    public static int[] Encode(int[] data)
    {
        // Create an array of 7 integers to hold the final encoded message
        int[] encoded = new int[7]; 
        
        // Parity bit 1 (Index 0): XORs data bits 1, 2, and 4
        // ^ is the bitwise XOR operator (returns 1 if the bits are different, 0 if same)
        encoded[0] = data[0] ^ data[1] ^ data[3]; 
        
        // Parity bit 2 (Index 1): XORs data bits 1, 3, and 4
        encoded[1] = data[0] ^ data[2] ^ data[3]; 
        
        // Data bit 1 (Index 2): Just copy the first data bit
        encoded[2] = data[0];                     
        
        // Parity bit 3 (Index 3): XORs data bits 2, 3, and 4
        encoded[3] = data[1] ^ data[2] ^ data[3]; 
        
        // Data bit 2 (Index 4): Copy the second data bit
        encoded[4] = data[1];                     
        
        // Data bit 3 (Index 5): Copy the third data bit
        encoded[5] = data[2];                     
        
        // Data bit 4 (Index 6): Copy the fourth data bit
        encoded[6] = data[3];                     
        
        // Return the 7-bit encoded array ready for transmission
        return encoded; 
    }

    // Decodes a 7-bit array, corrects 1 error if present, and returns the original 4 bits
    public static int[] Decode(int[] received)
    {
        // Calculate Syndrome 1: XOR Parity 1 with the data bits it protects
        int s1 = received[0] ^ received[2] ^ received[4] ^ received[6];
        
        // Calculate Syndrome 2: XOR Parity 2 with the data bits it protects
        int s2 = received[1] ^ received[2] ^ received[5] ^ received[6];
        
        // Calculate Syndrome 3: XOR Parity 3 with the data bits it protects
        int s3 = received[3] ^ received[4] ^ received[5] ^ received[6];

        // Combine the three syndrome bits into a single integer (binary to decimal)
        // Shifting s3 by 2 places, s2 by 1, and adding s1 gives the exact error index (1-based)
        int errorPosition = (s3 << 2) | (s2 << 1) | s1;

        // If the error position is greater than 0, an error occurred
        if (errorPosition > 0)
        {
            // The position is 1-based, so subtract 1 for the 0-based array index
            int index = errorPosition - 1;
            
            // Flip the corrupted bit using XOR with 1 (0 becomes 1, 1 becomes 0)
            received[index] ^= 1; 
        }

        // Extract and return only the corrected 4 data bits (ignoring the parity bits)
        return new int[] { received[2], received[4], received[5], received[6] };
    }
}