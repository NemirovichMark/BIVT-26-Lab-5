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
            answer = new int[matrix.GetLength(1)];
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                int z = 0;
                for (int j = 0; j < matrix.GetLength(0); j++)
                {
                    if (matrix[j,i] < 0)
                    {
                        z++;
                    }
                }
                answer[i] = z;
            }
            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int z = 1000000;
                int ind = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < z)
                    {
                        z = matrix[i, j];
                        ind = j;
                    }

                }
                for (int a = ind; a > 0; a--)
                {
                    matrix[i, a] = matrix[i, a - 1];
                }
                matrix[i, 0] = z;
            }
            // end

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new  int[rows, cols + 1];
            for (int i = 0; i < rows; i++)
            {
                int m = -100000;
                int ind = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (m <  matrix[i, j])
                    {
                        m = matrix[i, j];
                        ind = j;
                    }
                }
                int o = 0;
                for (int j = 0; j < cols  + 1; j++)
                {
                    if (j < ind + 1)
                    {
                        answer[i, j] = matrix[i, j] ;
                    }
                    else if (j == ind + 1)
                    {
                        answer[i,j] = m;
                    }
                     else if (j > ind + 1)
                    {
                        answer[i, j] = matrix[i, j - 1];
                    }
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
            for (int i = 0; i < rows; i++)
            {
                int m = -100000;
                int ind = 0;
                int sred = 0;
                int count = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (m < matrix[i, j])
                    {
                        m = matrix[i, j];
                        ind = j;
                    }
                }
                for (int j = ind + 1; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sred += matrix[i, j];
                        count++;
                    }
                }
                if (count == 0)
                {
                    continue;
                }
                else
                {
                    sred = sred / count;
                }
                for (int j = 0; j < ind; j++)
                {
                    if (matrix[i,j] < 0)
                    {
                        matrix[i, j] = sred;
                    }
                }
            }
                // end

            }
        public void Task5(int[,] matrix, int k)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] z = new int[rows];
            int n = z.Length - 1;
            if (k < 0 || k >= cols) return;
            for (int i = 0; i < rows; i++)
            {
                int m = -100000;
                int ind = 0;
                for (int j = 0; j < cols; j++)
                {
                  if (matrix[i,j] > m)
                    {
                        m = matrix[i,j];
                        ind = j;
                    }   
                }
                z[n] = m;
                n--;
            }
            for (int i = 0; i < rows; i++)
            {
                matrix[i, k] = z[i];
            }
            // end

        }
        public void Task6(int[,] matrix, int[] array)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (array.Length != cols) return;
            for (int i = 0; i < cols;i++)
            {
                int m = -10000;
                int ind = 0;
                for (int j = 0; j < rows; j++)
                {
                    if (matrix[j,i] > m)
                    {
                        m = matrix[j,i];
                        ind = j;
                    }
                }
                if (m < array[i])
                {
                    matrix[ind, i] = array[i];
                }
            }
            // end

        }
        public void Task7(int[,] matrix)
        {

            // code here
            int[,] m = new int[matrix.GetLength(0), matrix.GetLength(1)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    m[i, j] = matrix[i, j];
                }
            }
            int[,] z = new int[matrix.GetLength(0), 2];
            int p = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                z[i, 0] = p;
                p++;

            }
            int o = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int mn = int.MaxValue;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < mn)
                    {
                        mn = matrix[i, j];
                    }

                }
                z[o, 1] = mn;
                o++;
            }
            int rows = z.GetLength(0);

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (z[j, 1] < z[j + 1, 1])
                    {
                        int temp = z[j, 1];
                        z[j, 1] = z[j + 1, 1];
                        z[j + 1, 1] = temp;
                        int tempi = z[j, 0];
                        z[j, 0] = z[j + 1, 0];
                        z[j + 1, 0] = tempi;
                    }
                }
            }
            for (int i = 0; i < z.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = m[z[i, 0], j];
                }
            }
            // end

        }
        public int[] Task8(int[,] matrix)
        {
            int[] answer = null;

            // code here
            if (matrix.GetLength(0) != matrix.GetLength(1))
            {
                return null;
            }
            answer = new int[2 * matrix.GetLength(0) - 1];
            int o = 0;
            int ind = 0;
            for (int i = matrix.GetLength(0) - 1; i >= 0; i--)
            {
                for (int j = 0; j <= 0 + o; j++)
                {

                    answer[ind] += matrix[i + j, j];
                }
                o++;
                ind++;
            }
            int z = 0;

            for (int i = 0; i < matrix.GetLength(0) - 1; i++)
            {
                int n = 0;
                for (int j = 1; j < matrix.GetLength(1) - i; j++)
                {

                    answer[ind] += matrix[n, j + z];
                    n++;
                }
                ind++;
                z++;
            }

            // end

            return answer;
        }
        public void Task9(int[,] matrix, int k)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int mx = int.MinValue;
            int mrow = 0;
            int mcal = 0;
            if (k >= cols || rows != cols || k < 0)
            {
                return;
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (mx < Math.Abs(matrix[i, j]))
                    {
                        mx = Math.Abs(matrix[i, j]);
                        mrow = i;
                        mcal = j;
                    }
                }
            }

            if (mcal < k)
            {
                for (int j = mcal; j < k; j++)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        int temp = matrix[i, j];
                        matrix[i, j] = matrix[i, j + 1];
                        matrix[i, j + 1] = temp;
                    }
                }
            }
            else if (mcal > k)
            {
                for (int j = mcal; j > k; j--)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        int temp = matrix[i, j];
                        matrix[i, j] = matrix[i, j - 1];
                        matrix[i, j - 1] = temp;
                    }
                }
            }

            if (mrow < k)
            {
                for (int i = mrow; i < k; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int temp = matrix[i, j];
                        matrix[i, j] = matrix[i + 1, j];
                        matrix[i + 1, j] = temp;
                    }
                }
            }
            else if (mrow > k)
            {
                for (int i = mrow; i > k; i--)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int temp = matrix[i, j];
                        matrix[i, j] = matrix[i - 1, j];
                        matrix[i - 1, j] = temp;
                    }
                }
            }
            // end

        }
        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer = null;

            // code here
            if (A.GetLength(1) != B.GetLength(0))
            {
                return null;
            }
            answer = new int[A.GetLength(0), B.GetLength(1)];
            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    for (int k = 0; k < A.GetLength(1); k++)
                    {
                        answer[i, j] += A[i, k] * B[k, j];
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
            answer = new int[matrix.GetLength(0)][];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int count = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        count++;
                    }
                }
                answer[i] = new int[count];
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int z = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][z] = matrix[i, j];
                        z++;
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
            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                {
                    count += array[i].Length;
                }
            }
            int n = 0;
            while (n * n < count)
            {
                n++;
            }
            answer = new int[n, n];
            int r = 0;
            int c = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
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
            }

            // end

            return answer;
        }
    }
}