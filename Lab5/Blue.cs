using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab5
{
    public class Blue
    {
        public double[] Task1(int[,] matrix)
        {
            double[] answer = null;

            int x=matrix.GetLength(0);
            int y=matrix.GetLength(1);
            double sum=0.0;
            double avg = 0;
            answer = new double[x];
            int cnt = 0;
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        cnt++;
                        sum += matrix[i, j];
                    }
                }
                if (cnt != 0) avg = sum / cnt;
                else avg = 0.0;
                answer[i]=avg;
                sum = 0;cnt = 0;
            }

            return answer;
        }
        public int[,] Task2(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            answer=new int [rows-1,cols-1];
            int max = int.MinValue;
            int maxRow=0, maxCol=0;
            int cntRow=0, cntCol=0;

            for(int i = 0; i < rows;i++)
            {
                for(int j = 0;j < cols; j++)
                {
                    if(matrix[i,j]>max)
                    {
                        max = matrix[i,j];
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }
            for(int i = 0;i<rows;i++)
            {
                if (i == maxRow) continue;
                cntCol = 0;
                for (int j = 0; j < cols; j++)
                {
                    if(j==maxCol) continue;
                    answer[cntRow,cntCol] = matrix[i,j];
                    cntCol++;
                }
                cntRow++;
            }
            // end

            return answer;
        }
        public void Task3(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            
            for(int i=0;i<rows;i++)
            {
                int maxCol = 0;
                for(int j = 0; j<cols; j++)
                {
                    if ((matrix[i, j] > matrix[i, maxCol])) maxCol = j;
                }

                int maxValue = matrix[i,maxCol];
                for (int j = maxCol; j < cols - 1; j++)
                    matrix[i, j] = matrix[i, j + 1];
                matrix[i,cols-1] = maxValue;
            }
            
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows=matrix.GetLength(0),cols=matrix.GetLength(1);
            if (cols == 0) return matrix;
            answer = new int[rows,cols+1];
            for (int i=0;i<rows;i++)
            {
                int max = matrix[i,0];
                for(int j =1;j<cols;j++)
                {
                    if (matrix[i, j] > max) max = matrix[i, j];
                }
                for(int j = 0;j<cols-1;j++)
                {
                    answer[i, j] = matrix[i, j];
                }
                answer[i, cols - 1] = max;
                answer[i,cols]= matrix[i,cols-1];
            }
            // end

            return answer;
        }
        public int[] Task5(int[,] matrix)
        {
            int[] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int count = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        count++;
                    }
                }
            }

            answer = new int[count];
            int index = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((i + j) % 2 != 0)
                    {
                        answer[index] = matrix[i, j];
                        index++;
                    }
                }
            }
            // end

            return answer;
        }
        public void Task6(int[,] matrix, int k)
        {

            // code here

            int n = matrix.GetLength(0);
            if (n == 0 || n != matrix.GetLength(1) || k < 0 || k >= n) return;

            n = matrix.GetLength(0);

            if (n == 0 || k < 0 || k >= n) return;

            int maxDiagRow = 0;
            for (int i = 1; i < n; i++)
            {
                if (matrix[i, i] > matrix[maxDiagRow, maxDiagRow])
                {
                    maxDiagRow = i;
                }
            }


            int negRow = -1;
            for (int i = 0; i < n; i++)
            {
                if (matrix[i, k] < 0)
                {
                    negRow = i;
                    break;
                }
            }


            if (negRow != -1 && maxDiagRow != negRow)
            {
                for (int j = 0; j < n; j++)
                {
                    int temp = matrix[maxDiagRow, j];
                    matrix[maxDiagRow, j] = matrix[negRow, j];
                    matrix[negRow, j] = temp;
                }
            }
        }
            // end

        public void Task7(int[,] matrix, int[] array)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols < 2 || array == null || array.Length != cols) return;

            int targetCol = cols - 2;
            int maxRow = 0;


            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, targetCol] > matrix[maxRow, targetCol])
                {
                    maxRow = i;
                }
            }

            for (int j = 0; j < cols; j++)
            {
                matrix[maxRow, j] = array[j];
            }
            // end

        }
        public void Task8(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0) return;

            for (int j = 0; j < cols; j++)
            {
                int maxRow = 0;
                for (int i = 1; i < rows; i++)
                {
                    if (matrix[i, j] > matrix[maxRow, j])
                    {
                        maxRow = i;
                    }
                }

                if (maxRow < rows / 2)
                {
                    int sum = 0;
                    for (int i = maxRow + 1; i < rows; i++)
                    {
                        sum += matrix[i, j];
                    }
                    matrix[0, j] = sum;
                }
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows < 2 || cols == 0) return;


            for (int i = 0; i + 1 < rows; i += 2)
            {

                int maxCol1 = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxCol1])
                    {
                        maxCol1 = j;
                    }
                }


                int maxCol2 = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i + 1, j] > matrix[i + 1, maxCol2])
                    {
                        maxCol2 = j;
                    }
                }

                int temp = matrix[i, maxCol1];
                matrix[i, maxCol1] = matrix[i + 1, maxCol2];
                matrix[i + 1, maxCol2] = temp;
            }
            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here
            int n = matrix.GetLength(0);
            if(n==0||n!=matrix.GetLength(1)) return;
            int maxRow = 0;
            for(int i = 1; i<n; i++)
            {
                if (matrix[i, i] > matrix[maxRow,maxRow])
                {
                    maxRow = i;
                }
            }
            for(int i = 0; i<maxRow;i++)
            {
                for (int j = i + 1; j < n; j++)
                    matrix[i, j] = 0;
            }
            // end

        }
        public void Task11(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows < 2 || cols == 0) return;

            int[] posCounts = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                int count = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        count++;
                    }
                }
                posCounts[i] = count;
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (posCounts[j] < posCounts[j + 1])
                    {
                        int tempCount = posCounts[j];
                        posCounts[j] = posCounts[j + 1];
                        posCounts[j + 1] = tempCount;

                        for (int k = 0; k < cols; k++)
                        {
                            int tempVal = matrix[j, k];
                            matrix[j, k] = matrix[j + 1, k];
                            matrix[j + 1, k] = tempVal;
                        }
                    }
                }
            }
            // end

        }
        public int[][] Task12(int[][] array)
        {
            int[][] answer = null;

            // code here
            if (array == null || array.Length == 0) return new int[0][];

            double totalSum = 0;
            int totalCount = 0;
            double[] rowAvgs = new double[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null && array[i].Length > 0)
                {
                    double rowSum = 0;
                    for (int j = 0; j < array[i].Length; j++)
                    {
                        rowSum += array[i][j];
                    }
                    rowAvgs[i] = rowSum / array[i].Length;
                    totalSum += rowSum;
                    totalCount += array[i].Length;
                }
                else
                {
                    rowAvgs[i] = 0;
                }
            }

            if (totalCount == 0) return new int[0][];

            double totalAvg = totalSum / totalCount;

            int keepCount = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null && array[i].Length > 0 && rowAvgs[i] >= totalAvg)
                {
                    keepCount++;
                }
            }

            answer = new int[keepCount][];
            int index = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null && array[i].Length > 0 && rowAvgs[i] >= totalAvg)
                {
                    answer[index] = new int[array[i].Length];
                    for (int j = 0; j < array[i].Length; j++)
                    {
                        answer[index][j] = array[i][j];
                    }
                    index++;
                }
            }
            // end

            return answer;
        }
    }
}
