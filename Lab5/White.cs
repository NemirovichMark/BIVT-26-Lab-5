
using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class White
    {
        public double Task1(int[,] matrix)
        {
            double average = 0;

            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double sum = 0;
            int count = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                    }
                }
            }

            if (count > 0)
            {
                average = sum / count;
            }

            // end

            return average;
        }

        public (int row, int col) Task2(int[,] matrix)
        {
            int row = 0, col = 0;

            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int minVal = matrix[0, 0];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < minVal)
                    {
                        minVal = matrix[i, j];
                        row = i;
                        col = j;
                    }
                }
            }

            // end

            return (row, col);
        }

        public void Task3(int[,] matrix, int k)
        {
            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (k >= 0 && k < cols)
            {
                int maxRow = 0;
                int maxVal = matrix[0, k];

                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, k] > maxVal)
                    {
                        maxVal = matrix[i, k];
                        maxRow = i;
                    }
                }

                if (maxRow != 0)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int temp = matrix[0, j];
                        matrix[0, j] = matrix[maxRow, j];
                        matrix[maxRow, j] = temp;
                    }
                }
            }

            // end
        }

        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 1)
            {
                answer = new int[0, cols];
            }
            else
            {
                int minRow = 0;
                int minVal = matrix[0, 0];

                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, 0] < minVal)
                    {
                        minVal = matrix[i, 0];
                        minRow = i;
                    }
                }

                answer = new int[rows - 1, cols];
                int r = 0;

                for (int i = 0; i < rows; i++)
                {
                    if (i == minRow)
                        continue;

                    for (int j = 0; j < cols; j++)
                    {
                        answer[r, j] = matrix[i, j];
                    }

                    r++;
                }
            }

            // end

            return answer;
        }

        public int Task5(int[,] matrix)
        {
            int sum = 0;

            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == cols)
            {
                for (int i = 0; i < rows; i++)
                {
                    sum += matrix[i, i];
                }
            }

            // end

            return sum;
        }

        public void Task6(int[,] matrix)
        {
            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int firstNeg = -1;
                int lastNeg = -1;

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        if (firstNeg == -1)
                            firstNeg = j;

                        lastNeg = j;
                    }
                }

                if (firstNeg > 0)
                {
                    int maxIdx = 0;

                    for (int j = 1; j < firstNeg; j++)
                    {
                        if (matrix[i, j] > matrix[i, maxIdx])
                        {
                            maxIdx = j;
                        }
                    }

                    int temp = matrix[i, maxIdx];
                    matrix[i, maxIdx] = matrix[i, lastNeg];
                    matrix[i, lastNeg] = temp;
                }
            }

            // end
        }

        public int[] Task7(int[,] matrix)
        {
            int[] negatives = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int count = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0) count++;
                }
            }

            if (count > 0)
            {
                negatives = new int[count];
                int idx = 0;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (matrix[i, j] < 0)
                        {
                            negatives[idx] = matrix[i, j];
                            idx++;
                        }
                    }
                }
            }
            // end

            return negatives;
        }


        public void Task8(int[,] matrix)
        {
            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (cols > 1)
            {
                for (int i = 0; i < rows; i++)
                {
                    int maxIdx = 0;

                    for (int j = 1; j < cols; j++)
                    {
                        if (matrix[i, j] > matrix[i, maxIdx])
                        {
                            maxIdx = j;
                        }
                    }

                    if (maxIdx == 0)
                    {
                        matrix[i, 1] *= 2;
                    }
                    else if (maxIdx == cols - 1)
                    {
                        matrix[i, cols - 2] *= 2;
                    }
                    else
                    {
                        if (matrix[i, maxIdx - 1] <= matrix[i, maxIdx + 1])
                        {
                            matrix[i, maxIdx - 1] *= 2;
                        }
                        else
                        {
                            matrix[i, maxIdx + 1] *= 2;
                        }
                    }
                }
            }

            // end
        }

        public void Task9(int[,] matrix)
        {
            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols / 2; j++)
                {
                    int temp = matrix[i, j];
                    matrix[i, j] = matrix[i, cols - 1 - j];
                    matrix[i, cols - 1 - j] = temp;
                }
            }

            // end
        }

        public void Task10(int[,] matrix)
        {
            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == cols)
            {
                int startRow = rows / 2;

                for (int i = startRow; i < rows; i++)
                {
                    for (int j = 0; j <= i; j++)
                    {
                        matrix[i, j] = 1;
                    }
                }
            }

            // end
        }

        public int[,] Task11(int[,] matrix)
        {
            int[,] answer = null;

            // code here

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool[] hasZero = new bool[rows];
            int validRows = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] == 0)
                    {
                        hasZero[i] = true;
                        break;
                    }
                }

                if (!hasZero[i])
                    validRows++;
            }

            if (validRows == 0)
            {
                answer = new int[0, cols];
            }
            else
            {
                answer = new int[validRows, cols];
                int r = 0;

                for (int i = 0; i < rows; i++)
                {
                    if (hasZero[i])
                        continue;

                    for (int j = 0; j < cols; j++)
                    {
                        answer[r, j] = matrix[i, j];
                    }

                    r++;
                }
            }

            // end

            return answer;
        }

        public void Task12(int[][] array)
        {
            // code here

            int n = array.Length;

            if (n > 1)
            {
                long[] sums = new long[n];

                for (int i = 0; i < n; i++)
                {
                    long s = 0;

                    if (array[i] != null)
                    {
                        for (int j = 0; j < array[i].Length; j++)
                        {
                            s += array[i][j];
                        }
                    }

                    sums[i] = s;
                }

                for (int i = 1; i < n; i++)
                {
                    long currentSum = sums[i];
                    int[] currentRow = array[i];
                    int j = i - 1;

                    while (j >= 0 && sums[j] > currentSum)
                    {
                        sums[j + 1] = sums[j];
                        array[j + 1] = array[j];
                        j--;
                    }

                    sums[j + 1] = currentSum;
                    array[j + 1] = currentRow;
                }
            }

            // end
        }
    }
}
