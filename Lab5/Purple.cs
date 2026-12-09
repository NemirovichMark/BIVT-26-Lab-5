using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Purple
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[cols];
            for (int col = 0; col < cols; col++)
            {
                int c = 0;
                for (int row = 0; row < rows; row++)
                {
                    if (matrix[row, col] < 0)
                    {
                        c++;
                    }
                }
                answer[col] = c;
            }

            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int row = 0; row < rows; row++)
            {
                int min = matrix[row, 0];
                int pos = 0;
                for (int col = 0; col < cols; col++)
                {
                    if ((matrix[row, col] < min))
                    {
                        pos = col;
                        min = matrix[row, col];
                    }
                }
                for (int i = pos; i > 0; i--)
                {
                    matrix[row, i] = matrix[row, i -1 ];
                }
                matrix[row, 0] = min;
                
            }
            
            // end

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows, cols + 1];
            for (int row = 0; row < rows; row++)
            {
                int max = matrix[row, 0];
                int pos = 0;
                for (int col = 0; col < cols; col++)
                {
                    if (matrix[row, col] > max)
                    {
                        pos = col;
                        max = matrix[row, col];
                    }
                }
                for (int col = 0; col < pos + 1; col++)
                {
                    answer[row, col] = matrix[row, col];
                }
                answer[row, pos + 1] = max;
                for (int col = pos + 1; col < cols ; col++)
                {
                    answer[row, col + 1] = matrix[row, col];
                }

            }
            // end

                return answer;
        }
        public void Task4(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int row = 0; row < rows; row++)
            {
                int max = matrix[row, 0];
                int maxPos = 0;

                
                for (int col = 1; col < cols; col++)
                {
                    if (matrix[row, col] > max)
                    {
                        max = matrix[row, col];
                        maxPos = col;
                    }
                }

                
                int sum = 0;
                int count = 0;

                for (int col = maxPos + 1; col < cols; col++)
                {
                    if (matrix[row, col] > 0)
                    {
                        sum += matrix[row, col];
                        count++;
                    }
                }

                
                if (count == 0)
                {
                    continue;
                }

                
                int average = sum / count;

                
                for (int col = 0; col < maxPos; col++)
                {
                    if (matrix[row, col] < 0)
                    {
                        matrix[row, col] = average;
                    }
                }
            }
            // end

        }
        public void Task5(int[,] matrix, int k)
        {

            // code here
            if (matrix == null || matrix.Length == 0)
                return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (k < 0 || k >= cols)
                return;

            int[] maxElements = new int[rows];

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
                maxElements[i] = max;
            }

            for (int i = 0; i < rows; i++)
            {
                matrix[i, k] = maxElements[rows - 1 - i];
            }
            // end

        }
        public void Task6(int[,] matrix, int[] array)
        {

            // code here
            if (matrix.GetLength(1) != array.Length)
                return;

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                int maxIndex = 0;

                for (int i = 1; i < matrix.GetLength(0); i++)
                {
                    if (matrix[i, j] > matrix[maxIndex, j])
                    {
                        maxIndex = i;
                    }
                }

                if (array[j] > matrix[maxIndex, j])
                {
                    matrix[maxIndex, j] = array[j];
                }
            }

            // end

        }
        public void Task7(int[,] matrix)
        {

            // code here
            if (matrix == null || matrix.Length == 0)
                return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[] rowMins = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int min = matrix[i, 0];
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                    }
                }
                rowMins[i] = min;
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (rowMins[j] < rowMins[j + 1])
                    {
                        int tempMin = rowMins[j];
                        rowMins[j] = rowMins[j + 1];
                        rowMins[j + 1] = tempMin;

                        for (int k = 0; k < cols; k++)
                        {
                            int tempVal = matrix[j, k];
                            matrix[j, k] = matrix[j + 1, k];
                            matrix[j + 1, k] = tempVal;
                        }
                    }
                }
            }
            // end

        }
        public int[] Task8(int[,] matrix)
        {
            int[] answer = null;

            // code here
            if (matrix == null || matrix.Length == 0)
                return answer;

            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                return answer;

            answer = new int[2 * n - 1];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    int index = (n - 1 - i) + j;
                    answer[index] += matrix[i, j];
                }
            }
            // end

            return answer;
        }
        public void Task9(int[,] matrix, int k)
        {

            // code here
            if (matrix == null || matrix.Length == 0)
                return;

            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1) || k < 0 || k >= n)
                return;

            int maxRow = 0;
            int maxCol = 0;
            int maxAbs = Math.Abs(matrix[0, 0]);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    int currentAbs = Math.Abs(matrix[i, j]);
                    if (currentAbs > maxAbs)
                    {
                        maxAbs = currentAbs;
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            while (maxRow < k)
            {
                for (int j = 0; j < n; j++)
                {
                    int temp = matrix[maxRow, j];
                    matrix[maxRow, j] = matrix[maxRow + 1, j];
                    matrix[maxRow + 1, j] = temp;
                }
                maxRow++;
            }

            while (maxRow > k)
            {
                for (int j = 0; j < n; j++)
                {
                    int temp = matrix[maxRow, j];
                    matrix[maxRow, j] = matrix[maxRow - 1, j];
                    matrix[maxRow - 1, j] = temp;
                }
                maxRow--;
            }

            while (maxCol < k)
            {
                for (int i = 0; i < n; i++)
                {
                    int temp = matrix[i, maxCol];
                    matrix[i, maxCol] = matrix[i, maxCol + 1];
                    matrix[i, maxCol + 1] = temp;
                }
                maxCol++;
            }

            while (maxCol > k)
            {
                for (int i = 0; i < n; i++)
                {
                    int temp = matrix[i, maxCol];
                    matrix[i, maxCol] = matrix[i, maxCol - 1];
                    matrix[i, maxCol - 1] = temp;
                }
                maxCol--;
            }
            // end

        }
        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer = null;

            // code here
            if (A == null || B == null || A.Length == 0 || B.Length == 0)
                return answer;

            int rowsA = A.GetLength(0);
            int colsA = A.GetLength(1);
            int rowsB = B.GetLength(0);
            int colsB = B.GetLength(1);

            if (colsA != rowsB)
                return answer;

            answer = new int[rowsA, colsB];

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < colsA; k++)
                    {
                        sum += A[i, k] * B[k, j];
                    }
                    answer[i, j] = sum;
                }
            }

            // end

            return answer;
        }
        public int[][] Task11(int[,] matrix)
        {
            int[][] answer = null;

            // code here
            

            if (matrix == null)
                return answer;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            answer = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                int positiveCount = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        positiveCount++;
                    }
                }

                answer[i] = new int[positiveCount];
                int currentIndex = 0;

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][currentIndex] = matrix[i, j];
                        currentIndex++;
                    }
                }
            }
            // end

            return answer;
        }
        public int[,] Task12(int[][] array)
        {
            int[,] answer = null;

            // code here
            if (array == null)
                return answer;

            int totalElements = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                {
                    totalElements += array[i].Length;
                }
            }

            int size = (int)Math.Ceiling(Math.Sqrt(totalElements));
            answer = new int[size, size];

            int row = 0;
            int col = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == null)
                    continue;

                for (int j = 0; j < array[i].Length; j++)
                {
                    answer[row, col] = array[i][j];
                    col++;

                    if (col == size)
                    {
                        col = 0;
                        row++;
                    }
                }
            }

            // end

            return answer;
        }
    }
}
