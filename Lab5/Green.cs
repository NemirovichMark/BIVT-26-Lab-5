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
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int i = 0, a = 0;
            int min;
            answer = new int[n];
            while (i < n)
            {
                min = matrix[i, 0];
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                    }
                }
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] == min)
                    {
                        answer[a] = j;
                        a++;
                        break;
                    }
                }
                i++;
            }
            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int max, cols_index_max = 0, c;
            for (int i = 0; i < n; i++)
            {
                c = 0;
                max = matrix[i, 0];
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                    }
                }
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] == max)
                    {
                        cols_index_max = j;
                        break;
                    }
                }
                for (int j = 0; j < cols_index_max; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        c++;
                    }
                }
                if (c != 0)
                {
                    for (int j = 0; j < cols_index_max; j++)
                    {
                        if (matrix[i, j] < 0)
                        { 
                            matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / max);
                        }
                    }
                }
                
            }
            // end

        }
        public void Task3(int[,] matrix, int k)
        {

            // code here
            int a = 0;
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int[] help1 = new int[m];
            if (n == m && k >= 0 && k < m)
            {
                for (int i = 0; i < n; i++)
                {
                    help1[a] = matrix[i, a];
                    a++;
                }
                int max = help1[0], index = 0;
                for (int i = 0; i < m; i++)
                {
                    if (help1[i] > max)
                    {
                        max = help1[i];
                    }
                }
                for (int i = 0; i < m; i++)
                {
                    if (help1[i] == max)
                    {
                        index = i;
                        break;
                    }
                }
                a = 0;
                int[] helpk = new int[n];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (j == k)
                        {
                            helpk[a] = matrix[i, j];
                            a++;
                        }
                    }
                }
                a = 0;
                if (k != index)
                {
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < m; j++)
                        {
                            if (j == index)
                            {
                                matrix[i, k] = matrix[i, j];
                                matrix[i, j] = helpk[a];
                                a++;
                            }
                        }
                    }
                }
            }
            // end

        }
        public void Task4(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int max = matrix[0, 0], index_rows = 0, index_cols = 0;
            int a = 0;
            if (n == m)
            {
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, a] > max)
                    {
                        max = matrix[i, a];
                    }
                    a++;
                }
                a = 0;
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, a] == max)
                    {
                        index_rows = i;
                        index_cols = a;
                    }
                    a++;
                }
                a = 0;
                int[] help = new int[m];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (i == index_rows)
                        {
                            help[a] = matrix[i, j];
                            a++;
                        }
                    }
                }
                a = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (j == index_cols)
                        {
                            matrix[j, i] = matrix[i, j];
                            matrix[i, j] = help[a];
                            a++;
                        }
                    }
                }
            }
            // end

        }
        public int[,] Task5(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int sum, max_sum = 0, index_max_sum_str = 0;
            for (int i = 0; i < n; i++)
            {
                sum = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                    }
                }
                if (sum > max_sum)
                {
                    max_sum = sum;
                }
            }
            for (int i = 0; i < n; i++)
            {
                sum = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                    }
                }
                if (sum == max_sum)
                {
                    index_max_sum_str = i;
                    break;
                }
            }
            answer = new int[n - 1, m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (i < index_max_sum_str)
                    {
                        answer[i, j] = matrix[i, j];
                    }
                    else if (i > index_max_sum_str)
                    {
                        answer[i - 1, j] = matrix[i, j];
                    }
                }
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int c, p, min = n - 1, max = 0, count = 1;
            int index_min = 0, index_max = 0;
            for (int i = 0; i < n; i++)
            {
                c = 0;
                p = c;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        c++;
                    }
                }
                if (p == c) count++;
                if (c < min) min = c;
                if (c > max) max = c;
            }
            if (count - 1 != n)
            {
                for (int i = 0; i < n; i++)
                {
                    c = 0;
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] < 0)
                        {
                            c++;
                        }
                    }
                    if (c == min) { index_min = i; break; }
                    if (c == max) { index_max = i; break; }
                }
                for (int i = 0; i < n; i++)
                {
                    c = 0;
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] < 0)
                        {
                            c++;
                        }
                    }
                    if (c == max) { index_max = i; break; }
                }
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (i == index_min)
                    {
                        (matrix[i, j], matrix[index_max, j]) = (matrix[index_max, j], matrix[i, j]);
                    }
                }
            }

            // end

        }
        public int[,] Task7(int[,] matrix, int[] array)
        {
            int[,] answer = null;

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int min = matrix[0, 0], index = 0;
            answer = new int[n, m + 1];
            if (n == array.Length)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] < min)
                        {
                            min = matrix[i, j];
                        }
                    }
                }
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] == min)
                        {
                            index = j;
                            break;
                        }
                    }
                }
                for (int j = 0; j < m; j++)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (j <= index)
                        {
                            answer[i, j] = matrix[i, j];
                        }
                        if (j == index)
                        {
                            answer[i, j + 1] = array[i];
                        }
                        if (j > index)
                        {
                            answer[i, j + 1] = matrix[i, j];
                        }
                    }
                }    
            }
            else { return matrix; }
            // end

            return answer;
        }
        public void Task8(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int c_pol, c_otr, max;
            for (int j = 0; j < m; j++)
            {
                c_pol = 0;
                c_otr = 0;
                max = matrix[0, j];
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, j] > 0)
                    {
                        c_pol++;
                    }
                    else if (matrix[i, j] < 0)
                    {
                        c_otr++;
                    }
                }
                if (c_pol > c_otr)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (matrix[i, j] > max)
                        {
                            max = matrix[i, j];
                        }
                    }
                    for (int i = 0; i < n; i++)
                    {
                        if (matrix[i, j] == max)
                        {
                            matrix[i, j] = 0;
                            break;
                        }
                    }
                }
                else if (c_pol < c_otr)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (matrix[i, j] > max)
                        {
                            max = matrix[i, j];
                        }
                    }
                    for (int i = 0; i < n; i++)
                    {
                        if (matrix[i, j] == max)
                        {
                            matrix[i, j] = i;
                            break;
                        }
                    }
                }
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int i = 0, j = 0;
            if (n == m)//почему только квадратные матрицы?? в условии об этом ни слова((
            {
                while (i < n)
                {
                    if ((i == 0 || j == 0 || i == n - 1 || j == m - 1) && i != n && j != m)
                    {
                        matrix[i, j] = 0;
                    }
                    if (j < m)
                    {
                        j++;
                    }
                    if (j == m)
                    {
                        i++;
                        j = 0;
                    }
                }
            }
            // end

        }
        public (int[] A, int[] B) Task10(int[,] matrix)
        {
            int[] A = null, B = null;

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int lenA = 0, lenB = 0;
            if (n == m)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (i <= j)
                        {
                            lenA++;
                        }
                        if (i > j)
                        {
                            lenB++;
                        }
                    }
                }
                A = new int[lenA];
                B = new int[lenB];
                int a = 0, b = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (i <= j)
                        {
                            A[a] = matrix[i, j];
                            a++;
                        }
                        if (i > j)
                        {
                            B[b] = matrix[i, j];
                            b++;
                        }
                    }
                }
            }
            // end

            return (A, B);
        }
        public void Task11(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int[] chet = new int[n];
            int[] nechet = new int[n];
            int a = 0, b = 0;
            for (int j = 0; j < m; j++)
            {
                a = 0; b = 0;
                for (int i = 0; i < n; i++)
                {

                    if (j % 2 == 0)
                    {
                        chet[a] = matrix[i, j];
                        a++;
                    }
                    else
                    {
                        nechet[b] = matrix[i, j];
                        b++;
                    }
                }
                int k1 = 1, k2 = 2;
                while (k1 < chet.Length)
                {
                    if (k1 == 0 || chet[k1] <= chet[k1 - 1])
                    {
                        k1 = k2;
                        k2++;
                    }
                    else
                    {
                        (chet[k1], chet[k1 - 1]) = (chet[k1 - 1], chet[k1]);
                        k1--;
                    }
                }
                k1 = 1; k2 = 2;
                while (k1 < nechet.Length)
                {
                    if (k1 == 0 || nechet[k1] >= nechet[k1 - 1])
                    {
                        k1 = k2;
                        k2++;
                    }
                    else
                    {
                        (nechet[k1], nechet[k1 - 1]) = (nechet[k1 - 1], nechet[k1]);
                        k1--;
                    }
                }
                a = 0; b = 0;
                for (int i = 0; i < n; i++)
                {
                    if (j % 2 == 0)
                    {
                        matrix[i, j] = chet[a];
                        a++;
                    }
                    else
                    {
                        matrix[i, j] = nechet[b];
                        b++;
                    }
                }
            }
            // end

        }
        public void Task12(int[][] array)
        {

            // code here
            int i = 0, j = 0;
            while (i < array.Length)
            {
                if (i == 0 || array[i].Length < array[i - 1].Length)
                {
                    i = j;
                    j++;
                }
                else if (array[i].Length == array[i - 1].Length)
                {
                    int sum_i = 0, sum_i_1 = 0;
                    for (int k = 0; k < array[i].Length; k++)
                    {
                        sum_i += array[i][k];
                    }
                    for (int k = 0; k < array[i - 1].Length; k++)
                    {
                        sum_i_1 += array[i - 1][k];
                    }
                    if (sum_i > sum_i_1)
                    {
                        (array[i], array[i - 1]) = (array[i - 1], array[i]);
                        i--;
                    }
                    else { i = j; j++; }
                }
                else
                {
                    (array[i], array[i - 1]) = (array[i - 1], array[i]);
                    i--;
                }
            }
            // end

        }
    }
}
