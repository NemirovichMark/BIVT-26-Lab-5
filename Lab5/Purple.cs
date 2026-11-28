using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Purple
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer = null;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[m];

            for (int j = 0; j < m; j++)
            {
                int c = 0;
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, j] < 0) c++;
                }
                answer[j] = c;
            }

            return answer;
        }
        public void Task2(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            for (int i = 0; i < n; i++)
            {
                int ind = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < matrix[i, ind]) ind = j;
                }

                if (ind > 0)
                {
                    int temp = matrix[i, ind];
                    for (int j = ind; j > 0; j--)
                    {
                        matrix[i, j] = matrix[i, j - 1];
                    }
                    matrix[i, 0] = temp;
                }
            }

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer = null;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n, m + 1];

            for (int i = 0; i < n; i++)
            {
                int ind = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, ind]) ind = j;
                }

                for (int j = 0; j <= ind; j++)
                {
                    answer[i, j] = matrix[i, j];
                }
                answer[i, ind + 1] = matrix[i, ind];
                for (int j = ind + 1; j < m; j++)
                {
                    answer[i, j + 1] = matrix[i, j];
                }
            }

            return answer;
        }
        public void Task4(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            for (int i = 0; i < n; i++)
            {
                int ind = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, ind]) ind = j;
                }

                int s = 0;
                int c = 0;
                for (int j = ind + 1; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        s += matrix[i, j];
                        c++;
                    }
                }

                if (c > 0)
                {
                    int avg = s / c;
                    for (int j = 0; j < ind; j++)
                    {
                        if (matrix[i, j] < 0) matrix[i, j] = avg;
                    }
                }
            }

        }
        public void Task5(int[,] matrix, int k)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (n == 0 || m == 0 || k < 0 || k >= m)
                return;

            int[] maxs = new int[n];

            for (int i = 0; i < n; i++)
            {
                int maxx = matrix[i, 0];

                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > maxx)
                        maxx = matrix[i, j];
                }

                maxs[i] = maxx;
            }

            for (int i = 0; i < n; i++)
            {
                matrix[i, k] = maxs[n - 1 - i];
            }
        }
        public void Task6(int[,] matrix, int[] array)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (matrix == null || matrix.GetLength(0) == 0 ||
                matrix.GetLength(1) == 0 || array == null ||
                array.Length != matrix.GetLength(1))
            {
                return;
            }

            for (int j = 0; j < m; j++)
            {
                int max_i = 0;
                for (int i = 1; i < n; i++)
                {
                    if (matrix[i, j] > matrix[max_i, j])
                        max_i = i;
                }

                if (array[j] > matrix[max_i, j])
                    matrix[max_i, j] = array[j];
            }
        }
        public void Task7(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (n == 0 || m == 0)
                return;

            int[] mins = new int[n];
            int[] order = new int[n];

            for (int i = 0; i < n; i++)
            {
                mins[i] = matrix[i, 0];
                order[i] = i;

                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < mins[i])
                        mins[i] = matrix[i, j];
                }
            }

            Array.Sort(order, (a, b) =>
            {
                int result = mins[b].CompareTo(mins[a]);

                if (result != 0)
                    return result;

                return a.CompareTo(b);
            });

            int[,] temp = new int[n, m];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    temp[i, j] = matrix[order[i], j];
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    matrix[i, j] = temp[i, j];
                }
            }

        }
        public int[] Task8(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (n == 0 || n != m)
                return null;

            int[] answer = new int[2 * n - 1];

            for (int k = 0; k < 2 * n - 1; k++)
            {
                int s = 0;
                int d = k - (n - 1);
                for (int i = 0; i < n; i++)
                {
                    int j = i + d;

                    if (j >= 0 && j < n)
                    {
                        s += matrix[i, j];
                    }
                }

                answer[k] = s;
            }


            return answer;
        }
        public void Task9(int[,] matrix, int k)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (n == 0 || n != m || k < 0 || k >= n)
                return;

            int maxN = 0;
            int maxM = 0;

            long maxx = Math.Abs((long)matrix[0, 0]);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    long x = Math.Abs((long)matrix[i, j]);

                    if (x > maxx)
                    {
                        maxx = x;
                        maxN = i;
                        maxM = j;
                    }
                }
            }

            while (maxN < k)
            {
                for (int j = 0; j < n; j++)
                {
                    int t = matrix[maxN, j];
                    matrix[maxN, j] = matrix[maxN + 1, j];
                    matrix[maxN + 1, j] = t;
                }

                maxN++;
            }

            while (maxN > k)
            {
                for (int j = 0; j < n; j++)
                {
                    int t = matrix[maxN, j];
                    matrix[maxN, j] = matrix[maxN - 1, j];
                    matrix[maxN - 1, j] = t;
                }

                maxN--;
            }

            while (maxM < k)
            {
                for (int i = 0; i < n; i++)
                {
                    int t = matrix[i, maxM];
                    matrix[i, maxM] = matrix[i, maxM + 1];
                    matrix[i, maxM + 1] = t;
                }

                maxM++;
            }

            while (maxM > k)
            {
                for (int i = 0; i < n; i++)
                {
                    int t = matrix[i, maxM];
                    matrix[i, maxM] = matrix[i, maxM - 1];
                    matrix[i, maxM - 1] = t;
                }

                maxM--;
            }
        }

        public int[,] Task10(int[,] A, int[,] B)
        {
            int n1 = A.GetLength(0);
            int m1 = A.GetLength(1);
            int n2 = B.GetLength(0);
            int m2 = B.GetLength(1);

            if (m1 != n2)
                return null;

            int[,] answer = new int[n1, m2];

            for (int i = 0; i < n1; i++)
            {
                for (int j = 0; j < m2; j++)
                {
                    int s = 0;

                    for (int k = 0; k < m1; k++)
                    {
                        s += A[i, k] * B[k, j];
                    }

                    answer[i, j] = s;
                }
            }

            return answer;
        }
        public int[][] Task11(int[,] matrix)
        {
            int[][] answer = null;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n][];

            for (int i = 0; i < n; i++)
            {
                int c = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0) c++;
                }

                answer[i] = new int[c];
                int ind = 0;

                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][ind] = matrix[i, j];
                        ind++;
                    }
                }
            }

            return answer;
        }
        public int[,] Task12(int[][] array)
        {
            int[,] answer = null;
            int t = 0;
            for (int i = 0; i < array.Length; i++)
            {
                t += array[i].Length;
            }

            int n = 1;
            while (n * n < t) n++;

            answer = new int[n, n];
            int r = 0;
            int c = 0;

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    answer[r, c] = array[i][j];
                    c++;
                    if (c == n)
                    {
                        c = 0;
                        r++;
                    }
                }
            }

            return answer;
        }
    }
}
