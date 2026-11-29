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
                if (count > 0) {
                    answer[i] = sum / count;
                } else {
                    answer[i] = 0;
                }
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
            int maxRow = 0;
            int maxCol = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[maxRow, maxCol])
                    {
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            answer = new int[rows - 1, cols - 1];
            int newRow = 0;

            for (int i = 0; i < rows; i++)
            {
                if (i == maxRow)
                {
                    continue;
                }

                int newCol = 0;

                for (int j = 0; j < cols; j++)
                {
                    if (j == maxCol)
                    {
                        continue;
                    }

                    answer[newRow, newCol] = matrix[i, j];
                    newCol++;
                }

                newRow++;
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
                int maxCol = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxCol])
                    {
                        maxCol = j;
                    }
                }

                if (maxCol == cols - 1)
                {
                    continue;
                }

                int max = matrix[i, maxCol];

                for (int j = maxCol; j < cols - 1; j++)
                {
                    matrix[i, j] = matrix[i, j + 1];
                }

                matrix[i, cols - 1] = max;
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
                int max = matrix[i, 0];

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                    }
                }

                for (int j = 0; j < cols - 1; j++)
                {
                    answer[i, j] = matrix[i, j];
                }

                answer[i, cols - 1] = max;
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
            int index = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        answer[index] = matrix[i, j];
                        index++;
                    }
                }
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);

            if (n != matrix.GetLength(1) || k < 0 || k >= n)
            {
                return;
            }

            int diagonalRow = 0;

            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[diagonalRow, diagonalRow])
                {
                    diagonalRow = i;
                }
            }

            int negativeRow = -1;

            for (int i = 0; i < n; i++)
            {
                if (matrix[i, k] < 0)
                {
                    negativeRow = i;
                    break;
                }
            }

            if (negativeRow == -1 || negativeRow == diagonalRow)
            {
                return;
            }

            for (int j = 0; j < n; j++)
            {
                int temp = matrix[diagonalRow, j];
                matrix[diagonalRow, j] = matrix[negativeRow, j];
                matrix[negativeRow, j] = temp;
            }
            // end

        }
        public void Task7(int[,] matrix, int[] array)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (cols < 2 || array == null || array.Length != cols)
            {
                return;
            }

            int maxRow = 0;

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, cols - 2] > matrix[maxRow, cols - 2])
                {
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
            int half = rows / 2;

            for (int j = 0; j < cols; j++)
            {
                int maxRow = 0;

                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > matrix[maxRow, j])
                    {
                        maxRow = i;
                    }
                }

                if (maxRow < half)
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

            for (int i = 0; i + 1 < rows; i += 2)
            {
                int maxFirst = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxFirst])
                    {
                        maxFirst = j;
                    }
                }

                int maxSecond = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i + 1, j] > matrix[i + 1, maxSecond])
                    {
                        maxSecond = j;
                    }
                }

                int temp = matrix[i, maxFirst];
                matrix[i, maxFirst] = matrix[i + 1, maxSecond];
                matrix[i + 1, maxSecond] = temp;
            }
            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);

            if (n != matrix.GetLength(1))
            {
                return;
            }

            int maxRow = 0;

            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxRow, maxRow])
                {
                    maxRow = i;
                }
            }

            for (int i = 0; i < maxRow; i++)
            {
                for (int j = i + 1; j < n; j++)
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
            int[] counts = new int[rows];
            int[] order = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                order[i] = i;

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        counts[i]++;
                    }
                }
            }

            for (int i = 1; i < rows; i++)
            {
                int key = order[i];
                int j = i - 1;

                while (j >= 0 && counts[order[j]] < counts[key])
                {
                    order[j + 1] = order[j];
                    j--;
                }

                order[j + 1] = key;
            }

            int[,] copy = (int[,])matrix.Clone();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = copy[order[i], j];
                }
            }
            // end

        }
        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;

            // code here
            int rows = array.Length;
            long totalSum = 0;
            long totalCount = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    totalSum += array[i][j];
                    totalCount++;
                }
            }

            double overallAverage = totalCount > 0 ? (double)totalSum / totalCount : 0;
            int keepCount = 0;

            for (int i = 0; i < rows; i++)
            {
                long sum = 0;

                for (int j = 0; j < array[i].Length; j++)
                {
                    sum += array[i][j];
                }

                double average = array[i].Length > 0 ? (double)sum / array[i].Length : 0;

                if (average >= overallAverage)
                {
                    keepCount++;
                }
            }

            answer = new int[keepCount][];
            int index = 0;

            for (int i = 0; i < rows; i++)
            {
                long sum = 0;

                for (int j = 0; j < array[i].Length; j++)
                {
                    sum += array[i][j];
                }

                double average = array[i].Length > 0 ? (double)sum / array[i].Length : 0;

                if (average < overallAverage)
                {
                    continue;
                }

                answer[index] = new int[array[i].Length];

                for (int j = 0; j < array[i].Length; j++)
                {
                    answer[index][j] = array[i][j];
                }

                index++;
            }
            // end

            return answer;
        }
    }
}
