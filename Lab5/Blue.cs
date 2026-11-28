using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Blue
    {
        public double[] Task1(int[,] matrix)
        {
            double[] answer = null;

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);
            answer = new double[rows];

            for (int i = 0; i < r; i++)
            {
                double sum = 0;
                int count = 0;
                for (int j = 0; j < c; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                    }
                }
                answer[i] = count > 0 ? sum / count : 0;
            }
            // end

            return answer;
        }
        public int[,] Task2(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            int maxVal = matrix[0, 0];
            int maxR = 0;
            int maxC = 0;

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxR = i;
                        maxC = j;
                    }
                }
            }

            answer = new int[r - 1, c - 1];
            int newI = 0;
            for (int i = 0; i < r; i++)
            {
                if (i == maxR) continue;
                int newJ = 0;
                for (int j = 0; j < c; j++)
                {
                    if (j == maxC) continue;
                    answer[newI, newJ] = matrix[i, j];
                    newJ++;
                }
                newI++;
            }
            // end

            return answer;
        }
        public void Task3(int[,] matrix)
        {

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            for (int i = 0; i < r; i++)
            {
                int maxV = matrix[i, 0];
                int maxC = 0;
                for (int j = 1; j < c; j++)
                {
                    if (matrix[i, j] > maxV)
                    {
                        maxV = matrix[i, j];
                        maxC = j;
                    }
                }

                for (int j = maxC; j < c - 1; j++)
                {
                    matrix[i, j] = matrix[i, j + 1];
                }
                matrix[i, c - 1] = maxV;
            }
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);
            answer = new int[r, c + 1];

            for (int i = 0; i < r; i++)
            {
                int maxVal = matrix[i, 0];
                for (int j = 1; j < c; j++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                    }
                }

                for (int j = 0; j < c - 1; j++)
                {
                    answer[i, j] = matrix[i, j];
                }
                answer[i, c - 1] = maxVal;
                answer[i, c] = matrix[i, cols - 1];
            }
            // end

            return answer;
        }
        public int[] Task5(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            int count = 0;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        count++;
                    }
                }
            }

            answer = new int[count];
            int idtt = 0;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        answer[idtt++] = matrix[i, j];
                    }
                }
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix, int k)
        {

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            if (r != c || k < 0 || k >= c) return;

            int maxDiagVal = matrix[0, 0];
            int maxDiagRow = 0;
            for (int i = 1; i < r; i++)
            {
                if (matrix[i, i] > maxDiagVal)
                {
                    maxDiagVal = matrix[i, i];
                    maxDiagRow = i;
                }
            }

            int negRow = -1;
            for (int i = 0; i < r; i++)
            {
                if (matrix[i, k] < 0)
                {
                    negRow = i;
                    break;
                }
            }

            if (negRow != -1 && negRow != maxDiagRow)
            {
                for (int j = 0; j < cols; j++)
                {
                    int temp = matrix[maxDiagRow, j];
                    matrix[maxDiagRow, j] = matrix[negRow, j];
                    matrix[negRow, j] = temp;
                }
            }
            // end

        }
        public void Task7(int[,] matrix, int[] array)
        {

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            if (c < 2 || array == null || array.Length != c) return;

            int targetCol = c - 2;
            int maxVal = matrix[0, targetCol];
            int maxRow = 0;

            for (int i = 1; i < r; i++)
            {
                if (matrix[i, targetCol] > maxVal)
                {
                    maxVal = matrix[i, targetCol];
                    maxRow = i;
                }
            }

            for (int j = 0; j < c; j++)
            {
                matrix[maxRow, j] = array[j];
            }
            // end
        }

        public void Task8(int[,] matrix)
        {
            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            for (int j = 0; j < c; j++)
            {
                int maxVal = matrix[0, j];
                int maxRow = 0;
                for (int i = 1; i < r; i++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxRow = i;
                    }
                }

                if (maxRow < r / 2)
                {
                    int sum = 0;
                    for (int i = maxRow + 1; i < r; i++)
                    {
                        sum += matrix[i, j];
                    }
                    matrix[0, j] = sum;
                }
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            for (int i = 0; i < r - 1; i += 2)
            {
                int maxCol1 = 0;
                for (int j = 1; j < c; j++)
                {
                    if (matrix[i, j] > matrix[i, maxCol1])
                    {
                        maxCol1 = j;
                    }
                }

                int maxCol2 = 0;
                for (int j = 1; j < c; j++)
                {
                    if (matrix[i + 1, j] > matrix[i + 1, maxCol2])
                    {
                        maxCol2 = j;
                    }
                }

                int temp = matrix[i, maxCol1];
                matrix[i, maxCol1] = matrix[i + 1, maxCol2];
                matrix[i + 1, maxCol2] = temp;
            }
            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            if (r != c) return;

            int maxDiagVal = matrix[0, 0];
            int maxDiagRow = 0;
            for (int i = 1; i < r; i++)
            {
                if (matrix[i, i] > maxDiagVal)
                {
                    maxDiagVal = matrix[i, i];
                    maxDiagRow = i;
                }
            }

            for (int i = 0; i < maxDiagRow; i++)
            {
                for (int j = i + 1; j < c; j++)
                {
                    matrix[i, j] = 0;
                }
            }
            // end

        }
        public void Task11(int[,] matrix)
        {

            // code here
            int r = matrix.GetLength(0);
            int c = matrix.GetLength(1);

            int[] posCounts = new int[r];
            int[] rowOrder = new int[r];

            for (int i = 0; i < r; i++)
            {
                rowOrder[i] = i;
                int count = 0;
                for (int j = 0; j < c; j++)
                {
                    if (matrix[i, j] > 0) count++;
                }
                posCounts[i] = count;
            }

            // Устойчивая сортировка (вставками) по убыванию
            for (int i = 1; i < r; i++)
            {
                int keyCount = posCounts[i];
                int keyRow = rowOrder[i];
                int j = i - 1;

                while (j >= 0 && posCounts[j] < keyCount)
                {
                    posCounts[j + 1] = posCounts[j];
                    rowOrder[j + 1] = rowOrder[j];
                    j--;
                }
                posCounts[j + 1] = keyCount;
                rowOrder[j + 1] = keyRow;
            }

            int[,] temp = new int[r, c];
            for (int i = 0; i < r; i++)
            {
                int srcRow = rowOrder[i];
                for (int j = 0; j < c; j++)
                {
                    temp[i, j] = matrix[srcRow, j];
                }
            }

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    matrix[i, j] = temp[i, j];
                }
            }
            // end

        }
        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;
            // code here
            int r = array.Length;
            double[] rowAverages = new double[rows];
            double totalSum = 0;
            int totalCount = 0;

            for (int i = 0; i < r; i++)
            {
                if (array[i] != null && array[i].Length > 0)
                {
                    double rowSum = 0;
                    for (int j = 0; j < array[i].Length; j++)
                    {
                        rowSum += array[i][j];
                    }
                    rowAverages[i] = rowSum / array[i].Length;
                    totalSum += rowSum;
                    totalCount += array[i].Length;
                }
                else
                {
                    rowAverages[i] = 0;
                }
            }

            double globalAverage = totalCount > 0 ? totalSum / totalCount : 0;

            int keepCount = 0;
            for (int i = 0; i < r; i++)
            {
                if (rowAverages[i] >= globalAverage)
                {
                    keepCount++;
                }
            }

            answer = new int[keepCount][];
            int idx = 0;
            for (int i = 0; i < r; i++)
            {
                if (rowAverages[i] >= globalAverage )
                {
                    if (array[i] != null)
                    {
                        answer[idx] = new int[array[i].Length];
                        Array.Copy(array[i], answer[idx], array[i].Length);
                    }
                    else
                    {
                        answer[idx] = new int[0];
                    }
                    idx++;
                }
            }
            // end

            return answer;
        }
    }
}
