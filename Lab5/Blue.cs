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
                int sum = 0;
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
                {
                    answer[i] = (double)sum / count;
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
            int columns = matrix.GetLength(1);

            if (rows == 0 || columns == 0)
            {
                answer = new int[rows, columns];
            }
            else
            {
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

                answer = new int[rows - 1, columns - 1];
                int answerRow = 0;

                for (int i = 0; i < rows; i++)
                {
                    if (i == maxRow)
                    {
                        continue;
                    }

                    int answerColumn = 0;
                    for (int j = 0; j < columns; j++)
                    {
                        if (j != maxColumn)
                        {
                            answer[answerRow, answerColumn] = matrix[i, j];
                            answerColumn++;
                        }
                    }
                    answerRow++;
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
                if (columns < 2)
                {
                    continue;
                }

                int maxColumn = 0;
                for (int j = 1; j < columns; j++)
                {
                    if (matrix[i, j] > matrix[i, maxColumn])
                    {
                        maxColumn = j;
                    }
                }

                int max = matrix[i, maxColumn];
                for (int j = maxColumn; j < columns - 1; j++)
                {
                    matrix[i, j] = matrix[i, j + 1];
                }
                matrix[i, columns - 1] = max;
            }

            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            if (columns == 0)
            {
                answer = new int[rows, 0];
            }
            else
            {
                answer = new int[rows, columns + 1];
                int insertedColumn = columns - 1;

                for (int i = 0; i < rows; i++)
                {
                    int max = matrix[i, 0];
                    for (int j = 1; j < columns; j++)
                    {
                        if (matrix[i, j] > max)
                        {
                            max = matrix[i, j];
                        }
                    }

                    for (int j = 0; j < columns; j++)
                    {
                        int answerColumn = j < insertedColumn ? j : j + 1;
                        answer[i, answerColumn] = matrix[i, j];
                    }
                    answer[i, insertedColumn] = max;
                }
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
            int count = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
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

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            if (rows == columns && rows > 0 && k >= 0 && k < columns)
            {
                int maxDiagonalRow = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, i] > matrix[maxDiagonalRow, maxDiagonalRow])
                    {
                        maxDiagonalRow = i;
                    }
                }

                int negativeRow = -1;
                for (int i = 0; i < rows && negativeRow == -1; i++)
                {
                    if (matrix[i, k] < 0)
                    {
                        negativeRow = i;
                    }
                }

                if (negativeRow != -1 && negativeRow != maxDiagonalRow)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        int temp = matrix[maxDiagonalRow, j];
                        matrix[maxDiagonalRow, j] = matrix[negativeRow, j];
                        matrix[negativeRow, j] = temp;
                    }
                }
            }

            // end

        }
        public void Task7(int[,] matrix, int[] array)
        {

            // code here

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            if (rows > 0 && columns >= 2 && array.Length == columns)
            {
                int maxRow = 0;
                int penultimateColumn = columns - 2;

                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, penultimateColumn] > matrix[maxRow, penultimateColumn])
                    {
                        maxRow = i;
                    }
                }

                for (int j = 0; j < columns; j++)
                {
                    matrix[maxRow, j] = array[j];
                }
            }

            // end

        }
        public void Task8(int[,] matrix)
        {

            // code here

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int firstHalfLength = rows / 2;

            for (int j = 0; j < columns; j++)
            {
                if (rows == 0)
                {
                    continue;
                }

                int maxRow = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > matrix[maxRow, j])
                    {
                        maxRow = i;
                    }
                }

                if (maxRow < firstHalfLength)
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
            int columns = matrix.GetLength(1);

            for (int i = 0; i + 1 < rows; i += 2)
            {
                if (columns == 0)
                {
                    continue;
                }

                int firstMaxColumn = 0;
                int secondMaxColumn = 0;

                for (int j = 1; j < columns; j++)
                {
                    if (matrix[i, j] > matrix[i, firstMaxColumn])
                    {
                        firstMaxColumn = j;
                    }
                    if (matrix[i + 1, j] > matrix[i + 1, secondMaxColumn])
                    {
                        secondMaxColumn = j;
                    }
                }

                int temp = matrix[i, firstMaxColumn];
                matrix[i, firstMaxColumn] = matrix[i + 1, secondMaxColumn];
                matrix[i + 1, secondMaxColumn] = temp;
            }

            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            if (rows == columns && rows > 0)
            {
                int maxDiagonalRow = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, i] > matrix[maxDiagonalRow, maxDiagonalRow])
                    {
                        maxDiagonalRow = i;
                    }
                }

                for (int i = 0; i < maxDiagonalRow; i++)
                {
                    for (int j = i + 1; j < columns; j++)
                    {
                        matrix[i, j] = 0;
                    }
                }
            }

            // end

        }
        public void Task11(int[,] matrix)
        {

            // code here

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[] positiveCounts = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        positiveCounts[i]++;
                    }
                }
            }

            for (int pass = 0; pass < rows - 1; pass++)
            {
                for (int i = 0; i < rows - 1 - pass; i++)
                {
                    if (positiveCounts[i] < positiveCounts[i + 1])
                    {
                        int count = positiveCounts[i];
                        positiveCounts[i] = positiveCounts[i + 1];
                        positiveCounts[i + 1] = count;

                        for (int j = 0; j < columns; j++)
                        {
                            int temp = matrix[i, j];
                            matrix[i, j] = matrix[i + 1, j];
                            matrix[i + 1, j] = temp;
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

            long total = 0;
            int elementCount = 0;

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    total += array[i][j];
                    elementCount++;
                }
            }

            if (elementCount == 0)
            {
                answer = new int[array.Length][];
                for (int i = 0; i < array.Length; i++)
                {
                    answer[i] = array[i];
                }
            }
            else
            {
                double matrixAverage = (double)total / elementCount;
                int remainingRows = 0;

                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i].Length == 0)
                    {
                        remainingRows++;
                        continue;
                    }

                    long rowSum = 0;
                    for (int j = 0; j < array[i].Length; j++)
                    {
                        rowSum += array[i][j];
                    }

                    if ((double)rowSum / array[i].Length >= matrixAverage)
                    {
                        remainingRows++;
                    }
                }

                answer = new int[remainingRows][];
                int answerRow = 0;

                for (int i = 0; i < array.Length; i++)
                {
                    long rowSum = 0;
                    for (int j = 0; j < array[i].Length; j++)
                    {
                        rowSum += array[i][j];
                    }

                    if (array[i].Length == 0 || (double)rowSum / array[i].Length >= matrixAverage)
                    {
                        answer[answerRow] = array[i];
                        answerRow++;
                    }
                }
            }

            // end

            return answer;
        }
    }
}
