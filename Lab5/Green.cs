using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Green
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer = null;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                int minVal = matrix[i, 0];
                int minIndex = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < minVal)
                    {
                        minVal = matrix[i, j];
                        minIndex = j;
                    }
                }
                answer[i] = minIndex;
            }
            return answer;
        }

        public void Task2(int[,] matrix)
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
                            matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / maxVal);
                        }
                    }
                }
            }
        }

        public void Task3(int[,] matrix, int k)
        {
            int n = matrix.GetLength(0);
            if (k < 0 || k >= n) return;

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

            if (maxCol != k)
            {
                for (int i = 0; i < n; i++)
                {
                    int temp = matrix[i, k];
                    matrix[i, k] = matrix[i, maxCol];
                    matrix[i, maxCol] = temp;
                }
            }
        }

        public void Task4(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int maxVal = matrix[0, 0];
            int maxRow = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > maxVal)
                {
                    maxVal = matrix[i, i];
                    maxRow = i;
                }
            }

            int r = maxRow; 
            for (int i = 0; i < n; i++)
            {
                int temp = matrix[r, i];
                matrix[r, i] = matrix[i, r];
                matrix[i, r] = temp;
            }
        }

        public int[,] Task5(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int maxSum = -1;
            int maxRowIndex = 0;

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
                    maxRowIndex = i;
                }
            }

            int[,] newMatrix = new int[rows - 1, cols];
            int newRow = 0;
            for (int i = 0; i < rows; i++)
            {
                if (i == maxRowIndex) continue;
                for (int j = 0; j < cols; j++)
                {
                    newMatrix[newRow, j] = matrix[i, j];
                }
                newRow++;
            }
            return newMatrix;
        }

        public void Task6(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] negCounts = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int count = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0) count++;
                }
                negCounts[i] = count;
            }

            int minIdx = 0, maxIdx = 0;
            for (int i = 1; i < rows; i++)
            {
                if (negCounts[i] < negCounts[minIdx]) minIdx = i;
                if (negCounts[i] > negCounts[maxIdx]) maxIdx = i;
            }

            if (negCounts[minIdx] != negCounts[maxIdx])
            {
                for (int j = 0; j < cols; j++)
                {
                    int temp = matrix[minIdx, j];
                    matrix[minIdx, j] = matrix[maxIdx, j];
                    matrix[maxIdx, j] = temp;
                }
            }
        }

        public int[,] Task7(int[,] matrix, int[] array)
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
                for (int j = 0; j <= cols; j++)
                {
                    if (j <= minCol) newMatrix[i, j] = matrix[i, j];
                    else if (j == minCol + 1) newMatrix[i, j] = array[i];
                    else newMatrix[i, j] = matrix[i, j - 1];
                }
            }
            return newMatrix;
        }

        public void Task8(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                int posCount = 0, negCount = 0;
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
                    mat
