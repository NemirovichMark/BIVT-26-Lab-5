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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new double[rows];

            for (int i = 0; i < rows; i++)
            {
                double sum = 0;
                int count = 0;
                for (int j = 0; j < cols; j++)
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int maxVal = matrix[0, 0];
            int maxRow = 0;
            int maxCol = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            answer = new int[rows - 1, cols - 1];
            int newI = 0;
            for (int i = 0; i < rows; i++)
            {
                if (i == maxRow) continue;
                int newJ = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (j == maxCol) continue;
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int maxVal = matrix[i, 0];
                int maxCol = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxCol = j;
                    }
                }

                for (int j = maxCol; j < cols - 1; j++)
                {
                    matrix[i, j] = matrix[i, j + 1];
                }
                matrix[i, cols - 1] = maxVal;
            }
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows, cols + 1];

            for (int i = 0; i < rows; i++)
            {
                int maxVal = matrix[i, 0];
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                    }
                }

                for (int j = 0; j < cols - 1; j++)
                {
                    answer[i, j] = matrix[i, j];
                }
                answer[i, cols - 1] = maxVal;
                answer[i, cols] = matrix[i, cols - 1];
            }
            // end

            return answer;
        }
        public int[] Task5(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int count = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        count++;
                    }
                }
            }

            answer = new int[count];
            int idx = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        answer[idx++] = matrix[i, j];
                    }
                }
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix, int k)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != cols || k < 0 || k >= cols) return;

            int maxDiagVal = matrix[0, 0];
            int maxDiagRow = 0;
            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, i] > maxDiagVal)
                {
                    maxDiagVal = matrix[i, i];
                    maxDiagRow = i;
                }
            }

            int negRow = -1;
            for (int i = 0; i < rows; i++)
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (cols < 2 || array == null || array.Length != cols) return;

            int targetCol = cols - 2;
            int maxVal = matrix[0, targetCol];
            int maxRow = 0;

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, targetCol] > maxVal)
                {
                    maxVal = matrix[i, targetCol];
                    maxRow = i;
                }
            }

            for (int j = 0; j < cols; j++)
            {
                matrix[maxRow, j] = array[j];
            }
            // end
        }

        public void Task8(int[,] matrix)
        {
            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                int maxVal = matrix[0, j];
                int maxRow = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxRow = i;
                    }
                }

                if (maxRow < rows / 2)
                {
                    int sum = 0;
                    for (int i = maxRow + 1; i < rows; i++)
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows - 1; i += 2)
            {
                int maxCol1 = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxCol1])
                    {
                        maxCol1 = j;
                    }
                }

                int maxCol2 = 0;
                for (int j = 1; j < cols; j++)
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != cols) return;

            int maxDiagVal = matrix[0, 0];
            int maxDiagRow = 0;
            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, i] > maxDiagVal)
                {
                    maxDiagVal = matrix[i, i];
                    maxDiagRow = i;
                }
            }

            for (int i = 0; i < maxDiagRow; i++)
            {
                for (int j = i + 1; j < cols; j++)
                {
                    matrix[i, j] = 0;
                }
            }
            // end

        }
        public void Task11(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[] posCounts = new int[rows];
            int[] rowOrder = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                rowOrder[i] = i;
                int count = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0) count++;
                }
                posCounts[i] = count;
            }

            // Устойчивая сортировка (вставками) по убыванию
            for (int i = 1; i < rows; i++)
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

            int[,] temp = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                int srcRow = rowOrder[i];
                for (int j = 0; j < cols; j++)
                {
                    temp[i, j] = matrix[srcRow, j];
                }
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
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
            int rows = array.Length;
            double[] rowAverages = new double[rows];
            double totalSum = 0;
            int totalCount = 0;

            for (int i = 0; i < rows; i++)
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
            for (int i = 0; i < rows; i++)
            {
                if (rowAverages[i] >= globalAverage)
                {
                    keepCount++;
                }
            }

            answer = new int[keepCount][];
            int idx = 0;
            for (int i = 0; i < rows; i++)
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
