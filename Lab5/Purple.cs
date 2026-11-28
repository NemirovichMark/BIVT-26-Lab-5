using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Purple
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer;

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            answer = new int[columns];

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    if (matrix[row, col] < 0)
                        answer[col]++;
                }
            }

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                int minI = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, minI] > matrix[i, j])
                    {
                        minI = j;
                    }
                }
                int min = matrix[i, minI];
                for (int j = minI; j > 0; j--)
                {
                    matrix[i, j] = matrix[i, j - 1];
                }
                matrix[i, 0] = min;
            }

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer;

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            answer = new int[rows, columns + 1];

            for (int row = 0; row < rows; row++)
            {
                int maxCol = 0;
                for (int col = 1; col < columns; col++)
                {
                    if (matrix[row, col] > matrix[row, maxCol])
                        maxCol = col;
                }

                for (int col = 0; col <= maxCol; col++)
                    answer[row, col] = matrix[row, col];

                answer[row, maxCol + 1] = matrix[row, maxCol];

                for (int col = maxCol + 1; col < columns; col++)
                    answer[row, col + 1] = matrix[row, col];
            }

            return answer;
        }
        public void Task4(int[,] matrix)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                int max = matrix[i, 0];
                int maxI = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxI = j;
                    }
                }
                int sum = 0;
                int c = 0;
                for (int j = maxI + 1; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        c++;
                    }
                }
                if (c == 0)
                {
                    continue;
                }
                int mid = sum / c;
                for (int j = 0; j < maxI; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = mid;
                    }
                }
            }

        }
        public void Task5(int[,] matrix, int k)
        {

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            if (k < 0 || k >= columns)
                return;

            int[] maxima = new int[rows];
            for (int row = 0; row < rows; row++)
            {
                int maximum = matrix[row, 0];
                for (int col = 1; col < columns; col++)
                    maximum = Math.Max(maximum, matrix[row, col]);

                maxima[row] = maximum;
            }

            for (int row = 0; row < rows; row++)
                matrix[row, k] = maxima[rows - 1 - row];

        }
        public void Task6(int[,] matrix, int[] array)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (array.Length != m)
            {
                return;
            }
            for (int i = 0; i < m; i++)
            {
                int max = matrix[0, i];
                int maxN = 0;
                for (int j = 1; j < n; j++)
                {
                    if (matrix[j, i] > max)
                    {
                        max = matrix[j, i];
                        maxN = j;
                    }
                }
                if (array[i] > max)
                {
                    matrix[maxN, i] = array[i];
                }
            }

        }
        public void Task7(int[,] matrix)
        {

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            if (rows < 2)
                return;

            int[] minima = new int[rows];
            int[] rowOrder = new int[rows];
            for (int row = 0; row < rows; row++)
            {
                minima[row] = matrix[row, 0];
                for (int col = 1; col < columns; col++)
                    minima[row] = Math.Min(minima[row], matrix[row, col]);

                rowOrder[row] = row;
            }

            for (int index = 1; index < rows; index++)
            {
                int currentRow = rowOrder[index];
                int position = index;
                while (position > 0 && minima[currentRow] > minima[rowOrder[position - 1]])
                {
                    rowOrder[position] = rowOrder[position - 1];
                    position--;
                }

                rowOrder[position] = currentRow;
            }

            int[,] sorted = new int[rows, columns];
            for (int row = 0; row < rows; row++)
            {
                int sourceRow = rowOrder[row];
                for (int col = 0; col < columns; col++)
                    sorted[row, col] = matrix[sourceRow, col];
            }

            Array.Copy(sorted, matrix, matrix.Length);

        }
        public int[] Task8(int[,] matrix)
        {
            int[] answer;

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m)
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

            return answer;
        }
        public void Task9(int[,] matrix, int k)
        {

            int size = matrix.GetLength(0);
            if (size != matrix.GetLength(1) || k < 0 || k >= size)
                return;

            int maxRow = 0;
            int maxCol = 0;
            long maxMagnitude = Math.Abs((long)matrix[0, 0]);
            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    long magnitude = Math.Abs((long)matrix[row, col]);
                    if (magnitude > maxMagnitude)
                    {
                        maxMagnitude = magnitude;
                        maxRow = row;
                        maxCol = col;
                    }
                }
            }

            int rowStep = Math.Sign(k - maxRow);
            for (int col = 0; col < size; col++)
            {
                int value = matrix[maxRow, col];
                for (int row = maxRow; row != k; row += rowStep)
                    matrix[row, col] = matrix[row + rowStep, col];

                matrix[k, col] = value;
            }

            int colStep = Math.Sign(k - maxCol);
            for (int row = 0; row < size; row++)
            {
                int value = matrix[row, maxCol];
                for (int col = maxCol; col != k; col += colStep)
                    matrix[row, col] = matrix[row, col + colStep];

                matrix[row, k] = value;
            }

        }
        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer;

            int rows = A.GetLength(0);
            int commonLength = A.GetLength(1);
            int columns = B.GetLength(1);
            if (commonLength != B.GetLength(0))
                return null!;

            answer = new int[rows, columns];
            for (int cell = 0; cell < answer.Length; cell++)
            {
                int row = cell / columns;
                int col = cell % columns;
                int sum = 0;
                for (int i = 0; i < commonLength; i++)
                    sum += A[row, i] * B[i, col];

                answer[row, col] = sum;
            }

            return answer;
        }
        public int[][] Task11(int[,] matrix)
        {
            int[][] answer;

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n][];
            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0) count++;
                }
                answer[i] = new int[count];
                int pos = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0) answer[i][pos++] = matrix[i, j];
                }
            }

            return answer;
        }
        public int[,] Task12(int[][] array)
        {
            int[,] answer;

            long count = 0;
            foreach (int[] row in array)
                count += row.Length;

            int size = (int)Math.Ceiling(Math.Sqrt(count));
            answer = new int[size, size];

            int targetRow = 0;
            int targetCol = 0;
            foreach (int[] row in array)
            {
                foreach (int value in row)
                {
                    answer[targetRow, targetCol] = value;
                    targetCol++;
                    if (targetCol == size)
                    {
                        targetRow++;
                        targetCol = 0;
                    }
                }
            }

            return answer;
        }
    }
}
