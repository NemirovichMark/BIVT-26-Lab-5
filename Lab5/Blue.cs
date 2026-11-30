using System.Diagnostics.Metrics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Lab5
{
    public class Blue
    {
        public double[] Task1(int[,] matrix)
        {
            double[] answer = null;

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            double[] odin = new double[n];
            for (int i = 0; i < n; i++)
            {
                int kolvo = 0;
                double sumstr = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sumstr += matrix[i, j];
                        kolvo++;
                    }
                }
                if (kolvo > 0)
                {
                    odin[i] = sumstr / kolvo;
                }
                else
                {
                    odin[i] = 0;
                }
            }

            return odin;
        }
        public int[,] Task2(int[,] matrix)
        {
            int[,] answer = null;

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[,] odin = new int[n-1,m-1];
            int maxx = int.MinValue;
            int indstr = 0;
            int indstol = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > maxx)
                    {
                        maxx = matrix[i, j];
                        indstr = i;
                        indstol = j;
                    }
                }
            }
            int dsti = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == indstr)
                {
                    continue;
                }
                int dstj = 0;

                for (int j = 0; j < m ; j++)
                {
                    if (j == indstol)
                    {
                        continue;
                    }
                    odin[dsti, dstj] = matrix[i, j];
                    dstj++;
                }
                dsti++;
            }
            return odin;
        }
        public void Task3(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            for (int i = 0; i < n; i++)
            {
                int maxx = matrix[i, 0];
                int indstol = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > maxx)
                    {
                        maxx = matrix[i, j];
                        indstol = j;
                    }
                }
                for (int j = indstol; j < m - 1; j++)
                    {
                        matrix[i, j] = matrix[i, j + 1];
                    }
                    matrix[i, m - 1] = maxx;
                }

            }

        
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[,] odin = new int[n, m + 1];
            int[] maxr = new int[n];
            for (int i = 0; i < n; i++)
            {
                int maxx = matrix[i, 0];
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > maxx)
                    {
                        maxx = matrix[i, j];
                    }
                }
                maxr[i] = maxx;
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {

                odin[i, j] = matrix[i, j];

                }
                odin[i, m-1] = maxr[i];
                odin[i,m] = matrix[i, m-1];
            }

                    return odin;
        }
        public int[] Task5(int[,] matrix)
        {
            int[,] answer = null;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            
            int kolvo = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {

                    if ((i + j) % 2 != 0)
                    {
                        kolvo++;
                    }

                }
            }

            int[] numb = new int[kolvo];
            int idx = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        numb[idx] = matrix[i, j];
                        idx++;
                    }
                }    
            }
            return numb;
        }
        public void Task6(int[,] matrix, int k)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (n != m || k < 0 || k >= m)
            {
                return;
            }

            int maxd = matrix[0, 0];
            int rowmaxd = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > maxd)
                {
                    maxd = matrix[i, i];
                    rowmaxd = i;
                }
            }


            int rowneg = -1;
            for (int i = 0; i < n; i++)
            {
                if (matrix[i, k] < 0)
                {
                    rowneg = i;
                    break;
                }
            }

            if (rowneg == -1 || rowneg == rowmaxd)
            {
                return;
            }

            for (int j = 0; j < n; j++)
            {
                int temp = matrix[rowmaxd, j];
                matrix[rowmaxd, j] = matrix[rowneg, j];
                matrix[rowneg, j] = temp;
            }
        }

        
        public void Task7(int[,] matrix, int[] array)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (m < 2 || array == null || array.Length != m)
            {
                return;
            }

            int target = m - 2;
            int maxv = matrix[0, target];
            int maxr = 0;

            for (int i = 1; i < n; i++)
            {
                if (matrix[i, target] > maxv)
                {
                    maxv = matrix[i, target];
                    maxr = i;
                }
            }

            for (int j = 0; j < m; j++)
            {
                matrix[maxr, j] = array[j];
            }

        }
        public void Task8(int[,] matrix)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            for (int j = 0; j < m; j++)
            {
                int maxv = matrix[0, j];
                int maxr = 0;

                for (int i = 1; i < n; i++)
                {
                    if (matrix[i, j] > maxv)
                    {
                        maxv = matrix[i, j];
                        maxr = i;
                    }
                }

                if (maxr < n / 2)
                {
                    int summ = 0;
                    for (int i = maxr + 1; i < n; i++)
                    {
                        summ += matrix[i, j];
                    }
                    matrix[0, j] = summ;
                }
            }

        }
        public void Task9(int[,] matrix)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            for (int i = 0; i + 1 < n; i += 2)
            {
                int maxc1 = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, maxc1])
                    {
                        maxc1 = j;
                    }
                }

                int maxc2 = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i + 1, j] > matrix[i + 1, maxc2])
                    {
                        maxc2 = j;
                    }
                }

                int temp = matrix[i, maxc1];
                matrix[i, maxc1] = matrix[i + 1, maxc2];
                matrix[i + 1, maxc2] = temp;
            }

        }
        public void Task10(int[,] matrix)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            if (n != m)
            {
                return;
            }

            int maxv = matrix[0, 0];
            int maxr = 0;

            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > maxv)
                {
                    maxv = matrix[i, i];
                    maxr = i;
                }
            }

            for (int i = 0; i < maxr; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    matrix[i, j] = 0;
                }
            }

        }
        public void Task11(int[,] matrix)
        {

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int[] posCount = new int[n];

            for (int i = 0; i < n; i++)
            {
                int kolvo = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        kolvo++;
                    }
                }
                posCount[i] = kolvo;
            }

            for (int i = 0; i < n - 1; i++)
            {
                for (int k = 0; k < n - 1 - i; k++)
                {
                    if (posCount[k] < posCount[k + 1])
                    {
                        int tempCount = posCount[k];
                        posCount[k] = posCount[k + 1];
                        posCount[k + 1] = tempCount;

                        for (int j = 0; j < m; j++)
                        {
                            int tempVal = matrix[k, j];
                            matrix[k, j] = matrix[k + 1, j];
                            matrix[k + 1, j] = tempVal;
                        }
                    }
                }
            }

        }
        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;

            double totalSum = 0;
            int totalCount = 0;
            double[] rowAvgs = new double[array.Length];
            int keptCount = 0;

            for (int i = 0; i < array.Length; i++)
            {
                double rowSum = 0;
                for (int j = 0; j < array[i].Length; j++)
                {
                    rowSum += array[i][j];
                }

                rowAvgs[i] = array[i].Length > 0 ? rowSum / array[i].Length : 0;
                totalSum += rowSum;
                totalCount += array[i].Length;
            }

            double totalAvg = totalCount > 0 ? totalSum / totalCount : 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (rowAvgs[i] >= totalAvg)
                {
                    keptCount++;
                }
            }

            answer = new int[keptCount][];
            int idx = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (rowAvgs[i] >= totalAvg)
                {
                    answer[idx] = array[i];
                    idx++;
                }
            }

            return answer;
        }
    }
}
