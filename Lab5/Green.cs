using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Green
    {
        public int[] Task1(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[] answer = new int[n];

            // code here
            for (int i = 0; i < n; i++)
            {
                int minIndex = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < matrix[i, minIndex])
                    {
                        minIndex = j;
                    }
                }
                answer[i] = minIndex;
            }
            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // code here
            for (int i = 0; i < n; i++)
            {
                int maxIndex = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }

                int max = matrix[i, maxIndex];
                if (max == 0)
                {
                    continue;
                }

                for (int j = 0; j < maxIndex; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / max);
                    }
                }
            }
            // end

        }
        public void Task3(int[,] matrix, int k)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // code here
            if (n != m || k < 0 || k >= m)
            {
                return;
            }

            int diagonalIndex = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[diagonalIndex, diagonalIndex])
                {
                    diagonalIndex = i;
                }
            }

            if (diagonalIndex == k)
            {
                return;
            }

            for (int i = 0; i < n; i++)
            {
                int temp = matrix[i, k];
                matrix[i, k] = matrix[i, diagonalIndex];
                matrix[i, diagonalIndex] = temp;
            }
            // end

        }
        public void Task4(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // code here
            if (n != m)
            {
                return;
            }

            int diagonalIndex = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[diagonalIndex, diagonalIndex])
                {
                    diagonalIndex = i;
                }
            }

            for (int i = 0; i < n; i++)
            {
                if (i == diagonalIndex)
                {
                    continue;
                }

                int temp = matrix[diagonalIndex, i];
                matrix[diagonalIndex, i] = matrix[i, diagonalIndex];
                matrix[i, diagonalIndex] = temp;
            }
            // end

        }
        public int[,] Task5(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[,] answer = null;

            // code here
            int bestRow = 0;
            long bestSum = long.MinValue;

            for (int i = 0; i < n; i++)
            {
                long sum = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                    }
                }

                if (sum > bestSum)
                {
                    bestSum = sum;
                    bestRow = i;
                }
            }

            answer = new int[n - 1, m];
            int row = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == bestRow)
                {
                    continue;
                }

                for (int j = 0; j < m; j++)
                {
                    answer[row, j] = matrix[i, j];
                }
                row++;
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // code here
            int minRow = 0;
            int maxRow = 0;
            int minCount = int.MaxValue;
            int maxCount = int.MinValue;

            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        count++;
                    }
                }

                if (count < minCount)
                {
                    minCount = count;
                    minRow = i;
                }

                if (count > maxCount)
                {
                    maxCount = count;
                    maxRow = i;
                }
            }

            if (minRow == maxRow)
            {
                return;
            }

            for (int j = 0; j < m; j++)
            {
                int temp = matrix[minRow, j];
                matrix[minRow, j] = matrix[maxRow, j];
                matrix[maxRow, j] = temp;
            }
            // end

        }
        public int[,] Task7(int[,] matrix, int[] array)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[,] answer = null;

            // code here
            if (array == null)
            {
                return null;
            }

            if (array.Length != n)
            {
                answer = new int[n, m];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        answer[i, j] = matrix[i, j];
                    }
                }

                return answer;
            }

            int minRow = 0;
            int minColumn = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < matrix[minRow, minColumn])
                    {
                        minRow = i;
                        minColumn = j;
                    }
                }
            }

            answer = new int[n, m + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= minColumn; j++)
                {
                    answer[i, j] = matrix[i, j];
                }

                answer[i, minColumn + 1] = array[i];
                for (int j = minColumn + 1; j < m; j++)
                {
                    answer[i, j + 1] = matrix[i, j];
                }
            }
            // end

            return answer;
        }
        public void Task8(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // code here
            for (int j = 0; j < m; j++)
            {
                int positive = 0;
                int negative = 0;
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, j] > 0)
                    {
                        positive++;
                    }
                    else if (matrix[i, j] < 0)
                    {
                        negative++;
                    }
                }

                if (positive == negative)
                {
                    continue;
                }

                int maxRow = 0;
                for (int i = 1; i < n; i++)
                {
                    if (matrix[i, j] > matrix[maxRow, j])
                    {
                        maxRow = i;
                    }
                }

                if (positive > negative)
                {
                    matrix[maxRow, j] = 0;
                }
                else
                {
                    matrix[maxRow, j] = maxRow;
                }
            }
            // end

        }
        public void Task9(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // code here
            if (n != m)
            {
                return;
            }

            for (int i = 0; i < n; i++)
            {
                matrix[0, i] = 0;
                matrix[n - 1, i] = 0;
                matrix[i, 0] = 0;
                matrix[i, n - 1] = 0;
            }
            // end

        }
        public (int[] A, int[] B) Task10(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[] A = null, B = null;

            // code here
            if (n != m)
            {
                return (A, B);
            }

            A = new int[n * (n + 1) / 2];
            B = new int[n * (n - 1) / 2];

            int aIndex = 0;
            int bIndex = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (j >= i)
                    {
                        A[aIndex] = matrix[i, j];
                        aIndex++;
                    }
                    else
                    {
                        B[bIndex] = matrix[i, j];
                        bIndex++;
                    }
                }
            }
            // end

            return (A, B);
        }
        public void Task11(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // code here
            for (int j = 0; j < m; j++)
            {
                int[] column = new int[n];
                for (int i = 0; i < n; i++)
                {
                    column[i] = matrix[i, j];
                }

                Array.Sort(column);
                if (j % 2 == 0)
                {
                    Array.Reverse(column);
                }

                for (int i = 0; i < n; i++)
                {
                    matrix[i, j] = column[i];
                }
            }
            // end

        }
        public void Task12(int[][] array)
        {

            // code here
            if (array == null)
            {
                return;
            }

            for (int i = 1; i < array.Length; i++)
            {
                int[] current = array[i];
                int j = i - 1;

                while (j >= 0 && CompareRows(array[j], current) < 0)
                {
                    array[j + 1] = array[j];
                    j--;
                }

                array[j + 1] = current;
            }
            // end

        }

        private static int CompareRows(int[] left, int[] right)
        {
            int leftLength = left == null ? 0 : left.Length;
            int rightLength = right == null ? 0 : right.Length;

            if (leftLength != rightLength)
            {
                return leftLength.CompareTo(rightLength);
            }

            long leftSum = RowSum(left);
            long rightSum = RowSum(right);
            return leftSum.CompareTo(rightSum);
        }

        private static long RowSum(int[] row)
        {
            long sum = 0;
            if (row == null)
            {
                return sum;
            }

            for (int i = 0; i < row.Length; i++)
            {
                sum += row[i];
            }

            return sum;
        }
    }
}
