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
            answer = new int[matrix.GetLength(0)];


            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int min = int.MaxValue;
                int minIndex = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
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

            // code here
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int max = int.MinValue;
                int maxIndex = 0;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxIndex = j;
                    }
                }

                for (int j = 0; j < maxIndex; j++)
                {
                    if (matrix[i, j] < 0 && max != 0)
                    {
                        matrix[i, j] = (int)Math.Floor(
                            (double)matrix[i, j] / max);
                    }
                }
            }


            // end

        }
        public void Task3(int[,] matrix, int k)
        {

            // code here
            if (matrix.GetLength(0) != matrix.GetLength(1))
            {
                return;
            }

            if (k < 0 || k >= matrix.GetLength(1))
            {
                return;
            }

            int max = int.MinValue;
            int maxIndex = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, i] > max)
                {
                    max = matrix[i, i];
                    maxIndex = i;
                }
            }

            if (k != maxIndex)
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    int temp = matrix[i, k];
                    matrix[i, k] = matrix[i, maxIndex];
                    matrix[i, maxIndex] = temp;
                }
            }
            

            // end

        }
        public void Task4(int[,] matrix)
        {

            // code here
            if (matrix.GetLength(0) != matrix.GetLength(1))
            {
                return;
            }

            int max = int.MinValue;
            int maxIndex = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, i] > max)
                {
                    max = matrix[i, i];
                    maxIndex = i;
                }
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int temp = matrix[maxIndex, i];
                matrix[maxIndex, i] = matrix[i, maxIndex];
                matrix[i, maxIndex] = temp;
            }


            // end

        }
        public int[,] Task5(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int maxSum = int.MinValue;
            int maxIndex = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int sum = 0;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                    }
                }

                if (sum > maxSum)
                {
                    maxSum = sum;
                    maxIndex = i;
                }
            }

            answer = new int[matrix.GetLength(0) - 1,
                matrix.GetLength(1)];

            int k = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (i != maxIndex)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        answer[k, j] = matrix[i, j];
                    }

                    k++;
                }
            }

            // end

            return answer;
        }
        public void Task6(int[,] matrix)
        {

            // code here
            int min = int.MaxValue;
            int max = int.MinValue;

            int minIndex = 0;
            int maxIndex = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int count = 0;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        count++;
                    }
                }

                if (count < min)
                {
                    min = count;
                    minIndex = i;
                }

                if (count > max)
                {
                    max = count;
                    maxIndex = i;
                }
            }

            if (min != max)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    int temp = matrix[minIndex, j];
                    matrix[minIndex, j] = matrix[maxIndex, j];
                    matrix[maxIndex, j] = temp;
                }
            }

            // end

        }
        public int[,] Task7(int[,] matrix, int[] array)
        {
            int[,] answer = null;

            // code here
            if (array.Length != matrix.GetLength(0))
            {
                return matrix;
            }

            int min = int.MaxValue;
            int minIndex = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                        minIndex = j;
                    }
                }
            }

            answer = new int[matrix.GetLength(0),
                matrix.GetLength(1) + 1];

            for (int i = 0; i < answer.GetLength(0); i++)
            {
                for (int j = 0; j < answer.GetLength(1); j++)
                {
                    if (j <= minIndex)
                    {
                        answer[i, j] = matrix[i, j];
                    }
                    else if (j == minIndex + 1)
                    {
                        answer[i, j] = array[i];
                    }
                    else
                    {
                        answer[i, j] = matrix[i, j - 1];
                    }
                }
            }

            // end

            return answer;
        }
        public void Task8(int[,] matrix)
        {

            // code here
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                int positive = 0;
                int negative = 0;
                int max = int.MinValue;
                int maxIndex = 0;

                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    if (matrix[i, j] > 0)
                    {
                        positive++;
                    }

                    if (matrix[i, j] < 0)
                    {
                        negative++;
                    }

                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxIndex = i;
                    }
                }

                if (positive > negative)
                {
                    matrix[maxIndex, j] = 0;
                }
                else if (negative > positive)
                {
                    matrix[maxIndex, j] = maxIndex;
                }
            }

            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            if (matrix == null || matrix.Length == 0)
            {
                return;
            }

            if (matrix.GetLength(0) != matrix.GetLength(1))
            {
                return;
            }

            int n = matrix.GetLength(0);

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
            int[] A = null, B = null;

            // code here
            if (matrix == null || matrix.Length == 0 ||
                matrix.GetLength(0) != matrix.GetLength(1))
            {
                return (A, B);
            }

            int n = matrix.GetLength(0);

            A = new int[n * (n + 1) / 2];
            B = new int[n * (n - 1) / 2];

            int k = 0;
            int l = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (j >= i)
                    {
                        A[k] = matrix[i, j];
                        k++;
                    }
                    else
                    {
                        B[l] = matrix[i, j];
                        l++;
                    }
                }
            }

            // end

            return (A, B);
        }
        public void Task11(int[,] matrix)
        {

            // code here
            if (matrix == null || matrix.Length == 0)
            {
                return;
            }

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                for (int i = 0; i < matrix.GetLength(0) - 1; i++)
                {
                    for (int k = i + 1; k < matrix.GetLength(0); k++)
                    {
                        if ((j % 2 == 0 && matrix[i, j] < matrix[k, j]) ||
                            (j % 2 != 0 && matrix[i, j] > matrix[k, j]))
                        {
                            int temp = matrix[i, j];
                            matrix[i, j] = matrix[k, j];
                            matrix[k, j] = temp;
                        }
                    }
                }
            }

            // end

        }
        public void Task12(int[][] array)
        {

            // code here
            if (array == null || array.Length == 0)
            {
                return;
            }

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == null)
                {
                    return;
                }
            }

            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    int sum1 = 0;
                    int sum2 = 0;

                    for (int k = 0; k < array[i].Length; k++)
                    {
                        sum1 += array[i][k];
                    }

                    for (int k = 0; k < array[j].Length; k++)
                    {
                        sum2 += array[j][k];
                    }

                    if (array[i].Length < array[j].Length ||
                        (array[i].Length == array[j].Length &&
                         sum1 < sum2))
                    {
                        int[] temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                    }
                }
            }


            // end

        }
    }
}