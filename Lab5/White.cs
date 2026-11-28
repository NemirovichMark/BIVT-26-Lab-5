namespace Lab5
{
    public class White
    {
        public double Task1(int[,] matrix)
        {
            double average = 0;

            // code here
            int n = 0;

            foreach (int x in matrix)
            {
                if (x > 0)
                {
                    average += x;
                    n++;
                }
            }

            if (n > 0)
            {
                average /= n;
            }
            // end

            return average;
        }
        public (int row, int col) Task2(int[,] matrix)
        {
            int row = 0, col = 0;

            // code here
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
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
            if (k >= 0 && k < matrix.GetLength(1))
            {
                int r = 0;

                for (int i = 1; i < matrix.GetLength(0); i++)
                {
                    if (matrix[i, k] > matrix[r, k])
                        r = i;
                }

                if (r != 0)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        int t = matrix[0, j];
                        matrix[0, j] = matrix[r, j];
                        matrix[r, j] = t;
                    }
                }
            }
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer;

            // code here
            int r = 0;

            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, 0] < matrix[r, 0])
                    r = i;
            }

            answer = new int[matrix.GetLength(0) - 1, matrix.GetLength(1)];
            int k = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (i == r)
                    continue;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    answer[k, j] = matrix[i, j];
                }

                k++;
            }
            // end

            return answer;
        }
        public int Task5(int[,] matrix)
        {
            int sum = 0;

            // code here
            if (matrix.GetLength(0) == matrix.GetLength(1))
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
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
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int max = 0;
                int k = -1;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        k = j;
                        break;
                    }

                    if (matrix[i, j] > matrix[i, max])
                        max = j;
                }

                if (k > 0)
                {
                    for (int j = k + 1; j < matrix.GetLength(1); j++)
                    {
                        if (matrix[i, j] < 0)
                            k = j;
                    }

                    int t = matrix[i, max];
                    matrix[i, max] = matrix[i, k];
                    matrix[i, k] = t;
                }
            }
            // end

        }
        public int[] Task7(int[,] matrix)
        {
            int[] negatives;

            // code here
            int n = 0;
            foreach (int x in matrix)
            {
                if (x < 0)
                    n++;
            }

            negatives = new int[n];
            int i = 0;
            foreach (int x in matrix)
            {
                if (x < 0)
                    negatives[i++] = x;
            }
            // end

            return negatives;
        }
        public void Task8(int[,] matrix)
        {

            // code here
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (matrix.GetLength(1) == 1)
                    continue;

                int max = 0;

                for (int j = 1; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > matrix[i, max])
                        max = j;
                }

                if (max == 0)
                    matrix[i, 1] *= 2;
                else if (max == matrix.GetLength(1) - 1)
                    matrix[i, max - 1] *= 2;
                else if (matrix[i, max - 1] <= matrix[i, max + 1])
                    matrix[i, max - 1] *= 2;
                else
                    matrix[i, max + 1] *= 2;
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(1);

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < n / 2; j++)
                {
                    int t = matrix[i, j];
                    matrix[i, j] = matrix[i, n - 1 - j];
                    matrix[i, n - 1 - j] = t;
                }
            }
            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);

            if (n == matrix.GetLength(1))
            {
                for (int i = n / 2; i < n; i++)
                {
                    for (int j = 0; j <= i; j++)
                    {
                        matrix[i, j] = 1;
                    }
                }
            }
            // end

        }
        public int[,] Task11(int[,] matrix)
        {
            int[,] answer;

            // code here
            bool[] zero = new bool[matrix.GetLength(0)];
            int n = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] == 0)
                    {
                        zero[i] = true;
                        break;
                    }
                }

                if (!zero[i])
                    n++;
            }

            answer = new int[n, matrix.GetLength(1)];
            int k = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (zero[i])
                    continue;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    answer[k, j] = matrix[i, j];
                }

                k++;
            }
            // end

            return answer;
        }
        public void Task12(int[][] array)
        {

            // code here
            long[] sums = new long[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    sums[i] += array[i][j];
                }
            }

            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (sums[j] > sums[j + 1])
                    {
                        long s = sums[j];
                        sums[j] = sums[j + 1];
                        sums[j + 1] = s;

                        int[] t = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = t;
                    }
                }
            }
            // end

        }
    }
}