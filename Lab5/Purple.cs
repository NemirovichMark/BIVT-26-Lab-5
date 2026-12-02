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

            for (int j = 0, kst = 0; j < m; j++)
            {
                for (int i = 0;  i < n; i++)
                {
                    if (matrix[i, j] < 0) { kst ++; }
                }
                answer[j] = kst;
                kst = 0;
            }

            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int min = int.MaxValue;
            int id = -1;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < min) { min = matrix[i, j]; id = j; }
                }
                for (int a = id; a > 0; a--)
                {
                    matrix[i, a] = matrix[i,a-1];
                }
                matrix[i, 0] = min;
                min = int.MaxValue;
                id = -1;
            }

            // end

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer = null;

            // code here

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int mx = int.MinValue;
            int id = -1;

            answer = new int[n, m+1];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (mx < matrix[i,j]) { mx = matrix[i, j]; id = j; }
                }
                for (int a = 0; a < m+1; a++)
                {
                    if (a<=id) { answer[i, a] = matrix[i, a]; }
                    else if (a == id+1) { answer[i, a] = mx; }
                    else { answer [i, a] = matrix[i,a-1]; }
                }
                mx = int.MinValue;
                id = -1;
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
                int mx = int.MinValue;
                int id = -1;
                for (int j = 0; j < m; j++)
                {
                    if (mx < matrix[i, j]) { mx = matrix[i, j]; id = j; }
                }

                int k = 0;
                int sum = 0;
                for (int j = id+1; j < m; j++)
                {
                    if (matrix[i, j] > 0) { sum += matrix[i, j]; k++; }
                }

                if (k > 0)
                {
                    int sr = sum / k;
                    for (int j = 0; j < id; j++)
                    {
                        if (matrix[i, j] < 0) { matrix[i, j] = sr; }
                    }
                }

            }
            // end

        }
        public void Task5(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (m > k && k >= 0)
            {
                int[] mxel = new int[n];
                for (int i = 0; i < n; i++)
                {
                    int mx = int.MinValue;

                    for (int j = 0; j < m; j++)
                    {
                        if (mx < matrix[i, j]) { mx = matrix[i, j]; }
                    }
                    mxel[i] = mx;
                }
                Array.Reverse(mxel);

                for (int i = 0; i < n; i++)
                {
                    matrix[i, k] = mxel[i];
                }
            }
            // end

        }
        public void Task6(int[,] matrix, int[] array)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (array.Length == m)
                for (int j = 0; j < m; j++)
                {
                    int mx = int.MinValue;
                    int id = -1;
                    for (int i = 0; i < n; i++)
                    {
                        if (mx < matrix[i, j]) { mx = matrix[i, j]; id = i; }
                    }
                    if (matrix[id,j] < array[j]) { matrix[id, j] = array[j]; }
                }
            // end

        }
        public void Task7(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            int[] miel = new int[n];
            int[] ind = new int[n];
            int[,] m2 = new int[n, m]; 

            for (int i = 0; i < n; i++)
            {
                int min = int.MaxValue;

                for (int j = 0; j < m; j++)
                {
                    m2[i, j] = matrix[i, j];
                    if (min > matrix[i, j]) { min = matrix[i, j]; }
                }
                miel[i] = min;
                ind[i] = i;
                
            }
            
            for (int i = 1, j = 2; i < n; )
            {
                if (i == 0 || miel[i] <= miel[i - 1])
                {
                    i = j;
                    j++;
                }
                else
                {
                    (miel[i], miel[i - 1]) = (miel[i - 1], miel[i]);
                    (ind[i], ind[i - 1]) = (ind[i - 1], ind[i]);
                    i--;
                }
            }
            for (int i = 0; i < n; ++i)
            {
                for (int j = 0; j < m; j++)
                {
                    matrix[i, j] = m2[ind[i], j];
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

            if (n == m)
            {
                answer = new int[2*n-1];
                
                for (int i = 0; i < n; i++)
                {
                    
                    for (int j = 0; j < n; j++)
                    {
                        int id = j - i + (n - 1);
                        answer[id] += matrix[i, j];
                    }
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

            if (n == m && k<n && k>=0)
            {
                int mx = 0;
                int im = -1;
                int jm = -1;

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (Math.Abs(matrix[i,j]) > Math.Abs(mx)) { mx = Math.Abs(matrix[i, j]); im = i; jm = j; }
                    }
                }
                while (im > k)
                {
                    for (int j = 0; j < n; j++)
                    {
                        int t = matrix[im, j];
                        matrix[im, j] = matrix[im - 1, j];
                        matrix[im - 1, j] = t;
                    }
                    im--;
                }
                while (im < k)
                {
                    for (int j = 0; j < n; j++)
                    {
                        int t = matrix[im, j];
                        matrix[im, j] = matrix[im + 1, j];
                        matrix[im + 1, j] = t;
                    }
                    im++;
                }
                while (jm < k)
                {
                    for (int i = 0; i < n; i++)
                    {
                        int t = matrix[im, i];
                        matrix[i, jm] = matrix[im , jm + 1];
                        matrix[i , jm + 1] = t;
                    }
                    jm++;
                }
                while (jm > k)
                {
                    for (int i = 0; i < n; i++)
                    {
                        int t = matrix[i, jm];
                        matrix[i, jm] = matrix[i , jm - 1];
                        matrix[i , jm - 1] = t;
                    }
                    jm--;
                }
            }
                // end

        }
        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer = null;

            // code here
            int na = A.GetLength(0);
            int ma = A.GetLength(1);
            int nb = B.GetLength(0);
            int mb = B.GetLength(1);

            if (ma == nb)
            {
                answer = new int[na, mb];
                int col = na * mb;

                for (int c = 0; c < col; c++)
                {
                    int i = c / mb;
                    int j = c % mb;

                    int s = 0;

                    for (int k = 0; k < ma; k++)
                    {
                        s += A[i, k] * B[k, j];
                    }
                    answer[i, j] = s;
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
                int k = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        k++;
                    }
                }
                answer[i] = new int[k];

                for (int j = 0, c = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][c] = matrix[i, j]; c++;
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
            int n = array.Length;
            int kol = 0;
            for (int i = 0; i < n; i++)
            {
                kol += array[i].Length;
            }

            int size = (int)Math.Ceiling(Math.Sqrt(kol));

            answer = new int[size, size];

            for (int i = 0, id = 0, jd = 0; i < n; i++)
            {
                int m = array[i].Length;
                for (int j = 0; j < m; j++)
                {
                    answer[id,jd] = array[i][j];
                    jd++;
                    if (jd == size)
                    {
                        jd = 0; id++;
                    }
                }
            }

            // end

            return answer;
        }
    }
}
