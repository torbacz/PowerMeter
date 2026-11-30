using System.Drawing;
using nanoFramework.UI;

namespace PowerMeter
{
    internal static class Font5x7
    {
        public static void DrawText(Bitmap bitmap, string text, int x, int y, int scale, Color color)
        {
            for (int i = 0; i < text.Length; i++)
                DrawCharacter(bitmap, text[i], x + i * 6 * scale, y, scale, color);
        }

        private static void DrawCharacter(Bitmap bitmap, char character, int x, int y, int scale, Color color)
        {
            string rows = GetRows(character);
            for (int row = 0; row < 7; row++)
            {
                for (int column = 0; column < 5; column++)
                {
                    if (rows[row * 5 + column] == '1')
                    {
                        for (int sy = 0; sy < scale; sy++)
                            for (int sx = 0; sx < scale; sx++)
                                bitmap.SetPixel(x + column * scale + sx, y + row * scale + sy, color);
                    }
                }
            }
        }

        private static string GetRows(char c)
        {
            switch (c)
            {
                case '0': return "01110100011001110101110011000101110";
                case '1': return "00100011000010000100001000010001110";
                case '2': return "01110100010000100010001000100011111";
                case '3': return "11110000010000101110000010000111110";
                case '4': return "00010001100101010010111110001000010";
                case '5': return "11111100001000011110000010000111110";
                case '6': return "01110100001000011110100011000101110";
                case '7': return "11111000010001000100010000100001000";
                case '8': return "01110100011000101110100011000101110";
                case '9': return "01110100011000101111000010000101110";
                case 'A': return "01110100011000111111100011000110001";
                case 'B': return "11110100011000111110100011000111110";
                case 'C': return "01111100001000010000100001000001111";
                case 'D': return "11110100011000110001100011000111110";
                case 'E': return "11111100001000011110100001000011111";
                case 'G': return "01111100001000010111100011000101111";
                case 'H': return "10001100011000111111100011000110001";
                case 'I': return "01110001000010000100001000010001110";
                case 'L': return "10000100001000010000100001000011111";
                case 'M': return "10001110111010110101100011000110001";
                case 'N': return "10001110011010110011100011000110001";
                case 'O': return "01110100011000110001100011000101110";
                case 'P': return "11110100011000111110100001000010000";
                case 'Q': return "01110100011000110001101011001001101";
                case 'R': return "11110100011000111110101001001010001";
                case 'S': return "01111100001000001110000010000111110";
                case 'T': return "11111001000010000100001000010000100";
                case 'U': return "10001100011000110001100011000101110";
                case 'V': return "10001100011000110001100010101000100";
                case 'W': return "10001100011000110101101011101110001";
                case 'X': return "10001100010101000100010101000110001";
                case 'Y': return "10001100010101000100001000010000100";
                case ' ': return "00000000000000000000000000000000000";
                case '.': return "00000000000000000000000000000001100";
                case ':': return "00000001100011000000001100011000000";
                case '+': return "00000001000010011111001000010000000";
                case '/': return "00001000100010000100010000100010000";
                case '-': return "00000000000000011111000000000000000";
                default: return "00000000000000000000000000000000000";
            }
        }
    }
}
