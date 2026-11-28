using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Blue
    {
        public double[] Task1(int[,] matrix)
        {
            int ccccount = 0;
            double[] answer = null;
            answer = new double[matrix.GetLength(0)];
            for (int i = 0; i < matrix.GetLength(0);i++)
            {
                int vichet = 0;
                double a = 0;
                for (int z = 0; z < matrix.GetLength(1); z++)
                {
                    double zxc = matrix[i, z];
                    if (zxc > 0)
                    {
                        a += zxc;
                    }
                    else
                    {
                        a  += 0;
                        vichet++;
                    }
                }
                if (matrix.GetLength(1)-vichet > 0)
                {
                    answer[ccccount] = a / (matrix.GetLength(1) - vichet);
                }
                else
                {
                    answer[ccccount] = 0;
                }

                ccccount++;
            }
            
            return answer;
        }
        public int[,] Task2(int[,] matrix)
        {
            int[,] answer = null;

            if (matrix == null || matrix.GetLength(0) == 0 || matrix.GetLength(1) == 0)
            {
                answer = new int[0, 0];
                return answer;
            }

            int maxelmrow = 0;
            int maxelmcol = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int z = 0; z < matrix.GetLength(1); z++)
                {
                    if (matrix[i, z] > matrix[maxelmrow, maxelmcol])
                    {
                        maxelmrow = i;
                        maxelmcol = z;
                    }
                }
            }

            answer = new int[matrix.GetLength(0) - 1, matrix.GetLength(1) - 1];
            int row1 = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (i == maxelmrow) continue;

                int col1 = 0;
                for (int z = 0; z < matrix.GetLength(1); z++)
                {
                    if (z == maxelmcol) continue;

                    answer[row1, col1] = matrix[i, z];
                    col1++;
                }
                row1++;
            }

            return answer;
        }
        
        
        public void Task3(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int maxindex = 0;

                for (int j = 1; j < cols; j++)
                    if (matrix[i, j] > matrix[i, maxindex])
                        maxindex = j;

                int maxvalue = matrix[i, maxindex];

                for (int j = maxindex; j < cols - 1; j++)
                    matrix[i, j] = matrix[i, j + 1];

                matrix[i, cols - 1] = maxvalue;
            }

            
            
        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer = new int[rows, cols + 1];

            for (int i = 0; i < rows; i++)
            {
                int max = matrix[i, 0];

                for (int j = 1; j < cols; j++)
                    if (matrix[i, j] > max)
                        max = matrix[i, j];

                for (int j = 0; j < cols - 1; j++)
                    answer[i, j] = matrix[i, j];

                answer[i, cols - 1] = max;
                answer[i, cols] = matrix[i, cols - 1];
            }

            return answer;

        }
        public int[] Task5(int[,] matrix)
        {
            int[] answer = null;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int count = 0;

            for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                if ((i + j) % 2 != 0)
                    count++;

            answer = new int[count];
            
            int index = 0;

            for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                if ((i + j) % 2 != 0)
                    answer[index++] = matrix[i, j];


            return answer;
        }

        public void Task6(int[,] matrix, int k)
        {
            
                int n = matrix.GetLength(0);

                if (n == 0 || matrix.GetLength(1) != n || k < 0 || k >= n)
                    return;

                int drow = 0;

                for (int i = 1; i < n; i++)
                    if (matrix[i, i] > matrix[drow, drow])
                        drow = i;

                int nrow = -1;

                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, k] < 0)
                    {
                        nrow = i;
                        break;
                    }
                }

                if (nrow == -1 || nrow == drow)
                    return;
                for (int j = 0; j < n; j++)
                {
                    (matrix[drow, j], matrix[nrow, j]) = (matrix[nrow, j], matrix[drow, j]);
                }


            
        }

        public void Task7(int[,] matrix, int[] array)
        {

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (cols < 2 || array == null || array.Length != cols)
                return;

            int trow = 0;
            int max = matrix[0, cols - 2];

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, cols - 2] > max)
                {
                    max = matrix[i, cols - 2];
                    trow = i;
                }
            }

            for (int j = 0; j < cols; j++)
                matrix[trow, j] = array[j];



        }
        public void Task8(int[,] matrix)
        {

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                int mrow = 0;

                for (int i = 1; i < rows; i++)
                    if (matrix[i, j] > matrix[mrow, j])
                        mrow = i;

                if (mrow < rows / 2)
                {
                    int sum = 0;

                    for (int i = mrow + 1; i < rows; i++)
                        sum += matrix[i, j];

                    matrix[0, j] = sum;
                }
            }


        }
        public void Task9(int[,] matrix)
        {
            if (matrix == null)
                return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0)
                return;

            for (int i = 0; i + 1 < rows; i += 2)
            {
                int firstmaxcol = 0;
                int secondmaxcol = 0;

                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, firstmaxcol])
                        firstmaxcol = j;

                    if (matrix[i + 1, j] > matrix[i + 1, secondmaxcol])
                        secondmaxcol = j;
                }

                (matrix[i, firstmaxcol], matrix[i + 1, secondmaxcol]) = (matrix[i + 1, secondmaxcol], matrix[i, firstmaxcol]);
            }
        


        }
        public void Task10(int[,] matrix)
        {
            int n = matrix.GetLength(0);

            if (matrix.GetLength(1) != n)
                return;

            int mrow = 0;

            for (int i = 1; i < n; i++)
                if (matrix[i, i] > matrix[mrow, mrow])
                    mrow = i;

            for (int i = 0; i < mrow; i++)
            for (int j = i + 1; j < n; j++)
                matrix[i, j] = 0;

            return;


        }
        public void Task11(int[,] matrix)
        {

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    int count1 = 0;
                    int count2 = 0;

                    for (int c = 0; c < cols; c++)
                    {
                        if (matrix[j, c] > 0) count1++;
                        if (matrix[j + 1, c] > 0) count2++;
                    }

                    if (count1 < count2)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            (matrix[j, c], matrix[j + 1, c]) = (matrix[j + 1, c], matrix[j, c]);
                        }
                    }
                }
            }
        }
        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;

            int totalCount = 0;
            double totalSum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == null) continue;

                for (int j = 0; j < array[i].Length; j++)
                {
                    totalSum += array[i][j];
                    totalCount++;
                }
            }

            double allAverage = totalCount == 0 ? 0 : totalSum / totalCount;

            int keptRows = 0;

            for (int i = 0; i < array.Length; i++)
            {
                int rcount = array[i] == null ? 0 : array[i].Length;
                double rowSum = 0;

                if (array[i] != null)
                    for (int j = 0; j < array[i].Length; j++)
                        rowSum += array[i][j];

                double rowAverage = rcount == 0 ? 0 : rowSum / rcount;

                if (rcount > 0 && rowAverage >= allAverage)
                    keptRows++;
            }

            answer = new int[keptRows][];
            int index = 0;

            for (int i = 0; i < array.Length; i++)
            {
                int rcount = 0;
                if (array[i] != null)
                {
                    rcount = array[i].Length;
                }
                double rsum = 0;

                if (array[i] != null)
                    for (int j = 0; j < array[i].Length; j++)
                        rsum += array[i][j];

                double raverage = 0;
                if (rcount != 0)
                {
                    raverage = rsum / rcount;
                }


                if (rcount > 0 && raverage >= allAverage)
                {
                    answer[index] = new int[rcount];

                    for (int j = 0; j < rcount; j++)
                        answer[index][j] = array[i][j];

                    index++;
                }
            }

            return answer;
        }
    }
}
