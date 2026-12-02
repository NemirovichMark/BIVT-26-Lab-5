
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

                if (count > 0)
                {
                    answer[i] = sum / count;
                }
                else
                {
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

            int r = 0;

            for (int i = 0; i < rows; i++)
            {
                if (i == maxRow)
                {
                    continue;
                }

                int c = 0;

                for (int j = 0; j < cols; j++)
                {
                    if (j == maxCol)
                    {
                        continue;
                    }

                    answer[r, c] = matrix[i, j];
                    c++;
                }

                r++;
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
                int maxIndex = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }

                int max = matrix[i, maxIndex];

                for (int j = maxIndex; j < cols - 1; j++)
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != cols || k < 0 || k >= cols)
            {
                return;
            }

            int maxRow = 0;

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, i] > matrix[maxRow, maxRow])
                {
                    maxRow = i;
                }
            }

            int negativeRow = -1;

            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, k] < 0)
                {
                    negativeRow = i;
                    break;
                }
            }

            if (negativeRow == -1 || negativeRow == maxRow)
            {
                return;
            }

            for (int j = 0; j < cols; j++)
            {
                int temp = matrix[maxRow, j];
                matrix[maxRow, j] = matrix[negativeRow, j];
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
            int col = cols - 2;

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, col] > matrix[maxRow, col])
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
                int maxCol2 = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxCol1])
                    {
                        maxCol1 = j;
                    }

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

            if (rows != cols)
            {
                return;
            }

            int maxIndex = 0;

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, i] > matrix[maxIndex, maxIndex])
                {
                    maxIndex = i;
                }
            }

            for (int i = 0; i < maxIndex; i++)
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

            int[] counts = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        counts[i]++;
                    }
                }
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (counts[j] < counts[j + 1])
                    {
                        int tempCount = counts[j];
                        counts[j] = counts[j + 1];
                        counts[j + 1] = tempCount;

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
        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;

            // code here
            double sum = 0;
            int count = 0;

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    sum += array[i][j];
                    count++;
                }
            }

            double average = 0;

            if (count > 0)
            {
                average = sum / count;
            }

            double[] rowAverages = new double[array.Length];
            int rowCount = 0;

            for (int i = 0; i < array.Length; i++)
            {
                double rowSum = 0;

                for (int j = 0; j < array[i].Length; j++)
                {
                    rowSum += array[i][j];
                }

                if (array[i].Length > 0)
                {
                    rowAverages[i] = rowSum / array[i].Length;
                }
                else
                {
                    rowAverages[i] = 0;
                }

                if (rowAverages[i] >= average)
                {
                    rowCount++;
                }
            }

            answer = new int[rowCount][];
            int index = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (rowAverages[i] >= average)
                {
                    answer[index] = new int[array[i].Length];

                    for (int j = 0; j < array[i].Length; j++)
                    {
                        answer[index][j] = array[i][j];
                    }

                    index++;
                }
            }
            // end

            return answer;
        }
    }
}
