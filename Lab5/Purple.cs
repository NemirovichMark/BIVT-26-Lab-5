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
            for (int j = 0; j < m; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, j] < 0)
                        answer[j]++;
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
                int idx = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < matrix[i, idx])
                        idx = j;
                }
                int min = matrix[i, idx];
                for (int j = idx; j > 0; j--)
                {
                    matrix[i, j] = matrix[i, j - 1];
                }
                matrix[i, 0] = min;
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
                int idx = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, idx])
                        idx = j;
                }
                for (int j = 0; j < m; j++)
                {
                    if (j <= idx)
                        answer[i, j] = matrix[i, j];
                    else
                        answer[i, j + 1] = matrix[i, j];
                }
                answer[i, idx + 1] = matrix[i, idx];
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
                int idx = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, idx])
                        idx = j;
                }
                int sum = 0, cnt = 0;
                for (int j = idx + 1; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        cnt++;
                    }
                }
                if (cnt == 0) continue;
                int avg = sum / cnt;
                for (int j = 0; j < idx; j++)
                {
                    if (matrix[i, j] < 0)
                        matrix[i, j] = avg;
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
            int[] maxs = new int[n];
            for (int i = 0; i < n; i++)
            {
                int max = matrix[i, 0];
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > max)
                        max = matrix[i, j];
                }
                maxs[i] = max;
            }
            for (int i = 0; i < n; i++)
            {
                matrix[i, k] = maxs[n - 1 - i];
            }
            // end

        }
        public void Task6(int[,] matrix, int[] array)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (array.Length != m) return;
            for (int j = 0; j < m; j++)
            {
                int idx = 0;
                for (int i = 1; i < n; i++)
                {
                    if (matrix[i, j] > matrix[idx, j])
                        idx = i;
                }
                if (array[j] > matrix[idx, j])
                    matrix[idx, j] = array[j];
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
                    if (matrix[i, j] < min)
                        min = matrix[i, j];
                }
                mins[i] = min;
            }
            for (int i = 1; i < n; i++)
            {
                int k = i;
                while (k > 0 && mins[k - 1] < mins[k])
                {
                    int t = mins[k];
                    mins[k] = mins[k - 1];
                    mins[k - 1] = t;
                    for (int j = 0; j < m; j++)
                    {
                        t = matrix[k, j];
                        matrix[k, j] = matrix[k - 1, j];
                        matrix[k - 1, j] = t;
                    }
                    k--;
                }
            }
            // end

        }
        public int[] Task8(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1)) return null;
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
            if (n != matrix.GetLength(1)) return;
            if (k < 0 || k >= n) return;
            int r = 0, c = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (System.Math.Abs(matrix[i, j]) > System.Math.Abs(matrix[r, c]))
                    {
                        r = i;
                        c = j;
                    }
                }
            }
            // двигаем строку r на место k
            while (r < k)
            {
                for (int j = 0; j < n; j++)
                {
                    int t = matrix[r, j];
                    matrix[r, j] = matrix[r + 1, j];
                    matrix[r + 1, j] = t;
                }
                r++;
            }
            while (r > k)
            {
                for (int j = 0; j < n; j++)
                {
                    int t = matrix[r, j];
                    matrix[r, j] = matrix[r - 1, j];
                    matrix[r - 1, j] = t;
                }
                r--;
            }
            // двигаем столбец c на место k
            while (c < k)
            {
                for (int i = 0; i < n; i++)
                {
                    int t = matrix[i, c];
                    matrix[i, c] = matrix[i, c + 1];
                    matrix[i, c + 1] = t;
                }
                c++;
            }
            while (c > k)
            {
                for (int i = 0; i < n; i++)
                {
                    int t = matrix[i, c];
                    matrix[i, c] = matrix[i, c - 1];
                    matrix[i, c - 1] = t;
                }
                c--;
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
                    for (int t = 0; t < m; t++)
                    {
                        answer[i, j] += A[i, t] * B[t, j];
                    }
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
                int cnt = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                        cnt++;
                }
                answer[i] = new int[cnt];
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
                total += array[i].Length;
            }
            int s = 0;
            while (s * s < total)
                s++;
            answer = new int[s, s];
            int p = 0;
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    answer[p / s, p % s] = array[i][j];
                    p++;
                }
            }
            // end

            return answer;
        }
    }
}