using System;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Purple
    {
        public int[] Task1(int[,] matrix)
        {
            if (matrix == null)
            {
                return null;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] answer = new int[cols];

            for (int j = 0; j < cols; j++)
            {
                int count = 0;
                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, j] < 0)
                    {
                        count++;
                    }
                }
                answer[j] = count;
            }

            return answer;
        }

        public void Task2(int[,] matrix)
        {
            if (matrix == null || matrix.GetLength(1) == 0)
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int min = matrix[i, 0];
                int minIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                        minIndex = j;
                    }
                }

                for (int j = minIndex; j > 0; j--)
                {
                    matrix[i, j] = matrix[i, j - 1];
                }
                matrix[i, 0] = min;
            }
        }

        public int[,] Task3(int[,] matrix)
        {
            if (matrix == null || matrix.GetLength(1) == 0)
            {
                return null;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] answer = new int[rows, cols + 1];

            for (int i = 0; i < rows; i++)
            {
                int max = matrix[i, 0];
                int maxIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxIndex = j;
                    }
                }

                for (int j = 0; j <= maxIndex; j++)
                {
                    answer[i, j] = matrix[i, j];
                }

                answer[i, maxIndex + 1] = max;

                for (int j = maxIndex + 1; j < cols; j++)
                {
                    answer[i, j + 1] = matrix[i, j];
                }
            }

            return answer;
        }

        public void Task4(int[,] matrix)
        {
            if (matrix == null || matrix.GetLength(1) == 0)
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int max = matrix[i, 0];
                int maxIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxIndex = j;
                    }
                }

                long sum = 0;
                int count = 0;

                for (int j = maxIndex + 1; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                    }
                }

                if (count > 0)
                {
                    int average = (int)(sum / count);

                    for (int j = 0; j < maxIndex; j++)
                    {
                        if (matrix[i, j] < 0)
                        {
                            matrix[i, j] = average;
                        }
                    }
                }
            }
        }

        public void Task5(int[,] matrix, int k)
        {
            if (matrix == null || matrix.GetLength(1) == 0 ||
                k < 0 || k >= matrix.GetLength(1))
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] maxValues = new int[rows];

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

                maxValues[rows - 1 - i] = max;
            }

            for (int i = 0; i < rows; i++)
            {
                matrix[i, k] = maxValues[i];
            }
        }

        public void Task6(int[,] matrix, int[] array)
        {
            if (matrix == null || array == null ||
                matrix.GetLength(0) == 0 || matrix.GetLength(1) == 0 ||
                array.Length != matrix.GetLength(1))
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                int max = matrix[0, j];
                int maxRow = 0;

                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxRow = i;
                    }
                }

                if (array[j] > max)
                {
                    matrix[maxRow, j] = array[j];
                }
            }
        }

        public void Task7(int[,] matrix)
        {
            if (matrix == null || matrix.GetLength(0) == 0 ||
                matrix.GetLength(1) == 0)
            {
                return;
            }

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

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (mins[j] < mins[j + 1])
                    {
                        int tempMin = mins[j];
                        mins[j] = mins[j + 1];
                        mins[j + 1] = tempMin;

                        for (int c = 0; c < cols; c++)
                        {
                            int temp = matrix[j, c];
                            matrix[j, c] = matrix[j + 1, c];
                            matrix[j + 1, c] = temp;
                        }
                    }
                }
            }
        }

        public int[] Task8(int[,] matrix)
        {
            if (matrix == null || matrix.GetLength(0) == 0 ||
                matrix.GetLength(0) != matrix.GetLength(1))
            {
                return null;
            }

            int n = matrix.GetLength(0);
            int[] answer = new int[2 * n - 1];
            int index = 0;

            for (int i = n - 1; i >= 0; i--)
            {
                int sum = 0;
                int row = i;
                int col = 0;

                while (row < n && col < n)
                {
                    sum += matrix[row, col];
                    row++;
                    col++;
                }

                answer[index] = sum;
                index++;
            }

            for (int j = 1; j < n; j++)
            {
                int sum = 0;
                int row = 0;
                int col = j;

                while (row < n && col < n)
                {
                    sum += matrix[row, col];
                    row++;
                    col++;
                }

                answer[index] = sum;
                index++;
            }

            return answer;
        }

        public void Task9(int[,] matrix, int k)
        {
            if (matrix == null || matrix.GetLength(0) == 0 ||
                matrix.GetLength(0) != matrix.GetLength(1) ||
                k < 0 || k >= matrix.GetLength(0))
            {
                return;
            }

            int n = matrix.GetLength(0);
            int maxRow = 0;
            int maxCol = 0;
            long maxAbs = -1;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    long value = Math.Abs((long)matrix[i, j]);
                    if (value > maxAbs)
                    {
                        maxAbs = value;
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            int[] temp = new int[n];

            if (maxRow < k)
            {
                for (int j = 0; j < n; j++)
                {
                    temp[j] = matrix[maxRow, j];
                }

                for (int i = maxRow; i < k; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        matrix[i, j] = matrix[i + 1, j];
                    }
                }

                for (int j = 0; j < n; j++)
                {
                    matrix[k, j] = temp[j];
                }
            }
            else if (maxRow > k)
            {
                for (int j = 0; j < n; j++)
                {
                    temp[j] = matrix[maxRow, j];
                }

                for (int i = maxRow; i > k; i--)
                {
                    for (int j = 0; j < n; j++)
                    {
                        matrix[i, j] = matrix[i - 1, j];
                    }
                }

                for (int j = 0; j < n; j++)
                {
                    matrix[k, j] = temp[j];
                }
            }

            if (maxCol < k)
            {
                for (int i = 0; i < n; i++)
                {
                    temp[i] = matrix[i, maxCol];
                }

                for (int j = maxCol; j < k; j++)
                {
                    for (int i = 0; i < n; i++)
                    {
                        matrix[i, j] = matrix[i, j + 1];
                    }
                }

                for (int i = 0; i < n; i++)
                {
                    matrix[i, k] = temp[i];
                }
            }
            else if (maxCol > k)
            {
                for (int i = 0; i < n; i++)
                {
                    temp[i] = matrix[i, maxCol];
                }

                for (int j = maxCol; j > k; j--)
                {
                    for (int i = 0; i < n; i++)
                    {
                        matrix[i, j] = matrix[i, j - 1];
                    }
                }

                for (int i = 0; i < n; i++)
                {
                    matrix[i, k] = temp[i];
                }
            }
        }

        public int[,] Task10(int[,] A, int[,] B)
        {
            if (A == null || B == null ||
                A.GetLength(1) != B.GetLength(0))
            {
                return null;
            }

            int rows = A.GetLength(0);
            int common = A.GetLength(1);
            int cols = B.GetLength(1);
            int[,] answer = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int sum = 0;
                    for (int p = 0; p < common; p++)
                    {
                        sum += A[i, p] * B[p, j];
                    }
                    answer[i, j] = sum;
                }
            }

            return answer;
        }

        public int[][] Task11(int[,] matrix)
        {
            if (matrix == null)
            {
                return null;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[][] answer = new int[rows][];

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
                int index = 0;

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][index] = matrix[i, j];
                        index++;
                    }
                }
            }

            return answer;
        }

        public int[,] Task12(int[][] array)
        {
            if (array == null)
            {
                return null;
            }

            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                {
                    count += array[i].Length;
                }
            }

            int size = 0;
            while (size * size < count)
            {
                size++;
            }

            int[,] answer = new int[size, size];
            int index = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                {
                    for (int j = 0; j < array[i].Length; j++)
                    {
                        answer[index / size, index % size] = array[i][j];
                        index++;
                    }
                }
            }

            return answer;
        }
    }
}
