
using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Blue
    {
        public double[] Task1(int[,] matrix)
        {
            double[] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new double[n];
            for (int i = 0; i < n; i++)
            {
                long sum = 0;
                int count = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                    }
                }
                answer[i] = count == 0 ? 0 : (double)sum / count;
            }
            // end

            return answer;
        }

        public int[,] Task2(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int maxRow = 0, maxCol = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > matrix[maxRow, maxCol])
                    {
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            answer = new int[n - 1, m - 1];
            int ni = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == maxRow) continue;
                int nj = 0;
                for (int j = 0; j < m; j++)
                {
                    if (j == maxCol) continue;
                    answer[ni, nj] = matrix[i, j];
                    nj++;
                }
                ni++;
            }
            // end

            return answer;
        }

        public void Task3(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                int maxIdx = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIdx])
                        maxIdx = j;
                }

                int max = matrix[i, maxIdx];
                for (int j = maxIdx; j < m - 1; j++)
                    matrix[i, j] = matrix[i, j + 1];
                matrix[i, m - 1] = max;
            }
            // end

        }

        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n, m + 1];
            for (int i = 0; i < n; i++)
            {
                int max = matrix[i, 0];
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > max) max = matrix[i, j];
                }

                for (int j = 0; j < m - 1; j++)
                    answer[i, j] = matrix[i, j];
                answer[i, m - 1] = max;
                answer[i, m] = matrix[i, m - 1];
            }
            // end

            return answer;
        }

        public int[] Task5(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            int count = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if ((i + j) % 2 == 1) count++;

            answer = new int[count];
            int k = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if ((i + j) % 2 == 1)
                        answer[k++] = matrix[i, j];
            // end

            return answer;
        }

        public void Task6(int[,] matrix, int k)
        {

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1) || k < 0 || k >= n) return;

            // строка с максимальным элементом главной диагонали
            int maxRow = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxRow, maxRow])
                    maxRow = i;
            }

            // первый (сверху) отрицательный элемент в k-м столбце
            int negRow = -1;
            for (int i = 0; i < n; i++)
            {
                if (matrix[i, k] < 0)
                {
                    negRow = i;
                    break;
                }
            }

            if (negRow == -1 || negRow == maxRow) return;

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                int tmp = matrix[maxRow, j];
                matrix[maxRow, j] = matrix[negRow, j];
                matrix[negRow, j] = tmp;
            }
            // end

        }

        public void Task7(int[,] matrix, int[] array)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (m < 2 || array == null || array.Length != m) return;

            int col = m - 2;
            int rowIdx = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, col] > matrix[rowIdx, col])
                    rowIdx = i;
            }

            for (int j = 0; j < m; j++)
                matrix[rowIdx, j] = array[j];
            // end

        }

        public void Task8(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int j = 0; j < m; j++)
            {
                int maxIdx = 0;
                for (int i = 1; i < n; i++)
                {
                    if (matrix[i, j] > matrix[maxIdx, j])
                        maxIdx = i;
                }

                // первая половина столбца (округляя вниз): индексы 0 .. n/2 - 1
                if (maxIdx < n / 2)
                {
                    int sum = 0;
                    for (int i = maxIdx + 1; i < n; i++)
                        sum += matrix[i, j];
                    matrix[0, j] = sum;
                }
            }
            // end

        }

        public void Task9(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m) return;

            // пары строк: (1-я, 2-я), (3-я, 4-я), ... -> индексы (0,1), (2,3), ...
            for (int i = 0; i + 1 < n; i += 2)
            {
                int colA = 0;
                int colB = 0;
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] > matrix[i, colA]) colA = j;
                    if (matrix[i + 1, j] > matrix[i + 1, colB]) colB = j;
                }

                int tmp = matrix[i, colA];
                matrix[i, colA] = matrix[i + 1, colB];
                matrix[i + 1, colB] = tmp;
            }
            // end

        }

        public void Task10(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1)) return;

            int p = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[p, p])
                    p = i;
            }

            // строки выше строки p, элементы правее главной диагонали
            for (int i = 0; i < p; i++)
            {
                for (int j = i + 1; j < n; j++)
                    matrix[i, j] = 0;
            }
            // end

        }

        public void Task11(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            int[] counts = new int[n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    if (matrix[i, j] > 0) counts[i]++;
            }

            // устойчивая сортировка вставками по убыванию количества положительных
            for (int i = 1; i < n; i++)
            {
                int cur = i;
                while (cur > 0 && counts[cur - 1] < counts[cur])
                {
                    int tc = counts[cur - 1];
                    counts[cur - 1] = counts[cur];
                    counts[cur] = tc;

                    for (int j = 0; j < m; j++)
                    {
                        int tmp = matrix[cur - 1, j];
                        matrix[cur - 1, j] = matrix[cur, j];
                        matrix[cur, j] = tmp;
                    }
                    cur--;
                }
            }
            // end

        }

        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;

            // code here
            long total = 0;
            long count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    total += array[i][j];
                    count++;
                }
            }

            double avgAll = count == 0 ? 0 : (double)total / count;

            int keep = 0;
            bool[] remain = new bool[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                double avgRow = 0;
                if (array[i].Length > 0)
                {
                    long s = 0;
                    for (int j = 0; j < array[i].Length; j++) s += array[i][j];
                    avgRow = (double)s / array[i].Length;
                }

                if (!(avgRow < avgAll))
                {
                    remain[i] = true;
                    keep++;
                }
            }

            answer = new int[keep][];
            int k = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (remain[i])
                {
                    answer[k] = new int[array[i].Length];
                    for (int j = 0; j < array[i].Length; j++)
                        answer[k][j] = array[i][j];
                    k++;
                }
            }
            // end

            return answer;
        }
    }
}
