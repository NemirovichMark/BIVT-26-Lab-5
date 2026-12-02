using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;

namespace Lab5
{
    public class Blue
    {
        public double[] Task1(int[,] matrix)
        {
            double[] answer = null;

            // code here
            double[] averages = new double[matrix.GetLength(0)];
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                double positiveCount = 0;
                double positiveSum = 0;
                double average = 0;
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    if (matrix[row, col] > 0)
                    {
                        positiveSum += matrix[row, col];
                        positiveCount++;
                    }
                }

                if (positiveSum != 0)
                {
                    average = positiveSum / positiveCount;
                    averages[row] = average;
                }
                else
                {
                    average = 0;
                    averages[row] = average;
                }
            }
            answer = averages;
            // end

            return answer;
        }
        public int[,] Task2(int[,] matrix)
        {
            int[,] answer = null;

            // code here

            int[,] reduced = new int[matrix.GetLength(0) - 1, matrix.GetLength(1) - 1];
            int maxRow = 0, maxCol = 0;
            int maxValue = int.MinValue;

            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    if (matrix[row, col] > maxValue)
                    {
                        maxValue = matrix[row, col];
                        maxRow = row;
                        maxCol = col;
                    }
                }
            }
            for (int row = 0, newRow = 0; row < matrix.GetLength(0); row++)
            {
                if (row == maxRow)
                    continue;
                for (int col = 0, newCol = 0; col < matrix.GetLength(1); col++)
                {
                    if (col == maxCol)
                        continue;

                    reduced[newRow, newCol] = matrix[row, col];
                    newCol++;
                }
                newRow++;
            }
            answer = reduced;
            // end

            return answer;
        }
        public void Task3(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int row = 0; row < rows; row++)
            {
                int rowMax = int.MinValue;
                int rowMaxIndex = 0;

                for (int col = 0; col < cols; col++)
                {
                    if (matrix[row, col] > rowMax)
                    {
                        rowMax = matrix[row, col];
                        rowMaxIndex = col;
                    }
                }
                for (int col = rowMaxIndex; col < cols - 1; col++)
                {
                    matrix[row, col] = matrix[row, col + 1];
                }
                matrix[row, cols - 1] = rowMax;
            }
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] extended = new int[rows, cols + 1];
            for (int row = 0; row < rows; row++)
            {
                int rowMax = int.MinValue;

                for (int col = 0; col < cols; col++)
                {
                    if (matrix[row, col] > rowMax)
                    {
                        rowMax = matrix[row, col];
                    }

                    extended[row, col] = matrix[row, col];
                }
                extended[row, cols] = matrix[row, cols - 1];
                extended[row, cols - 1] = rowMax;
            }
            answer = extended;
            // end

            return answer;
        }
        public int[] Task5(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int oddCount = 0;
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    if ((row + col) % 2 != 0)
                    {
                        oddCount++;
                    }
                }
            }

            int[] collected = new int[oddCount];

            for (int row = 0, pos = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    if ((row + col) % 2 != 0)
                    {
                        collected[pos] = matrix[row, col];
                        pos++;
                    }
                }
            }
            if (oddCount > 0)
            {
                answer = collected;
            }
            else
            {
                return answer;
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix, int k)
        {

            // code here
            int diagMaxIndex = 0;
            if (matrix.GetLength(0) != matrix.GetLength(1))
            { return; }
            if (k < 0 || k > (matrix.GetLength(0) - 1))
            { return; }
            int size = matrix.GetLength(0);
            int diagMax = int.MinValue;
            for (int i = 0; i < size; i++)
            {
                if (matrix[i, i] > diagMax)
                {
                    diagMax = matrix[i, i];
                    diagMaxIndex = i;
                }
            }
            int negativeRow = -1;
            for (int i = 0; i < size; i++)
            {
                if (matrix[i, k] < 0)
                {
                    negativeRow = i;
                    break;
                }
            }
            if (negativeRow == -1 || diagMaxIndex == negativeRow)
            {
                return;
            }
            for (int i = 0; i < size; i++)
            {
                int buffer = matrix[diagMaxIndex, i];
                matrix[diagMaxIndex, i] = matrix[negativeRow, i];
                matrix[negativeRow, i] = buffer;
            }
            // end

        }
        public void Task7(int[,] matrix, int[] array)
        {

            // code here
            if (matrix.GetLength(1) < 2 || array.Length != matrix.GetLength(1))
            {
                return;
            }
            int targetRow = 0;
            int maxValue = int.MinValue;
            for (int col = matrix.GetLength(1) - 2; col < matrix.GetLength(1) - 1; col++)
            {
                for (int row = 0; row < matrix.GetLength(0); row++)
                {
                    if (matrix[row, col] > maxValue)
                    {
                        targetRow = row;
                        maxValue = matrix[row, col];
                    }
                }
            }
            for (int col = 0; col < matrix.GetLength(1); col++)
            {
                matrix[targetRow, col] = array[col];
            }
            // end

        }
        public void Task8(int[,] matrix)
        {

            // code here
            int cols = matrix.GetLength(1);
            int rows = matrix.GetLength(0);
            for (int col = 0; col < cols; col++)
            {
                int colMax = matrix[0, col];
                int colMaxRow = 0;

                for (int row = 1; row < rows; row++)
                {
                    if (matrix[row, col] > colMax)
                    {
                        colMax = matrix[row, col];
                        colMaxRow = row;
                    }
                }
                if (colMaxRow < rows / 2)
                {
                    int tailSum = 0;
                    for (int row = colMaxRow + 1; row < rows; row++)
                    {
                        tailSum += matrix[row, col];
                    }
                    matrix[0, col] = tailSum;
                }
            }

            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);


            for (int row = 0; row + 1 < rows; row += 2)
            {
                int firstMaxCol = 0;
                int secondMaxCol = 0;
                for (int col = 1; col < cols; col++)
                {
                    if (matrix[row, col] > matrix[row, firstMaxCol])
                    {
                        firstMaxCol = col;
                    }
                }
                for (int col = 1; col < cols; col++)
                {
                    if (matrix[row + 1, col] > matrix[row + 1, secondMaxCol])
                    {
                        secondMaxCol = col;
                    }
                }
                int buffer = matrix[row, firstMaxCol];
                matrix[row, firstMaxCol] = matrix[row + 1, secondMaxCol];
                matrix[row + 1, secondMaxCol] = buffer;
            }
            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows != cols || cols == 0)
            {
                return;
            }
            int diagMaxIndex = 0;
            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, i] > matrix[diagMaxIndex, diagMaxIndex])
                {
                    diagMaxIndex = i;
                }
            }
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (row < diagMaxIndex && col > row)
                    {
                        matrix[row, col] = 0;
                    }
                }
            }
            // end

        }
        public void Task11(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int pass = 0; pass < rows - 1; pass++)
            {
                for (int row = 0; row < rows - 1 - pass; row++)
                {
                    int currentPositive = 0;
                    int nextPositive = 0;
                    for (int col = 0; col < cols; col++)
                    {
                        if (matrix[row, col] > 0)
                        {
                            currentPositive++;
                        }
                    }
                    for (int col = 0; col < cols; col++)
                    {
                        if (matrix[row + 1, col] > 0)
                        {
                            nextPositive++;
                        }
                    }
                    if (currentPositive < nextPositive)
                    {
                        for (int col = 0; col < cols; col++)
                        {
                            (matrix[row, col], matrix[row + 1, col]) = (matrix[row + 1, col], matrix[row, col]);
                        }
                    }
                }
            }
            // end

        }
        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;

            // code here
            int rowCount = array.Length;
            double totalCount = 0;
            double totalSum = 0;
            for (int r = 0; r < rowCount; r++)
            {
                if (array[r] == null || array[r].Length == 0)
                {
                    continue;
                }
                for (int c = 0; c < array[r].Length; c++)
                {
                    totalCount++;
                    totalSum += array[r][c];
                }
            }

            if (totalCount == 0)
            {
                return null;
            }
            double overallAverage = totalSum / totalCount;
            int suitableRows = 0;
            for (int r = 0; r < rowCount; r++)
            {
                if (array[r] == null || array[r].Length == 0)
                {
                    continue;
                }
                double rowCount2 = 0;
                double rowSum = 0;
                for (int c = 0; c < array[r].Length; c++)
                {
                    rowSum += array[r][c];
                    rowCount2++;
                }
                double rowAverage = rowSum / rowCount2;
                if (rowAverage >= overallAverage)
                {
                    suitableRows++;
                }
            }
            int[][] filtered = new int[suitableRows][];
            for (int r = 0, outIndex = 0; r < rowCount; r++)
            {
                if (array[r] == null || array[r].Length == 0)
                {
                    continue;
                }
                double rowCount2 = 0;
                double rowSum = 0;
                for (int c = 0; c < array[r].Length; c++)
                {
                    rowSum += array[r][c];
                    rowCount2++;
                }
                double rowAverage = rowSum / rowCount2;
                if (rowAverage >= overallAverage)
                {
                    filtered[outIndex] = new int[array[r].Length];
                    for (int c = 0; c < array[r].Length; c++)
                    {
                        filtered[outIndex][c] = array[r][c];
                    }
                    outIndex++;
                }
            }

            answer = filtered;
            // end

            return answer;
        }
    }
}
