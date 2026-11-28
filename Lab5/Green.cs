using System;

public static class Green
{
    public static int[] Task1(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[] result = new int[rows];
        for (int i = 0; i < rows; i++)
        {
            int minVal = matrix[i, 0];
            int minIdx = 0;
            for (int j = 1; j < cols; j++)
            {
                if (matrix[i, j] < minVal)
                {
                    minVal = matrix[i, j];
                    minIdx = j;
                }
            }
            result[i] = minIdx;
        }
        return result;
    }

    public static void Task2(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        for (int i = 0; i < rows; i++)
        {
            int maxVal = matrix[i, 0];
            int maxIdx = 0;
            for (int j = 1; j < cols; j++)
            {
                if (matrix[i, j] > maxVal)
                {
                    maxVal = matrix[i, j];
                    maxIdx = j;
                }
            }
            if (maxVal != 0)
            {
                for (int j = 0; j < maxIdx; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = matrix[i, j] / maxVal;
                    }
                }
            }
        }
    }

    public static void Task3(int[,] matrix, int k)
    {
        int n = matrix.GetLength(0);
        int maxVal = matrix[0, 0];
        int maxCol = 0;
        for (int i = 1; i < n; i++)
        {
            if (matrix[i, i] > maxVal)
            {
                maxVal = matrix[i, i];
                maxCol = i;
            }
        }
        if (k != maxCol)
        {
            for (int i = 0; i < n; i++)
            {
                int temp = matrix[i, k];
                matrix[i, k] = matrix[i, maxCol];
                matrix[i, maxCol] = temp;
            }
        }
    }

    public static void Task4(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        int maxVal = matrix[0, 0];
        int maxRow = 0;
        int maxCol = 0;
        for (int i = 0; i < n; i++)
        {
            if (matrix[i, i] > maxVal)
            {
                maxVal = matrix[i, i];
                maxRow = i;
                maxCol = i;
            }
        }
        if (maxRow != 0)
        {
            for (int j = 0; j < n; j++)
            {
                int temp = matrix[0, j];
                matrix[0, j] = matrix[maxRow, j];
                matrix[maxRow, j] = temp;
            }
        }
        if (maxCol != 0)
        {
            for (int i = 0; i < n; i++)
            {
                int temp = matrix[i, 0];
                matrix[i, 0] = matrix[i, maxCol];
                matrix[i, maxCol] = temp;
            }
        }
    }

    public static int[,] Task5(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int maxSum = int.MinValue;
        int maxRowIdx = 0;
        for (int i = 0; i < rows; i++)
        {
            int currentSum = 0;
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] > 0) currentSum += matrix[i, j];
            }
            if (currentSum > maxSum)
            {
                maxSum = currentSum;
                maxRowIdx = i;
            }
        }
        if (maxSum <= 0) return matrix;
        int[,] newMatrix = new int[rows - 1, cols];
        int newRow = 0;
        for (int i = 0; i < rows; i++)
        {
            if (i == maxRowIdx) continue;
            for (int j = 0; j < cols; j++)
            {
                newMatrix[newRow, j] = matrix[i, j];
            }
            newRow++;
        }
        return newMatrix;
    }

    public static void Task6(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int minNeg = int.MaxValue;
        int maxNeg = int.MinValue;
        int minRow = 0;
        int maxRow = 0;
        for (int i = 0; i < rows; i++)
        {
            int count = 0;
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] < 0) count++;
            }
            if (count < minNeg) { minNeg = count; minRow = i; }
            if (count > maxNeg) { maxNeg = count; maxRow = i; }
        }
        if (minRow != maxRow)
        {
            for (int j = 0; j < cols; j++)
            {
                int temp = matrix[minRow, j];
                matrix[minRow, j] = matrix[maxRow, j];
                matrix[maxRow, j] = temp;
            }
        }
    }

    public static int[,] Task7(int[,] matrix, int[] array)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int minVal = matrix[0, 0];
        int minCol = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] < minVal)
                {
                    minVal = matrix[i, j];
                    minCol = j;
                }
            }
        }
        int[,] newMatrix = new int[rows, cols + 1];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols + 1; j++)
            {
                if (j <= minCol) newMatrix[i, j] = matrix[i, j];
                else if (j == minCol + 1) newMatrix[i, j] = array[i];
                else newMatrix[i, j] = matrix[i, j - 1];
            }
        }
        return newMatrix;
    }

    public static void Task8(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        for (int j = 0; j < cols; j++)
        {
            int posCount = 0;
            int negCount = 0;
            int maxVal = matrix[0, j];
            int maxRowIdx = 0;
            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, j] > 0) posCount++;
                else if (matrix[i, j] < 0) negCount++;
                if (matrix[i, j] > maxVal)
                {
                    maxVal = matrix[i, j];
                    maxRowIdx = i;
                }
            }
            if (posCount > negCount)
            {
                matrix[maxRowIdx, j] = 0;
            }
            else if (negCount > posCount)
            {
                matrix[maxRowIdx, j] = maxRowIdx;
            }
        }
    }

    public static void Task9(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n * n; i++)
        {
            int row = i / n;
            int col = i % n;
            if (row == 0 || row == n - 1 || col == 0 || col == n - 1)
            {
                matrix[row, col] = 0;
            }
        }
    }

    public static void Task10(int[,] matrix, out int[] a, out int[] b)
    {
        int n = matrix.GetLength(0);
        int size = n * (n + 1) / 2;
        a = new int[size];
        b = new int[size];
        int aIdx = 0;
        int bIdx = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = i; j < n; j++)
            {
                a[aIdx++] = matrix[i, j];
            }
        }
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                b[bIdx++] = matrix[i, j];
            }
        }
    }

    public static void Task11(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        for (int j = 0; j < cols; j++)
        {
            int[] temp = new int[rows];
            for (int i = 0; i < rows; i++) temp[i] = matrix[i, j];
            Array.Sort(temp);
            if (j % 2 != 0)
            {
                Array.Reverse(temp);
            }
            for (int i = 0; i < rows; i++) matrix[i, j] = temp[i];
        }
    }

    public static void Task12(int[][] array)
    {
        Array.Sort(array, (x, y) =>
        {
            if (x.Length != y.Length) return y.Length.CompareTo(x.Length);
            int sumX = 0;
            int sumY = 0;
            foreach (int item in x) sumX += item;
            foreach (int item in y) sumY += item;
            return sumY.CompareTo(sumX);
        });
    }
}
