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
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n];
            for (int i = 0; i < n; i++)
            {
                int minIdx = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < matrix[i, minIdx]) minIdx = j;
                }
                answer[i] = minIdx;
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
                int maxIdx = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIdx]) maxIdx = j;
                }
                int max = matrix[i, maxIdx];
                if (max == 0) continue;
                for (int j = 0; j < maxIdx; j++)
                {
                    if (matrix[i, j] < 0)
                        matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / max);
                }
            }
            // end

        }
        public void Task3(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m || k < 0 || k >= n) return;
            int maxIdx = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxIdx, maxIdx]) maxIdx = i;
            }
            if (maxIdx == k) return;
            for (int i = 0; i < n; i++)
            {
                int tmp = matrix[i, k];
                matrix[i, k] = matrix[i, maxIdx];
                matrix[i, maxIdx] = tmp;
            }
            // end

        }
        public void Task4(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m) return;
            int p = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[p, p]) p = i;
            }
            for (int j = 0; j < n; j++)
            {
                int tmp = matrix[p, j];
                matrix[p, j] = matrix[j, p];
                matrix[j, p] = tmp;
            }
            // end

        }
        public int[,] Task5(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n - 1, m];
            int best = 0;
            int bestSum = -1;
            for (int i = 0; i < n; i++)
            {
                int s = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0) s += matrix[i, j];
                }
                if (s > bestSum)
                {
                    bestSum = s;
                    best = i;
                }
            }
            int r = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == best) continue;
                for (int j = 0; j < m; j++)
                {
                    answer[r, j] = matrix[i, j];
                }
                r++;
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[] cnt = new int[n];
            int minRow = 0;
            int maxRow = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < 0) cnt[i]++;
                }
                if (cnt[i] < cnt[minRow]) minRow = i;
                if (cnt[i] > cnt[maxRow]) maxRow = i;
            }
            if (cnt[minRow] == cnt[maxRow]) return;
            for (int j = 0; j < m; j++)
            {
                int tmp = matrix[minRow, j];
                matrix[minRow, j] = matrix[maxRow, j];
                matrix[maxRow, j] = tmp;
            }
            // end

        }
        public int[,] Task7(int[,] matrix, int[] array)
        {
            int[,] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (array != null && array.Length == n)
            {
                answer = new int[n, m + 1];
                int minRow = 0;
                int minCol = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] < matrix[minRow, minCol])
                        {
                            minRow = i;
                            minCol = j;
                        }
                    }
                }
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j <= minCol; j++)
                    {
                        answer[i, j] = matrix[i, j];
                    }
                    answer[i, minCol + 1] = array[i];
                    for (int j = minCol + 1; j < m; j++)
                    {
                        answer[i, j + 1] = matrix[i, j];
                    }
                }
            }
            // end

            return answer;
        }
        public void Task8(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int j = 0; j < m; j++)
            {
                int pos = 0;
                int neg = 0;
                int maxRow = 0;
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, j] > 0) pos++;
                    else if (matrix[i, j] < 0) neg++;
                    if (matrix[i, j] > matrix[maxRow, j]) maxRow = i;
                }
                if (pos > neg) matrix[maxRow, j] = 0;
                else if (neg > pos) matrix[maxRow, j] = maxRow;
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m) return;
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
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n == m)
            {
                A = new int[n * (n + 1) / 2];
                B = new int[n * (n - 1) / 2];
                int a = 0;
                int b = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (j >= i) A[a++] = matrix[i, j];
                        else B[b++] = matrix[i, j];
                    }
                }
            }
            // end

            return (A, B);
        }
        public void Task11(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int j = 0; j < m; j++)
            {
                bool desc = j % 2 == 0;
                for (int i = 1; i < n; i++)
                {
                    int key = matrix[i, j];
                    int p = i - 1;
                    while (p >= 0 && (desc ? matrix[p, j] < key : matrix[p, j] > key))
                    {
                        matrix[p + 1, j] = matrix[p, j];
                        p--;
                    }
                    matrix[p + 1, j] = key;
                }
            }
            // end

        }
        public void Task12(int[][] array)
        {

            // code here
            if (array == null) return;
            int n = array.Length;
            int[] len = new int[n];
            long[] sum = new long[n];
            for (int i = 0; i < n; i++)
            {
                if (array[i] == null) continue;
                len[i] = array[i].Length;
                for (int j = 0; j < array[i].Length; j++)
                {
                    sum[i] += array[i][j];
                }
            }
            for (int i = 1; i < n; i++)
            {
                int[] keyRow = array[i];https://github.com/ballehisseinsabre-netizen/BIVT-26-Lab-5/blob/main/Lab5/Green.cs
                int keyLen = len[i];
                long keySum = sum[i];
                int p = i - 1;
                while (p >= 0 && (len[p] < keyLen || (len[p] == keyLen && sum[p] < keySum)))
                {
                    array[p + 1] = array[p];
                    len[p + 1] = len[p];
                    sum[p + 1] = sum[p];
                    p--;
                }
                array[p + 1] = keyRow;
                len[p + 1] = keyLen;
                sum[p + 1] = keySum;
            }

        }
    }
}
