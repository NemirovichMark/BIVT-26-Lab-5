using System;

namespace Lab5
{
    public class Purple
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer = null;

            // code here
            if (matrix == null) return null;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            answer = new int[cols];

            for (int j = 0; j < cols; j++)
            {
                int count = 0;

                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, j] < 0)
                        count++;
                }

                answer[j] = count;
            }
            // end

            return answer;
        }

        public void Task2(int[,] matrix)
        {
            // code here
            if (matrix == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0) return;

            for (int i = 0; i < rows; i++)
            {
                int minIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < matrix[i, minIndex])
                        minIndex = j;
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
            if (matrix == null) return null;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0) return new int[0, 0];

            answer = new int[rows, cols + 1];

            for (int i = 0; i < rows; i++)
            {
                int maxIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                        maxIndex = j;
                }

                int newCol = 0;

                for (int j = 0; j < cols; j++)
                {
                    answer[i, newCol++] = matrix[i, j];

                    if (j == maxIndex)
                        answer[i, newCol++] = matrix[i, j];
                }
            }
            // end

            return answer;
        }

        public void Task4(int[,] matrix)
        {
            // code here
            if (matrix == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0) return;

            for (int i = 0; i < rows; i++)
            {
                int maxIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                        maxIndex = j;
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
                            matrix[i, j] = average;
                    }
                }
            }
            // end
        }

        public void Task5(int[,] matrix, int k)
        {
            // code here
            if (matrix == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0 || k < 0 || k >= cols)
                return;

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

                maxValues[i] = max;
            }

            for (int i = 0; i < rows; i++)
            {
                matrix[i, k] = maxValues[rows - 1 - i];
            }
            // end
        }

        public void Task6(int[,] matrix, int[] array)
        {
            // code here
            if (matrix == null || array == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0 || array.Length != cols) return;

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
            if (matrix == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows <= 1 || cols == 0) return;

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    int min1 = matrix[j, 0];
                    int min2 = matrix[j + 1, 0];

                    for (int k = 1; k < cols; k++)
                    {
                        if (matrix[j, k] < min1)
                            min1 = matrix[j, k];

                        if (matrix[j + 1, k] < min2)
                            min2 = matrix[j + 1, k];
                    }

                    if (min1 < min2)
                    {
                        for (int k = 0; k < cols; k++)
                        {
                            int temp = matrix[j, k];
                            matrix[j, k] = matrix[j + 1, k];
                            matrix[j + 1, k] = temp;
                        }
                    }
                }
            }
            // end
        }

        public int[] Task8(int[,] matrix)
        {
            int[] answer = null;

            // code here
            if (matrix == null) return null;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || rows != cols) return null;

            int n = rows;
            answer = new int[2 * n - 1];

            int index = 0;

            for (int startRow = n - 1; startRow >= 0; startRow--)
            {
                int sum = 0;

                int i = startRow;
                int j = 0;

                while (i < n && j < n)
                {
                    sum += matrix[i, j];
                    i++;
                    j++;
                }

                answer[index++] = sum;
            }

            for (int startCol = 1; startCol < n; startCol++)
            {
                int sum = 0;

                int i = 0;
                int j = startCol;

                while (i < n && j < n)
                {
                    sum += matrix[i, j];
                    i++;
                    j++;
                }

                answer[index++] = sum;
            }
            // end

            return answer;
        }

        public void Task9(int[,] matrix, int k)
        {
            // code here
            if (matrix == null) return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || rows != cols || k < 0 || k >= rows)
                return;

            int maxRow = 0;
            int maxCol = 0;
            long maxAbs = -1;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    long abs = Math.Abs((long)matrix[i, j]);

                    if (abs > maxAbs)
                    {
                        maxAbs = abs;
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            int[] rowOrder = new int[rows];
            int[] colOrder = new int[cols];

            int p = 0;

            for (int i = 0; i < rows; i++)
            {
                if (i != maxRow)
                    rowOrder[p++] = i;
            }

            int[] tempRows = new int[rows];
            p = 0;

            for (int i = 0; i < rows; i++)
            {
                if (i == k)
                    tempRows[i] = maxRow;
                else
                    tempRows[i] = rowOrder[p++];
            }

            p = 0;

            for (int j = 0; j < cols; j++)
            {
                if (j != maxCol)
                    colOrder[p++] = j;
            }

            int[] tempCols = new int[cols];
            p = 0;

            for (int j = 0; j < cols; j++)
            {
                if (j == k)
                    tempCols[j] = maxCol;
                else
                    tempCols[j] = colOrder[p++];
            }

            int[,] result = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix[tempRows[i], tempCols[j]];
                }
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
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
            if (A == null || B == null) return null;

            int rowsA = A.GetLength(0);
            int colsA = A.GetLength(1);
            int rowsB = B.GetLength(0);
            int colsB = B.GetLength(1);

            if (rowsA == 0 || colsA == 0 || rowsB == 0 || colsB == 0 || colsA != rowsB)
                return null;

            answer = new int[rowsA, colsB];

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    int sum = 0;

                    for (int k = 0; k < colsA; k++)
                    {
                        sum += A[i, k] * B[k, j];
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
            if (matrix == null) return null;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            answer = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                int count = 0;

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                        count++;
                }

                answer[i] = new int[count];

                int index = 0;

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][index++] = matrix[i, j];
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
            if (array == null) return null;

            int total = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                    total += array[i].Length;
            }

            int n = 0;

            while (n * n < total)
            {
                n++;
            }

            int[] values = new int[total];
            int index = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == null) continue;

                for (int j = 0; j < array[i].Length; j++)
                {
                    values[index++] = array[i][j];
                }
            }

            for (int i = 0; i < values.Length - 1; i++)
            {
                for (int j = i + 1; j < values.Length; j++)
                {
                    if (values[j] > values[i])
                    {
                        int temp = values[i];
                        values[i] = values[j];
                        values[j] = temp;
                    }
                }
            }

            int[,] result = new int[n, n];

            index = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (index < total)
                    {
                        result[i, j] = values[index];
                        index++;
                    }
                    else
                    {
                        result[i, j] = 0;
                    }
                }
            }

            answer = result;
            // end

            return answer;
        }
    }
}
