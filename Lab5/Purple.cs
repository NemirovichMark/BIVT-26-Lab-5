using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Purple
    {
        public int[] Task1(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < 0) answer[j]++;
                }
            }
            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                int mi = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < matrix[i, mi]) mi = j;
                }
                int mv = matrix[i, mi];
                for (int j = mi; j > 0; j--)
                {
                    matrix[i, j] = matrix[i, j - 1];
                }
                matrix[i, 0] = mv;
            }
            // end

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n, m + 1];
            for (int i = 0; i < n; i++)
            {
                int mxi = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, mxi]) mxi = j;
                }
                for (int j = 0; j <= mxi; j++)
                {
                    answer[i, j] = matrix[i, j];
                }
                answer[i, mxi + 1] = matrix[i, mxi];
                for (int j = mxi + 1; j < m; j++)
                {
                    answer[i, j + 1] = matrix[i, j];
                }
            }
            // end

            return answer;
        }
        public void Task4(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                int mxi = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, mxi]) mxi = j;
                }
                int sum = 0;
                int count = 0;
                for (int j = mxi + 1; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                    }
                }
                if (count == 0) continue;
                int avg = sum / count;
                for (int j = 0; j < mxi; j++)
                {
                    if (matrix[i, j] < 0) matrix[i, j] = avg;
                }
            }
            // end

        }
        public void Task5(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (k < 0 || k >= m) return;
            int[] maxes = new int[n];
            for (int i = 0; i < n; i++)
            {
                int max = matrix[i, 0];
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > max) max = matrix[i, j];
                }
                maxes[i] = max;
            }
            for (int i = 0; i < n; i++)
            {
                matrix[i, k] = maxes[n - 1 - i];
            }
            // end

        }
        public void Task6(int[,] matrix, int[] array)
        {

            // code here
            if (array == null) return;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int j = 0; j < m; j++)
            {
                if (j >= array.Length) break;
                int mr = 0;
                for (int i = 1; i < n; i++)
                {
                    if (matrix[i, j] > matrix[mr, j]) mr = i;
                }
                if (array[j] > matrix[mr, j]) matrix[mr, j] = array[j];
            }
            // end

        }
        public void Task7(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[] mins = new int[n];
            for (int i = 0; i < n; i++)
            {
                int min = matrix[i, 0];
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < min) min = matrix[i, j];
                }
                mins[i] = min;
            }
            // устойчивая сортировка вставками по убыванию минимумов
            for (int i = 1; i < n; i++)
            {
                int p = i;
                while (p > 0 && mins[p - 1] < mins[p])
                {
                    int tmn = mins[p - 1];
                    mins[p - 1] = mins[p];
                    mins[p] = tmn;
                    for (int j = 0; j < m; j++)
                    {
                        int tmp = matrix[p - 1, j];
                        matrix[p - 1, j] = matrix[p, j];
                        matrix[p, j] = tmp;
                    }
                    p--;
                }
            }
            // end

        }
        public int[] Task8(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m) return null;
            answer = new int[2 * n - 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    answer[j - i + n - 1] += matrix[i, j];
                }
            }
            // end

            return answer;
        }
        public void Task9(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m) return;
            if (k < 0 || k >= n) return;
            int r = 0;
            int c = 0;
            long best = System.Math.Abs((long)matrix[0, 0]);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    long v = System.Math.Abs((long)matrix[i, j]);
                    if (v > best)
                    {
                        best = v;
                        r = i;
                        c = j;
                    }
                }
            }
            int[] ro = new int[n];
            int[] co = new int[n];
            int pr = 0;
            int pc = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == k)
                {
                    ro[i] = r;
                    co[i] = c;
                }
                else
                {
                    if (pr == r) pr++;
                    if (pc == c) pc++;
                    ro[i] = pr;
                    co[i] = pc;
                    pr++;
                    pc++;
                }
            }
            int[,] res = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    res[i, j] = matrix[ro[i], co[j]];
                }
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = res[i, j];
                }
            }
            // end

        }
        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer = null;

            // code here
            int n = A.GetLength(0);
            int m = A.GetLength(1);
            int p = B.GetLength(1);
            if (m != B.GetLength(0)) return null;
            answer = new int[n, p];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < p; j++)
                {
                    int sum = 0;
                    for (int t = 0; t < m; t++)
                    {
                        sum += A[i, t] * B[t, j];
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
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n][];
            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0) count++;
                }
                answer[i] = new int[count];
                int p = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][p] = matrix[i, j];
                        p++;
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
            int total = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null) total += array[i].Length;
            }
            int size = 0;
            while (size * size < total) size++;
            answer = new int[size, size];
            int index = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == null) continue;
                for (int j = 0; j < array[i].Length; j++)
                {
                    answer[index / size, index % size] = array[i][j];
                    index++;
                }
            }
            // end

            return answer;
        }
    }
}
