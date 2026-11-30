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

            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
 int n = matrix.GetLength(0);
 int m = matrix.GetLength (1);
 for (int i = 0;i < n; i++)
 {
     int maxIdx = 0;
     for (int j = 1;j < m; j++)
     {
         if (matrix[i,j] > matrix[i,maxIdx]) maxIdx = j;
     }
     int max = matrix[i,maxIdx];
     if (max == 0) continue;
     for (int j = 0; j < m; j++)
     {
         if (matrix[i, j] < 0)
             matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / max);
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
for (int i = 0;i < n; i++)
{
    int tmp = matrix[i, k];
    matrix[i, k] = matrix[i, maxIdx];
    matrix[i, maxIdx] = tmp;

            // end

        }
        public void Task4(int[,] matrix)
        {
int n = matrix.GetLength (0);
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

            // code here

            // end

        }
        public int[,] Task5(int[,] matrix)
        {
            int[,] answer = null;
            
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            answer = new int[n - 1, m];
            int best =0;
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
                for (int j = 0;j < m; j++)
                {
                    answer[r, j] = matrix[i, j];
                }
                r++;
            }
            return answer;

            // code here

            // end
        }
        public void Task6(int[,] matrix)
        {
            int n = matrix.GetLength(0);
int m = matrix.GetLength(1);
int[] cnt = new int[n];
int minRow =0;
int maxRow =0;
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
for (int i = 0;j < m; j++)
{
    int tmp = matrix[minRow, j];
    matrix[minRow, j] = matrix[maxRow, j];
    matrix[maxRow, j] = tmp;

            // code here

            // end

        }
        public int[,] Task7(int[,] matrix, int[] array)
        {
            int[,] answer = null;

            // code here

            // end

            return answer;
        }
        public void Task8(int[,] matrix)
        {

            // code here

            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here

            // end

        }
        public (int[] A, int[] B) Task10(int[,] matrix)
        {
            int[] A = null, B = null;

            // code here

            // end

            return (A, B);
        }
        public void Task11(int[,] matrix)
        {

            // code here

            // end

        }
        public void Task12(int[][] array)
        {

            // code here

            // end

        }
    }
}

