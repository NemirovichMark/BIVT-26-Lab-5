using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Purple
    {
        public static int[] Task1(int[,] matrix)
        {
            if (matrix == null)
            {
                return null;
            }

            int[] answer = new int[matrix.GetLength(1)];

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        answer[j]++;
                    }
                }
            }
            return answer;
        }

        public void Task2(int[,] matrix)
        {
            if (matrix == null)
            {
                return;
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (matrix.GetLength(1) == 0)
                {
                    continue;
                }

                int minIndex = 0;
                for (int j = 1; j < matrix.GetLength(1); j++)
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
        }

        public int[,] Task3(int[,] matrix)
        {
            if (matrix == null || matrix.GetLength(1) == 0)
            {
                return null;
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] answer = new int[rows, columns + 1];

            for (int i = 0; i < rows; i++)
            {
                int maxIndex = 0;
                for (int j = 1; j < columns; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }

                for (int j = 0; j < columns; j++)
                {
                    if (j <= maxIndex)
                    {
                        answer[i, j] = matrix[i, j];
                    }
                    else
                    {
                        answer[i, j + 1] = matrix[i, j];
                    }
                }

                answer[i, maxIndex + 1] = matrix[i, maxIndex];
            }
            return answer;
        }

        public void Task4(int[,] matrix)
        {
            if (matrix == null)
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                if (columns == 0)
                {
                    continue;
                }

                int maxIndex = 0;
                for (int j = 1; j < columns; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }

                long sum = 0;
                int count = 0;
                for (int j = maxIndex + 1; j < columns; j++)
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
            if (matrix == null || k < 0 || k >= matrix.GetLength(1))
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int[] maxArray = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int row = rows - i - 1;
                int max = matrix[row, 0];

                for (int j = 1; j < matrix.GetLength(1); j++)
                {
                    if (matrix[row, j] > max)
                    {
                        max = matrix[row, j];
                    }
                }

                maxArray[i] = max;
            }

            for (int i = 0; i < rows; i++)
            {
                matrix[i, k] = maxArray[i];
            }
        }

        public void Task6(int[,] matrix, int[] array)
        {
            if (matrix == null || array == null || matrix.GetLength(0) == 0 || array.Length < matrix.GetLength(1))
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int j = 0; j < columns; j++)
            {
                int maxRow = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > matrix[maxRow, j])
                    {
                        maxRow = i;
                    }
                }

                if (array[j] > matrix[maxRow, j])
                {
                    matrix[maxRow, j] = array[j];
                }
            }
        }

        public void Task7(int[,] matrix)
        {
            if (matrix == null || matrix.GetLength(0) == 0 || matrix.GetLength(1) == 0)
            {
                return;
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[] minArray = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int min = matrix[i, 0];
                for (int j = 1; j < columns; j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                    }
                }
                minArray[i] = min;
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    if (minArray[j] < minArray[j + 1])
                    {
                        int tempMin = minArray[j];
                        minArray[j] = minArray[j + 1];
                        minArray[j + 1] = tempMin;

                        for (int c = 0; c < columns; c++)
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
            int[] answer = null;

            if (matrix == null || matrix.GetLength(0) != matrix.GetLength(1))
            {
                return null;
            }

            int n = matrix.GetLength(0);
            answer = new int[2 * n - 1];
            int index = 0;

            for (int i = n - 1; i >= 0; i--)
            {
                int sum = 0;
                int row = i;
                int column = 0;

                while (row < n && column < n)
                {
                    sum += matrix[row, column];
                    row++;
                    column++;
                }

                answer[index] = sum;
                index++;
            }

            for (int j = 1; j < n; j++)
            {
                int sum = 0;
                int row = 0;
                int column = j;

                while (row < n && column < n)
                {
                    sum += matrix[row, column];
                    row++;
                    column++;
                }

                answer[index] = sum;
                index++;
            }
            return answer;
        }

        public void Task9(int[,] matrix, int k)
        {
            if (matrix == null || matrix.GetLength(0) != matrix.GetLength(1))
            {
                return;
            }

            int n = matrix.GetLength(0);
            if (k < 0 || k >= n)
            {
                return;
            }

            int maxRow = 0;
            int maxColumn = 0;
            long max = -1;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    long value = Math.Abs((long)matrix[i, j]);
                    if (value > max)
                    {
                        max = value;
                        maxRow = i;
                        maxColumn = j;
                    }
                }
            }

            int[] rows = new int[n];
            int[] columns = new int[n];

            rows[k] = maxRow;
            int number = 0;
            for (int i = 0; i < n; i++)
            {
                if (i != k)
                {
                    if (number == maxRow)
                    {
                        number++;
                    }
                    rows[i] = number;
                    number++;
                }
            }

            columns[k] = maxColumn;
            number = 0;
            for (int j = 0; j < n; j++)
            {
                if (j != k)
                {
                    if (number == maxColumn)
                    {
                        number++;
                    }
                    columns[j] = number;
                    number++;
                }
            }

            int[,] copy = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    copy[i, j] = matrix[i, j];
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = copy[rows[i], columns[j]];
                }
            }
        }

        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer = null;

            if (A == null || B == null || A.GetLength(1) != B.GetLength(0))
            {
                return null;
            }

            int rows = A.GetLength(0);
            int columns = B.GetLength(1);
            int common = A.GetLength(1);
            answer = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < common; k++)
                    {
                        sum += A[i, k] * B[k, j];
                    }
                    answer[i, j] = sum;
                }
            }
            return answer;
        }

        public int[][] Task11(int[,] matrix)
        {
            int[][] answer = null;

            if (matrix == null)
            {
                return null;
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            answer = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                int count = 0;
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        count++;
                    }
                }

                answer[i] = new int[count];
                int index = 0;

                for (int j = 0; j < columns; j++)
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
            int[,] answer = null;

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

            answer = new int[size, size];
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
