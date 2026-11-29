using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Purple
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        answer[j]++;
                    }
                }
            }
            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                int minIndex = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < matrix[i, minIndex])
                    {
                        minIndex = j;
                    }
                }
                int min = matrix[i, minIndex];
                for (int j = minIndex; j > 0; j--)
                {
                    matrix[i, j] = matrix[i, j - 1];
                }
                matrix[i, 0] = min;
            }
            // end

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows, cols + 1];
            for (int i = 0; i < rows; i++)
            {
                int maxIndex = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }
                for (int j = 0; j <= maxIndex; j++)
                {
                    answer[i, j] = matrix[i, j];
                }
                answer[i, maxIndex + 1] = matrix[i, maxIndex];
                for (int j = maxIndex + 1; j < cols; j++)
                {
                    answer[i, j + 1] = matrix[i, j];
                }
            }
            // end

            return answer;
        }
        public void Task4(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                int maxIndex = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }
                int sum = 0;
                int count = 0;
                for (int j = maxIndex + 1; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                    }
                }
                if (count == 0)
                {
                    continue;
                }
                int average = sum / count;
                for (int j = 0; j < maxIndex; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = average;
                    }
                }
            }
            // end

        }
        public void Task5(int[,] matrix, int k)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (k < 0 || k >= cols)
            {
                return;
            }
            int[] maxes = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                int max = matrix[i, 0];
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                    }
                }
                maxes[i] = max;
            }
            for (int i = 0; i < rows; i++)
            {
                matrix[i, k] = maxes[rows - 1 - i];
            }
            // end

        }
        public void Task6(int[,] matrix, int[] array)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (array == null || array.Length != cols)
            {
                return;
            }
            for (int j = 0; j < cols; j++)
            {
                int maxIndex = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > matrix[maxIndex, j])
                    {
                        maxIndex = i;
                    }
                }
                if (array[j] > matrix[maxIndex, j])
                {
                    matrix[maxIndex, j] = array[j];
                }
            }
            // end

        }
        public void Task7(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] mins = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                int min = matrix[i, 0];
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                    }
                }
                mins[i] = min;
            }
            for (int i = 1; i < rows; i++)
            {
                int pos = i;
                while (pos > 0 && mins[pos - 1] < mins[pos])
                {
                    int tempMin = mins[pos - 1];
                    mins[pos - 1] = mins[pos];
                    mins[pos] = tempMin;
                    for (int j = 0; j < cols; j++)
                    {
                        int temp = matrix[pos - 1, j];
                        matrix[pos - 1, j] = matrix[pos, j];
                        matrix[pos, j] = temp;
                    }
                    pos--;
                }
            }
            // end

        }
        public int[] Task8(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
            {
                return null;
            }
            answer = new int[2 * n - 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    answer[j - i + n - 1] += matrix[i, j];
                }
            }
            // end

            return answer;
        }
        public void Task9(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1) || k < 0 || k >= n)
            {
                return;
            }
            int maxRow = 0;
            int maxCol = 0;
            int maxAbs = matrix[0, 0] < 0 ? -matrix[0, 0] : matrix[0, 0];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    int abs = matrix[i, j] < 0 ? -matrix[i, j] : matrix[i, j];
                    if (abs > maxAbs)
                    {
                        maxAbs = abs;
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }
            int[] rowOrder = new int[n];
            int[] colOrder = new int[n];
            int rowIdx = 0;
            int colIdx = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == k)
                {
                    rowOrder[i] = maxRow;
                    colOrder[i] = maxCol;
                    continue;
                }
                if (rowIdx == maxRow)
                {
                    rowIdx++;
                }
                if (colIdx == maxCol)
                {
                    colIdx++;
                }
                rowOrder[i] = rowIdx;
                colOrder[i] = colIdx;
                rowIdx++;
                colIdx++;
            }
            int[,] result = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    result[i, j] = matrix[rowOrder[i], colOrder[j]];
                }
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = result[i, j];
                }
            }
            // end

        }
        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer = null;

            // code here
            if (A == null || B == null)
            {
                return null;
            }
            int n = A.GetLength(0);
            int m = A.GetLength(1);
            int q = B.GetLength(1);
            if (m != B.GetLength(0))
            {
                return null;
            }
            answer = new int[n, q];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < q; j++)
                {
                    int sum = 0;
                    for (int t = 0; t < m; t++)
                    {
                        sum += A[i, t] * B[t, j];
                    }
                    answer[i, j] = sum;
                }
            }
            // end

            return answer;
        }
        public int[][] Task11(int[,] matrix)
        {
            int[][] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows][];
            for (int i = 0; i < rows; i++)
            {
                int count = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        count++;
                    }
                }
                answer[i] = new int[count];
                int pos = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][pos] = matrix[i, j];
                        pos++;
                    }
                }
            }
            // end

            return answer;
        }
        public int[,] Task12(int[][] array)
        {
            int[,] answer = null;

            // code here
            if (array == null)
            {
                return null;
            }
            int total = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                {
                    total += array[i].Length;
                }
            }
            int size = 0;
            while (size * size < total)
            {
                size++;
            }
            answer = new int[size, size];
            int pos = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == null)
                {
                    continue;
                }
                for (int j = 0; j < array[i].Length; j++)
                {
                    answer[pos / size, pos % size] = array[i][j];
                    pos++;
                }
            }
            // end

            return answer;
        }
    }
}
