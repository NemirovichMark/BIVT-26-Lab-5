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

            for (int i = 0; i < rows; i++)
            {
                int minVal = matrix[i, 0];
                int minCol = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < minVal)
                    {
                        minVal = matrix[i, j];
                        minCol = j;
                    }
                }
                answer[i] = minCol;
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
                            matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / maxVal);
                        }
                    }
                }
            }
            // end

        }
        public void Task3(int[,] matrix, int k)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == cols && k >= 0 && k < cols)
            {
                int maxDiag = matrix[0, 0];
                int maxCol = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, i] > maxDiag)
                    {
                        maxDiag = matrix[i, i];
                        maxCol = i;
                    }
                }

                if (maxCol != k)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        int temp = matrix[i, k];
                        matrix[i, k] = matrix[i, maxCol];
                        matrix[i, maxCol] = temp;
                    }
                }
            }
            // end

        }
        public void Task4(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == cols)
            {
                int maxVal = matrix[0, 0];
                int maxPos = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, i] > maxVal)
                    {
                        maxVal = matrix[i, i];
                        maxPos = i;
                    }
                }

                for (int i = 0; i < rows; i++)
                {
                    int temp = matrix[maxPos, i];
                    matrix[maxPos, i] = matrix[i, maxPos];
                    matrix[i, maxPos] = temp;
                }
            }
            // end

        }
        public int[,] Task5(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int maxSum = 0;
            int maxRow = 0;

            for (int i = 0; i < rows; i++)
            {
                int sum = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                    }
                }

                if (sum > maxSum)
                {
                    maxSum = sum;
                    maxRow = i;
                }
            }

            answer = new int[rows - 1, cols];
            int newRow = 0;
            for (int i = 0; i < rows; i++)
            {
                if (i != maxRow)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        answer[newRow, j] = matrix[i, j];
                    }
                    newRow++;
                }
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int minNeg = cols + 1;
            int maxNeg = -1;
            int minRow = 0;
            int maxRow = 0;

            for (int i = 0; i < rows; i++)
            {
                int count = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        count++;
                    }
                }

                if (count < minNeg)
                {
                    minNeg = count;
                    minRow = i;
                }
                if (count > maxNeg)
                {
                    maxNeg = count;
                    maxRow = i;
                }
            }

            if (minNeg != maxNeg && minRow != maxRow)
            {
                for (int j = 0; j < cols; j++)
                {
                    int temp = matrix[minRow, j];
                    matrix[minRow, j] = matrix[maxRow, j];
                    matrix[maxRow, j] = temp;
                }
            }
            // end

        }
        public int[,] Task7(int[,] matrix, int[] array)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (array == null || array.Length != rows)
            {
                answer = new int[rows, cols];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        answer[i, j] = matrix[i, j];
                    }
                }
            }
            else
            {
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

                answer = new int[rows, cols + 1];
                for (int i = 0; i < rows; i++)
                {
                    int newCol = 0;
                    for (int j = 0; j < cols; j++)
                    {
                        answer[i, newCol] = matrix[i, j];
                        newCol++;
                        if (j == minCol)
                        {
                            answer[i, newCol] = array[i];
                            newCol++;
                        }
                    }
                }
            }
            // end

            return answer;
        }
        public void Task8(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                int posCount = 0;
                int negCount = 0;
                int maxVal = matrix[0, j];
                int maxRow = 0;

                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, j] > 0) posCount++;
                    else if (matrix[i, j] < 0) negCount++;

                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxRow = i;
                    }
                }

                if (posCount > negCount)
                {
                    matrix[maxRow, j] = 0;
                }
                else if (negCount > posCount)
                {
                    matrix[maxRow, j] = maxRow;
                }
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == cols)
            {
                for (int i = 0; i < rows; i++)
                {
                    matrix[0, i] = 0;
                    matrix[rows - 1, i] = 0;
                    matrix[i, 0] = 0;
                    matrix[i, rows - 1] = 0;
                }
            }
            // end

        }
        public (int[] A, int[] B) Task10(int[,] matrix)
        {
            int[] A = null, B = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != cols)
            {
                A = null;
                B = null;
            }
            else
            {
                A = new int[rows * (rows + 1) / 2];
                B = new int[rows * (rows - 1) / 2];

                int idxA = 0;
                int idxB = 0;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        if (j >= i)
                        {
                            A[idxA] = matrix[i, j];
                            idxA++;
                        }
                        else
                        {
                            B[idxB] = matrix[i, j];
                            idxB++;
                        }
                    }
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

            for (int j = 0; j < cols; j++)
            {
                for (int i = 0; i < rows - 1; i++)
                {
                    for (int k = 0; k < rows - 1 - i; k++)
                    {
                        if (j % 2 == 0)
                        {
                            if (matrix[k, j] < matrix[k + 1, j])
                            {
                                int temp = matrix[k, j];
                                matrix[k, j] = matrix[k + 1, j];
                                matrix[k + 1, j] = temp;
                            }
                        }
                        else
                        {
                            if (matrix[k, j] > matrix[k + 1, j])
                            {
                                int temp = matrix[k, j];
                                matrix[k, j] = matrix[k + 1, j];
                                matrix[k + 1, j] = temp;
                            }
                        }
                    }
                }
            }
            // end

        }
        public void Task12(int[][] array)
        {

            // code here
            if (array != null && array.Length > 1)
            {
                int len = array.Length;
                int[] rowSums = new int[len];

                for (int i = 0; i < len; i++)
                {
                    if (array[i] != null)
                    {
                        int currentSum = 0;
                        for (int j = 0; j < array[i].Length; j++)
                        {
                            currentSum += array[i][j];
                        }
                        rowSums[i] = currentSum;
                    }
                }

                for (int i = 0; i < len - 1; i++)
                {
                    for (int j = 0; j < len - 1 - i; j++)
                    {
                        int len1 = 0;
                        if (array[j] != null) len1 = array[j].Length;

                        int len2 = 0;
                        if (array[j + 1] != null) len2 = array[j + 1].Length;

                        if (len1 < len2 || (len1 == len2 && rowSums[j] < rowSums[j + 1]))
                        {
                            int[] tempArr = array[j];
                            array[j] = array[j + 1];
                            array[j + 1] = tempArr;

                            int tempSum = rowSums[j];
                            rowSums[j] = rowSums[j + 1];
                            rowSums[j + 1] = tempSum;
                        }
                    }
                }
            }
            // end

        }
    }
}
