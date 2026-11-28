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
                int minIdx = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < minVal)
                    {
                        minVal = matrix[i, j];
                        minIdx = j;
                    }
                }
                answer[i] = minIdx;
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
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > maxVal) maxVal = matrix[i, j];
                }

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] == maxVal) break;
                    if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / maxVal);
                    }
                }
            }
            // end
        }

        public void Task3(int[,] matrix, int k)
        {
            // code here
            int n = matrix.GetLength(0);
            int maxDiagVal = matrix[0, 0];
            int maxDiagCol = 0;

            for (int i = 0; i < n; i++)
            {
                if (matrix[i, i] > maxDiagVal)
                {
                    maxDiagVal = matrix[i, i];
                    maxDiagCol = i;
                }
            }

            if (k != maxDiagCol)
            {
                for (int i = 0; i < n; i++)
                {
                    int temp = matrix[i, k];
                    matrix[i, k] = matrix[i, maxDiagCol];
                    matrix[i, maxDiagCol] = temp;
                }
            }
            // end
        }

        public void Task4(int[,] matrix)
        {
            // code here
            int n = matrix.GetLength(0);
            int maxVal = matrix[0, 0];
            int rowIdx = 0, colIdx = 0;

            for (int i = 0; i < n; i++)
            {
                if (matrix[i, i] > maxVal)
                {
                    maxVal = matrix[i, i];
                    rowIdx = i;
                    colIdx = i;
                }
            }

            if (rowIdx != colIdx)
            {
                for (int i = 0; i < n; i++)
                {
                    int temp = matrix[rowIdx, i];
                    matrix[rowIdx, i] = matrix[i, colIdx];
                    matrix[i, colIdx] = temp;
                }
            }
            // end
        }

        public void Task5(ref int[,] matrix)
        {
            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int maxSum = -1;
            int maxRow = -1;

            for (int i = 0; i < rows; i++)
            {
                int sum = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0) sum += matrix[i, j];
                }
                if (sum > maxSum)
                {
                    maxSum = sum;
                    maxRow = i;
                }
            }

            if (maxRow != -1)
            {
                int[,] newMatrix = new int[rows - 1, cols];
                for (int i = 0, r = 0; i < rows; i++)
                {
                    if (i == maxRow) continue;
                    for (int j = 0; j < cols; j++)
                    {
                        newMatrix[r, j] = matrix[i, j];
                    }
                    r++;
                }
                matrix = newMatrix;
            }
            // end
        }

        public void Task6(int[,] matrix)
        {
            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] negCounts = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0) negCounts[i]++;
                }
            }

            int minCount = negCounts[0], maxCount = negCounts[0];
            int minRow = 0, maxRow = 0;

            for (int i = 1; i < rows; i++)
            {
                if (negCounts[i] < minCount) { minCount = negCounts[i]; minRow = i; }
                if (negCounts[i] > maxCount) { maxCount = negCounts[i]; maxRow = i; }
            }

            if (minRow != maxRow && minCount != maxCount)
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
            int minVal = matrix[0, 0];
            int minCol = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < minVal) { minVal = matrix[i, j]; minCol = j; }
                }
            }

            answer = new int[rows, cols + 1];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j <= cols; j++)
                {
                    if (j <= minCol) answer[i, j] = matrix[i, j];
                    else if (j == minCol + 1) answer[i, j] = array[i];
                    else answer[i, j] = matrix[i, j - 1];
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
                int posCount = 0, negCount = 0;
                int maxVal = matrix[0, j], maxRow = 0;

                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, j] > 0) posCount++;
                    else if (matrix[i, j] < 0) negCount++;
                    if (matrix[i, j] > maxVal) { maxVal = matrix[i, j]; maxRow = i;}
                                                                             }
                }

                if (posCount > negCount) matrix[maxRow, j] = 0;
                else if (negCount > posCount) matrix[maxRow, j] = maxRow;
            }
            // end
        }

        public void Task9(int[,] matrix)
        {
            // code here
            int n = matrix.GetLength(0);
            int total = n * n;
            for (int k = 0; k < total; k++)
            {
                int i = k / n;
                int j = k % n;
                if (i == 0 || i == n - 1 || j == 0 || j == n - 1)
                {
                    matrix[i, j] = 0;
                }
            }
            // end
        }

        public void Task10(int[,] matrix, out int[] A, out int[] B)
        {
            // code here
            int n = matrix.GetLength(0);
            List<int> listA = new List<int>();
            List<int> listB = new List<int>();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (j >= i) listA.Add(matrix[i, j]);
                    if (j <= i) listB.Add(matrix[i, j]);
                }
            }
            A = listA.ToArray();
            B = listB.ToArray();
            // end
        }

        public void Task11(int[,] matrix)
        {
            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                int[] colData = new int[rows];
                for (int i = 0; i < rows; i++) colData[i] = matrix[i, j];

                if (j % 2 == 0) Array.Sort(colData);
                else Array.Sort(colData, (a, b) => b.CompareTo(a));

                for (int i = 0; i < rows; i++) matrix[i, j] = colData[i];
            }
            // end
        }

        public void Task12(ref int[][] array)
        {
            // code here
            Array.Sort(array, (x, y) =>
            {
                if (x.Length != y.Length) return y.Length.CompareTo(x.Length);
                return y.Sum().CompareTo(x.Sum());
            });
            // end
        }
    }﻿
