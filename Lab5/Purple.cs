using System.Diagnostics.CodeAnalysis;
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[cols];

            for (int j = 0; j < cols; j++)
            {
                int count = 0;
                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, j] < 0)
                    {
                        count++;
                    }
                }
                answer[j] = count;
            }
            // end

            return answer;
        }
        public void Task2(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int mnIdx = 0;
                int mn = matrix[i, mnIdx];
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < mn)
                    {
                        mnIdx = j;
                        mn = matrix[i, j];
                    }
                }

                if (mnIdx > 0)
                {
                    for (int j = mnIdx; j > 0; j--)
                    {
                        matrix[i, j] = matrix[i, j - 1];
                    }
                    matrix[i, 0] = mn;
                }
            }
            // end

        }
        public int[,] Task3(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows, cols + 1];

            for (int i = 0; i < rows; i++)
            {
                int mxIdx = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, mxIdx])
                    {
                        mxIdx = j;
                    }
                }


                int newIdx = 0;
                for (int j = 0; j < cols; j++)
                {
                    answer[i, newIdx] = matrix[i, j];
                    newIdx++;

                    if (j == mxIdx)
                    {
                        answer[i, newIdx] = matrix[i, j];
                        newIdx++;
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
                int mxIdx = 0;
                int sum = 0, cnt = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, mxIdx])
                    {
                        mxIdx = j;
                        sum = 0;
                        cnt = 0;
                    }
                    else if (matrix[i, j] > 0)
                    {
                        sum += matrix[i, j];
                        cnt += 1;
                    }
                }
                if (cnt != 0)
                {
                    int avg = sum / cnt;
                    for (int j = 0; j < mxIdx; j++)
                    {
                        if (matrix[i, j] < 0)
                        {
                            matrix[i, j] = avg;
                        }
                    }
                }

            }
                // end
        }
        public void Task5(int[,] matrix, int k)
        {

            // code here
            Console.WriteLine(k);
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);


            if (k < 0 || k >= cols) return;
            int[] rowMxArr = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                int mx = matrix[i, 0];
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > mx)
                    {
                        mx = matrix[i, j];
                    }
                }
                rowMxArr[rows - 1 - i] = mx;
            }
            for (int i = 0; i < rows; i++)
            {
                matrix[i, k] = rowMxArr[i];
            }
            // end

        }
        public void Task6(int[,] matrix, int[] array)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (array.Length != cols || rows < 1 || cols < 1) return;
            for (int j = 0; j < cols; j++)
                {
                    int mxIdx = 0;
                    for (int i = 1; i < rows; i++)
                    {
                        if (matrix[i, j] > matrix[mxIdx, j])
                        {
                            mxIdx = i;
                        }
                    }
                    if (array[j] > matrix[mxIdx, j])
                    {
                        matrix[mxIdx, j] = array[j];
                    }
                }
                    // end

            }
        public void Task7(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows < 1 || cols < 1) return;
            int[] rowMnArr = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                int mnIdx = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < matrix[i, mnIdx])
                    {
                        mnIdx = j;
                    }
                }
                rowMnArr[i] = matrix[i, mnIdx];
            }
            for(int k1=0; k1<rows; k1++)
            {
                for(int k2=k1+1; k2<rows; k2++)
                {
                    if (rowMnArr[k1] < rowMnArr[k2])
                    {
                        (rowMnArr[k1], rowMnArr[k2]) = (rowMnArr[k2], rowMnArr[k1]);
                        for(int j=0; j < cols ; j++)
                        {
                            (matrix[k1, j], matrix[k2, j]) = (matrix[k2, j], matrix[k1, j]);
                        }
                    }
                }
            }
                // end

            }
        public int[] Task8(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if(rows == cols && rows > 0)
            {
                int n = rows;
                answer = new int[2 * n - 1];

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        int diagIndex = j - i + (n - 1);
                        answer[diagIndex] += matrix[i, j];
                    }
                }
            }

            // end

            return answer;
        }
        public void Task9(int[,] matrix, int k)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != cols || rows <= 1 || k < 0 || k >= rows) return;
            int rIdx = 0, cIdx = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    if (Math.Abs(matrix[i, j]) > Math.Abs(matrix[rIdx, cIdx]))
                    {
                        (rIdx, cIdx) = (i, j);
                    }
                }
            }
            if (rIdx < k)
            {
                for (int i = rIdx; i < k; i++)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        (matrix[i, j], matrix[i+1, j]) = (matrix[i+1, j], matrix[i, j]);
                    }
                }
            }else if (k < rIdx)
            {
                for (int i = rIdx; i > k; i--)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        (matrix[i-1, j], matrix[i, j]) = (matrix[i, j], matrix[i-1, j]);
                    }
                }
            }

            if (cIdx < k)
            {
                for (int j = cIdx; j < k; j++)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        (matrix[i, j], matrix[i, j+1]) = (matrix[i, j+1], matrix[i, j]);
                    }
                }
            }
            else if (k < cIdx)
            {
                for (int j = cIdx; j > k; j--)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        (matrix[i, j-1], matrix[i, j]) = (matrix[i, j], matrix[i, j-1]);
                    }
                }
            }
            // end

        }
        public int[,] Task10(int[,] A, int[,] B)
        {
            int[,] answer = null;

            // code here
            int rowsA = A.GetLength(0);
            int colsA = A.GetLength(1);
            int rowsB = B.GetLength(0);
            int colsB = B.GetLength(1);

            if (colsA != rowsB || rowsA < 1 || colsA < 1 || colsB < 1) return answer;
            answer = new int[rowsA, colsB];

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    int sum = 0;
                    for (int r = 0; r < colsA; r++)
                    {
                        sum += A[i, r] * B[r, j];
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
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            answer = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                int cnt = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        cnt++;
                    }
                }
                
                answer[i] = new int[cnt];
                int index = 0;
                
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        answer[i][index] = matrix[i, j];
                        index++;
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
            if (array.Length < 1) return answer;
            int cnt = 0;
            for(int i=0; i < array.Length; i++)
            {
                for(int j=0; j < array[i].Length; j++)
                {
                    cnt++;
                }
            }
            int n = (int)Math.Ceiling(Math.Sqrt(cnt));
            answer= new int[n, n];
            int rw = 0;
            int cl = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                {
                    for (int j = 0; j < array[i].Length; j++)
                    {
                        answer[rw, cl] = array[i][j];
                        cl++;

                        if (cl == n)
                        {
                            cl = 0;
                            rw++;
                        }
                    }
                }
            }
            // end

            return answer;
        }
    }
}