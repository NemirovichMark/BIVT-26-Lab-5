namespace Lab5
{
    public class White
    {
        public double Task1(int[,] matrix)
        {
            double average = 0;

            // code here
            long sum = 0;
            int positiveCount = 0;

            foreach (int value in matrix)
            {
                if (value > 0)
                {
                    sum += value;
                    positiveCount++;
                }
            }

            if (positiveCount > 0)
            {
                average = (double)sum / positiveCount;
            }
            // end

            return average;
        }

        public (int row, int col) Task2(int[,] matrix)
        {
            int row = 0;
            int col = 0;

            // code here
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);

            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    if (matrix[i, j] < matrix[row, col])
                    {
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
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);
            if (k < 0 || k >= columnCount)
            {
                return;
            }

            int maxRow = 0;
            for (int row = 1; row < rowCount; row++)
            {
                if (matrix[row, k] > matrix[maxRow, k])
                {
                    maxRow = row;
                }
            }

            if (maxRow == 0)
            {
                return;
            }

            for (int col = 0; col < columnCount; col++)
            {
                int temp = matrix[0, col];
                matrix[0, col] = matrix[maxRow, col];
                matrix[maxRow, col] = temp;
            }
            // end
        }

        public int[,] Task4(int[,] matrix)
        {
            int[,] answer;

            // code here
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);
            int minRow = 0;

            for (int row = 1; row < rowCount; row++)
            {
                if (matrix[row, 0] < matrix[minRow, 0])
                {
                    minRow = row;
                }
            }

            answer = new int[rowCount - 1, columnCount];
            int resultRow = 0;

            for (int row = 0; row < rowCount; row++)
            {
                if (row == minRow)
                {
                    continue;
                }

                for (int col = 0; col < columnCount; col++)
                {
                    answer[resultRow, col] = matrix[row, col];
                }
                resultRow++;
            }
            // end

            return answer;
        }

        public int Task5(int[,] matrix)
        {
            int sum = 0;

            // code here
            int size = matrix.GetLength(0);
            if (size == matrix.GetLength(1))
            {
                for (int i = 0; i < size; i++)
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
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);

            for (int row = 0; row < rowCount; row++)
            {
                // Перед отрицательным числом в первом столбце нет элементов для обмена.
                if (matrix[row, 0] < 0)
                {
                    continue;
                }

                int maxCol = 0;
                int lastNegativeCol = -1;

                for (int col = 1; col < columnCount; col++)
                {
                    int value = matrix[row, col];
                    if (value < 0)
                    {
                        lastNegativeCol = col;
                    }
                    else if (lastNegativeCol == -1 && value > matrix[row, maxCol])
                    {
                        maxCol = col;
                    }
                }

                if (lastNegativeCol >= 0)
                {
                    int temp = matrix[row, maxCol];
                    matrix[row, maxCol] = matrix[row, lastNegativeCol];
                    matrix[row, lastNegativeCol] = temp;
                }
            }
            // end
        }

        public int[] Task7(int[,] matrix)
        {
            int[] negatives;

            // code here
            int count = 0;
            foreach (int value in matrix)
            {
                if (value < 0)
                {
                    count++;
                }
            }

            // При count == 0 получится пустой массив.
            negatives = new int[count];
            int index = 0;

            foreach (int value in matrix)
            {
                if (value < 0)
                {
                    negatives[index] = value;
                    index++;
                }
            }
            // end

            return negatives;
        }

        public void Task8(int[,] matrix)
        {
            // code here
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);
            if (columnCount == 1)
            {
                return;
            }

            for (int row = 0; row < rowCount; row++)
            {
                int maxCol = 0;
                for (int col = 1; col < columnCount; col++)
                {
                    if (matrix[row, col] > matrix[row, maxCol])
                    {
                        maxCol = col;
                    }
                }

                int neighborCol;
                if (maxCol == 0)
                {
                    neighborCol = 1;
                }
                else if (maxCol == columnCount - 1)
                {
                    neighborCol = maxCol - 1;
                }
                else if (matrix[row, maxCol - 1] <= matrix[row, maxCol + 1])
                {
                    neighborCol = maxCol - 1;
                }
                else
                {
                    neighborCol = maxCol + 1;
                }

                matrix[row, neighborCol] *= 2;
            }
            // end
        }

        public void Task9(int[,] matrix)
        {
            // code here
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);

            for (int row = 0; row < rowCount; row++)
            {
                for (int col = 0; col < columnCount / 2; col++)
                {
                    int oppositeCol = columnCount - 1 - col;
                    int temp = matrix[row, col];
                    matrix[row, col] = matrix[row, oppositeCol];
                    matrix[row, oppositeCol] = temp;
                }
            }
            // end
        }

        public void Task10(int[,] matrix)
        {
            // code here
            int size = matrix.GetLength(0);
            if (size != matrix.GetLength(1))
            {
                return;
            }

            for (int row = size / 2; row < size; row++)
            {
                for (int col = 0; col <= row; col++)
                {
                    matrix[row, col] = 1;
                }
            }
            // end
        }

        public int[,] Task11(int[,] matrix)
        {
            int[,] answer;

            // code here
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);
            int[] keptRows = new int[rowCount];
            int keptCount = 0;

            for (int row = 0; row < rowCount; row++)
            {
                bool hasZero = false;
                for (int col = 0; col < columnCount; col++)
                {
                    if (matrix[row, col] == 0)
                    {
                        hasZero = true;
                        break;
                    }
                }

                if (!hasZero)
                {
                    keptRows[keptCount] = row;
                    keptCount++;
                }
            }

            answer = new int[keptCount, columnCount];
            for (int resultRow = 0; resultRow < keptCount; resultRow++)
            {
                int sourceRow = keptRows[resultRow];
                for (int col = 0; col < columnCount; col++)
                {
                    answer[resultRow, col] = matrix[sourceRow, col];
                }
            }
            // end

            return answer;
        }

        public void Task12(int[][] array)
        {
            // code here
            long[] rowSums = new long[array.Length];
            for (int row = 0; row < array.Length; row++)
            {
                foreach (int value in array[row])
                {
                    rowSums[row] += value;
                }
            }

            for (int end = array.Length - 1; end > 0; end--)
            {
                for (int row = 0; row < end; row++)
                {
                    // Обмен местами только при строгом неравенстве сохраняет порядок равных сумм.
                    if (rowSums[row] > rowSums[row + 1])
                    {
                        long tempSum = rowSums[row];
                        rowSums[row] = rowSums[row + 1];
                        rowSums[row + 1] = tempSum;

                        int[] tempRow = array[row];
                        array[row] = array[row + 1];
                        array[row + 1] = tempRow;
                    }
                }
            }
            // end
        }
    }
}