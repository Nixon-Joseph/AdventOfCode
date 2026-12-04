namespace AdventOfCode.Puzzles._2026.Day4
{
    public class Solution1 : SolutionBase
    {
        protected override object DoSolve()
        {
            var barcodes = ReadInputFromFile();
            var instructionSum = 0;
            foreach (var barcode in barcodes)
            {
                Console.WriteLine($"Processing barcode: {barcode}");
                if (_notJustQs.IsMatch(barcode))
                {
                    // If there is one with only one color and the rest are '?', it only needs one instruction
                    var uniqueBarcodeValues = barcode.Replace("?", "").Distinct().ToList();
                    if (uniqueBarcodeValues.Count == 1)
                    {
                        Console.WriteLine($"Unique barcode values count is 1, adding 1 to instruction sum");
                        instructionSum += 1;
                    }
                    else
                    {
                        var instructionsCount = barcode.Length;
                        string testString = barcode;
                        var testStringIteration = 1;
                        do
                        {
                            if (uniqueBarcodeValues.Count > testStringIteration)
                            {
                                Console.WriteLine($"Skipping iteration {testStringIteration} because uniqueBarcodeValues.Count < testStringIteration");
                                testStringIteration++;
                                continue;
                            }
                            testString = barcode.Substring(0, testStringIteration++);
                            Console.WriteLine($"Testing substring of length {testString.Length}: {testString}");
                            var valid = true;
                            for (int bi = 0; bi < barcode.Length; bi++)
                            {
                                if (barcode[bi] == '?')
                                {
                                    continue;
                                }
                                var ti = bi % testString.Length;
                                if (barcode[bi] != testString[ti])
                                {
                                    if (testString[ti] == '?')
                                    {
                                        Console.WriteLine($"Replacing '?' at position {ti} in testString with {barcode[bi]}");
                                        testString = testString.Remove(ti, 1).Insert(ti, barcode[bi].ToString());
                                        Console.WriteLine($"Updated testString: {testString}");
                                    }
                                    else
                                    {
                                        valid = false;
                                        break;
                                    }
                                }
                            }
                            if (valid)
                            {
                                Console.WriteLine($"Valid substring found: {testString}");
                                instructionsCount = testString.Length;
                                break;
                            }
                        }
                        while (testString.Length <= barcode.Length);
                        Console.WriteLine($"Adding {instructionsCount} to instruction sum");
                        instructionSum += instructionsCount;
                    }
                }
                else // all ? means it only needs one instruction
                {
                    instructionSum += 1;
                }
            }
            return instructionSum;
        }
    }
}
