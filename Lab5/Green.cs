using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Green
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows];
            for (int row = 0; row < rows; row++)
            {
                int minCol = 0;
                for (int col = 1; col < cols; col++)
                {
                    if (matrix[row, col] < matrix[row, minCol])
                        minCol = col;
                }
                answer[row] = minCol;
            }
            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int row = 0; row < rows; row++)
            {
                int maxCol = 0;
                for (int col = 1; col < cols; col++)
                {
                    if (matrix[row, col] > matrix[row, maxCol])
                        maxCol = col;
                }

                int maximum = matrix[row, maxCol];
                if (maximum == 0) continue;
                for (int col = 0; col < maxCol; col++)
                {
                    if (matrix[row, col] < 0)
                        matrix[row, col] = (int)Math.Floor((double)matrix[row, col] / maximum);
                }
            }
            // end

        }
        public void Task3(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1) || k < 0 || k >= n) return;

            int maxIndex = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxIndex, maxIndex])
                    maxIndex = i;
            }
            if (maxIndex == k) return;
            for (int row = 0; row < n; row++)
            {
                int temp = matrix[row, k];
                matrix[row, k] = matrix[row, maxIndex];
                matrix[row, maxIndex] = temp;
            }
                // end

            }
        public void Task4(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1)) return;

            int maxIndex = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxIndex, maxIndex])
                    maxIndex = i;
            }
            for (int i = 0; i < n; i++)
            {
                int temp = matrix[maxIndex, i];
                matrix[maxIndex, i] = matrix[i, maxIndex];
                matrix[i, maxIndex] = temp;
            }
            // end

        }
        public int[,] Task5(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int removedRow = 0;
            long maxSum = -1;
            for (int row = 0; row < rows; row++)
            {
                long sum = 0;
                for (int col = 0; col < cols; col++)
                {
                    if (matrix[row, col] > 0)
                        sum += matrix[row, col];
                }
                if (sum > maxSum)
                {
                    maxSum = sum;
                    removedRow = row;
                }
            }

            answer = new int[rows - 1, cols];
            int targetRow = 0;
            for (int row = 0; row < rows; row++)
            {
                if (row == removedRow) continue;
                for (int col = 0; col < cols; col++)
                    answer[targetRow, col] = matrix[row, col];
                targetRow++;
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int minRow = 0, maxRow = 0;
            int minCount = cols, maxCount = -1;
            for (int row = 0; row < rows; row++)
            {
                int count = 0;
                for (int col = 0; col < cols; col++)
                {
                    if (matrix[row, col] < 0) count++;
                }

                if (count < minCount)
                {
                    minCount = count;
                    minRow = row;
                }
                if (count > maxCount)
                {
                    maxCount = count;
                    maxRow = row;
                }
            }

            if (minRow == maxRow) return;
            for (int col = 0; col < cols; col++)
            {
                int temp = matrix[minRow, col];
                matrix[minRow, col] = matrix[maxRow, col];
                matrix[maxRow, col] = temp;
            }
            // end

        }
        public int[,] Task7(int[,] matrix, int[] array)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (array.Length != rows)
                return (int[,])matrix.Clone();

            int minimum = matrix[0, 0];
            int minCol = 0;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (matrix[row, col] < minimum)
                    {
                        minimum = matrix[row, col];
                        minCol = col;
                    }
                }
            }

            answer = new int[rows, cols + 1];
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col <= minCol; col++)
                    answer[row, col] = matrix[row, col];
                answer[row, minCol + 1] = array[row];
                for (int col = minCol + 1; col < cols; col++)
                    answer[row, col + 1] = matrix[row, col];
            }
            // end

            return answer;
        }
        public void Task8(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int col = 0; col < cols; col++)
            {
                int positive = 0, negative = 0, maxRow = 0;
                for (int row = 0; row < rows; row++)
                {
                    if (matrix[row, col] > 0) positive++;
                    if (matrix[row, col] < 0) negative++;
                    if (matrix[row, col] > matrix[maxRow, col])
                        maxRow = row;
                }

                if (positive > negative) matrix[maxRow, col] = 0;
                if (negative > positive) matrix[maxRow, col] = maxRow;
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1)) return;

            for (int i = 0; i < n; i++)
            {
                matrix[0, i] = 0;
                matrix[n - 1, i] = 0;
                matrix[i, 0] = 0;
                matrix[i, n - 1] = 0;
            }
            // end

        }
        public (int[] A, int[] B) Task10(int[,] matrix)
        {
            int[] A = null, B = null;

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1)) return (A, B);

            A = new int[(int)((long)n * (n + 1) / 2)];
            B = new int[(int)((long)n * (n - 1) / 2)];
            int upper = 0, lower = 0;
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < n; col++)
                {
                    if (col >= row)
                        A[upper++] = matrix[row, col];
                    else
                        B[lower++] = matrix[row, col];
                }
            }
            // end

            return (A, B);
        }
        public void Task11(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int col = 0; col < cols; col++)
            {
                bool descending = col % 2 == 0;
                for (int row = 1; row < rows; row++)
                {
                    int value = matrix[row, col];
                    int pos = row;
                    while (pos > 0 && (descending ? matrix[pos - 1, col] < value
                                                  : matrix[pos - 1, col] > value))
                    {
                        matrix[pos, col] = matrix[pos - 1, col];
                        pos--;
                    }
                    matrix[pos, col] = value;
                }
            }
            // end

        }
        public void Task12(int[][] array)
        {

            // code here
            long[] sums = new long[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                foreach (int value in array[i])
                    sums[i] += value;
            }

            // Сортировка вставками сохраняет порядок строк с равными длинами и суммами.
            for (int i = 1; i < array.Length; i++)
            {
                int[] row = array[i];
                long sum = sums[i];
                int pos = i;
                while (pos > 0)
                {
                    int[] previous = array[pos - 1];
                    if (previous.Length > row.Length ||
                        (previous.Length == row.Length && sums[pos - 1] >= sum))
                        break;

                    array[pos] = previous;
                    sums[pos] = sums[pos - 1];
                    pos--;
                }
                array[pos] = row;
                sums[pos] = sum;
            }
            // end

        }
    }
}