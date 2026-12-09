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
            int columns = matrix.GetLength(1);
            answer = new double[rows];

            for (int i = 0; i < rows; i++)
            {
                long sum = 0;
                int count = 0;
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                    }
                }
                if (count > 0)
                    answer[i] = (double)sum / count;
            }
            // end

            return answer;
        }
        public int[,] Task2(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int maxRow = 0;
            int maxColumn = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[i, j] > matrix[maxRow, maxColumn])
                    {
                        maxRow = i;
                        maxColumn = j;
                    }
                }
            }

            if (rows == 1)
            {
                answer = new int[0, 0];
            }
            else
            {
                answer = new int[rows - 1, columns - 1];
                int newRow = 0;
                for (int i = 0; i < rows; i++)
                {
                    if (i == maxRow)
                        continue;
                    int newColumn = 0;
                    for (int j = 0; j < columns; j++)
                    {
                        if (j == maxColumn)
                            continue;
                        answer[newRow, newColumn] = matrix[i, j];
                        newColumn++;
                    }
                    newRow++;
                }
            }
            // end

            return answer;
        }
        public void Task3(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int maxColumn = 0;
                for (int j = 1; j < columns; j++)
                {
                    if (matrix[i, j] > matrix[i, maxColumn])
                        maxColumn = j;
                }
                int maximum = matrix[i, maxColumn];
                for (int j = maxColumn; j < columns - 1; j++)
                    matrix[i, j] = matrix[i, j + 1];
                matrix[i, columns - 1] = maximum;
            }
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            answer = new int[rows, columns + 1];

            for (int i = 0; i < rows; i++)
            {
                int maximum = matrix[i, 0];
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[i, j] > maximum)
                        maximum = matrix[i, j];
                    if (j < columns - 1)
                        answer[i, j] = matrix[i, j];
                }
                answer[i, columns - 1] = maximum;
                answer[i, columns] = matrix[i, columns - 1];
            }
            // end

            return answer;
        }
        public int[] Task5(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            answer = new int[matrix.Length / 2];
            int index = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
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
                return;

            int maxRow = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxRow, maxRow])
                    maxRow = i;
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

            if (negativeRow != -1 && negativeRow != maxRow)
            {
                for (int j = 0; j < n; j++)
                {
                    int temp = matrix[maxRow, j];
                    matrix[maxRow, j] = matrix[negativeRow, j];
                    matrix[negativeRow, j] = temp;
                }
            }
            // end

        }
        public void Task7(int[,] matrix, int[] array)
        {

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            if (columns < 2 || array.Length != columns)
                return;

            int maxRow = 0;
            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, columns - 2] > matrix[maxRow, columns - 2])
                    maxRow = i;
            }

            for (int j = 0; j < columns; j++)
                matrix[maxRow, j] = array[j];
            // end

        }
        public void Task8(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int j = 0; j < columns; j++)
            {
                int maxRow = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > matrix[maxRow, j])
                        maxRow = i;
                }

                if (maxRow < rows / 2)
                {
                    int sum = 0;
                    for (int i = maxRow + 1; i < rows; i++)
                        sum += matrix[i, j];
                    matrix[0, j] = sum;
                }
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int i = 0; i + 1 < rows; i += 2)
            {
                int firstMax = 0;
                int secondMax = 0;
                for (int j = 1; j < columns; j++)
                {
                    if (matrix[i, j] > matrix[i, firstMax])
                        firstMax = j;
                    if (matrix[i + 1, j] > matrix[i + 1, secondMax])
                        secondMax = j;
                }

                int temp = matrix[i, firstMax];
                matrix[i, firstMax] = matrix[i + 1, secondMax];
                matrix[i + 1, secondMax] = temp;
            }
            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                return;

            int maxRow = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxRow, maxRow])
                    maxRow = i;
            }

            for (int i = 0; i < maxRow; i++)
            {
                for (int j = i + 1; j < n; j++)
                    matrix[i, j] = 0;
            }
            // end

        }
        public void Task11(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[] counts = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[i, j] > 0)
                        counts[i]++;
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

                        for (int k = 0; k < columns; k++)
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
            long totalSum = 0;
            long totalCount = 0;
            double[] rowAverages = new double[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                long sum = 0;
                for (int j = 0; j < array[i].Length; j++)
                    sum += array[i][j];
                if (array[i].Length > 0)
                    rowAverages[i] = (double)sum / array[i].Length;
                totalSum += sum;
                totalCount += array[i].Length;
            }

            double average = 0;
            if (totalCount > 0)
                average = (double)totalSum / totalCount;

            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (rowAverages[i] >= average)
                    count++;
            }

            answer = new int[count][];
            int index = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (rowAverages[i] >= average)
                {
                    answer[index] = new int[array[i].Length];
                    for (int j = 0; j < array[i].Length; j++)
                        answer[index][j] = array[i][j];
                    index++;
                }
            }
            // end

            return answer;
        }
    }
}