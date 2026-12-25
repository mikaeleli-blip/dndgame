using UnityEngine;

namespace Adventure.Characters.UI
{
    /// <summary>
    /// How wide a text will be, without a panel: the wings choose their layout before anything is on screen.
    /// The tables are the advance widths of the shipped fonts, space to ~, in 1/200 of the font size.
    /// </summary>
    public static class LegendText
    {
        /// <summary>Grenze-900.</summary>
        public static readonly byte[] Black =
        {
            34, 65, 80, 109, 108, 173, 126, 41, 60, 60, 66, 118, 51, 62, 49, 81, 108, 87, 99, 90, 102, 93, 99, 87, 96, 99, 49, 49, 114, 114, 114, 106,
            195, 133, 119, 99, 123, 112, 104, 120, 139, 72, 69, 134, 105, 171, 134, 122, 116, 122, 125, 93, 118, 135, 130, 195, 137, 119, 103, 60, 70, 60, 109, 82,
            47, 101, 99, 80, 101, 89, 66, 94, 102, 56, 53, 102, 53, 150, 105, 102, 102, 100, 79, 80, 73, 105, 94, 145, 100, 94, 85, 69, 50, 69, 122,
        };

        /// <summary>Grenze-800.</summary>
        public static readonly byte[] Heading =
        {
            33, 62, 76, 110, 106, 175, 124, 39, 58, 58, 66, 120, 49, 62, 47, 79, 106, 84, 96, 87, 99, 90, 96, 85, 93, 96, 47, 47, 114, 115, 114, 101,
            188, 129, 115, 98, 121, 108, 101, 117, 136, 70, 67, 128, 102, 168, 131, 120, 113, 120, 121, 92, 113, 132, 126, 189, 130, 116, 102, 57, 68, 57, 108, 85,
            45, 99, 97, 78, 99, 88, 63, 92, 100, 54, 51, 99, 51, 148, 103, 100, 99, 98, 75, 79, 69, 103, 91, 141, 97, 92, 83, 67, 48, 67, 120,
        };

        /// <summary>Grenze-600.</summary>
        public static readonly byte[] Line =
        {
            33, 57, 69, 111, 102, 180, 120, 35, 54, 54, 65, 123, 46, 64, 43, 75, 104, 77, 89, 81, 92, 85, 92, 82, 88, 92, 43, 43, 115, 118, 115, 90,
            173, 122, 109, 94, 118, 102, 95, 112, 130, 66, 64, 118, 97, 163, 125, 115, 107, 115, 113, 90, 105, 125, 118, 176, 118, 110, 99, 53, 64, 53, 106, 92,
            41, 94, 93, 73, 95, 84, 58, 89, 98, 50, 47, 93, 49, 143, 99, 95, 95, 93, 69, 76, 63, 98, 86, 133, 89, 86, 81, 62, 45, 62, 117,
        };

        /// <summary>AlegreyaSans-500.</summary>
        public static readonly byte[] Body =
        {
            32, 52, 62, 106, 87, 167, 140, 36, 58, 61, 76, 96, 46, 61, 46, 57, 105, 73, 99, 87, 99, 86, 95, 84, 96, 95, 46, 46, 96, 96, 96, 67,
            167, 117, 111, 104, 130, 99, 89, 120, 138, 56, 64, 113, 85, 158, 138, 128, 107, 129, 114, 97, 99, 126, 115, 179, 121, 108, 107, 58, 57, 58, 86, 89,
            78, 94, 104, 77, 104, 93, 63, 98, 105, 50, 55, 94, 51, 161, 104, 98, 103, 103, 67, 75, 65, 103, 87, 137, 89, 87, 83, 58, 62, 58, 96,
        };

        /// <summary>AlegreyaSans-700.</summary>
        public static readonly byte[] Bold =
        {
            30, 53, 71, 110, 90, 171, 142, 41, 59, 60, 77, 96, 46, 61, 46, 57, 104, 75, 100, 88, 101, 88, 96, 85, 99, 96, 46, 46, 96, 96, 96, 68,
            169, 120, 116, 103, 131, 102, 91, 120, 139, 59, 67, 117, 87, 159, 139, 129, 111, 130, 118, 100, 101, 128, 117, 181, 125, 112, 109, 59, 57, 59, 88, 89,
            78, 96, 105, 77, 105, 94, 66, 100, 107, 52, 57, 99, 53, 161, 106, 99, 104, 104, 70, 77, 68, 104, 89, 140, 92, 89, 85, 59, 61, 59, 96,
        };

        /// <summary>Of the font size; the Grenze cuts have tall lines.</summary>
        public static float LineHeight(byte[] font) => font == Body || font == Bold ? 1.2f : 1.48f;

        /// <summary>The widest line of the text.</summary>
        public static float Width(byte[] font, string text, float size)
        {
            int sum = 0, widest = 0;
            foreach (char c in text ?? "")
            {
                sum = c == '\n' ? 0 : sum + (c >= ' ' && c <= '~' ? font[c - ' '] : 120); // others: as wide as a wide letter
                widest = Mathf.Max(widest, sum);
            }
            return widest * size / 200f;
        }

        /// <summary>The largest size, up to max, at which the text fits; never under min.</summary>
        public static float Fit(byte[] font, string text, float width, float max, float min)
        {
            float full = Width(font, text, max);
            return full <= width ? max : Mathf.Max(min, Mathf.Floor(max * width / full * 2) / 2);
        }

        /// <summary>Lines the words take when they wrap at spaces.</summary>
        public static int Lines(byte[] font, string text, float width, float size)
        {
            int lines = 0;
            foreach (var paragraph in (text ?? "").Split('\n'))
            {
                lines++;
                float x = 0, space = Width(font, " ", size);
                foreach (var word in paragraph.Split(' '))
                {
                    float w = Width(font, word, size);
                    if (x > 0 && x + w > width) { lines++; x = 0; }
                    x += w + space;
                }
            }
            return lines;
        }
    }
}
