using System.Linq;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab5
{
    public class White
    {
        public double Task1(int[,] matrix)
        {
            double average = 0;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            double sum = 0;
            int count = 0;
            // code here
            for (int i=0; i<n;i++)
            {
                for(int j=0; j<m;j++)
                {
                    if(matrix[i,j] > 0)
                    {
                        sum += matrix[i, j];
                        count++;
                            
                    }
                }
            }
            average = sum / count;
            
            // end

            return average;
        }
        public (int row, int col) Task2(int[,] matrix)
        {
            int row = 0, col = 0;

            // code here
            for(int i=0;i<matrix.GetLength(0);i++)
            {
                for(int j=0;j<matrix.GetLength(1);j++)
                {
                    if (matrix[row,col] > matrix[i, j])
                    {
                        row = i;
                        col= j;
             
                    }
                }
            }
            // end

            return (row, col);
        }
        public void Task3(int[,] matrix, int k)
        {

            // code here
            if(matrix==null || matrix.GetLength(0)==0 || matrix.GetLength(1) == 0 || k<0 || k>=matrix.GetLength(1))
            return; 
            int max = matrix[0, k];
            int row = 0;
            for (int i = 1; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, k] > max)
                {
                    max = matrix[i, k];
                    row = i;
                }

            }
            if (row != 0)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    int a = matrix[0, j];
                    matrix[0, j] = matrix[row, j];
                    matrix[row, j] = a;
                }
            }
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            if (matrix == null) return null;

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n <= 1)
            { answer = new int[0, m]; }
            else
            {
                int row = 0;
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, 0] < matrix[row, 0])
                    {

                        row = i;
                    }
                }
                
                int[,] a = new int[n - 1, m];
                for (int i = 0; i < n-1; i++)
                {
                    if (i < row)
                    {
                        for (int j = 0; j < m; j++)
                        {
                            a[i, j] = matrix[i, j];
                        }
                    }
                    else
                    {
                        for (int j = 0; j < m; j++)
                        { a[i, j] = matrix[i + 1, j]; }
                    }
                }
                answer = a;
                // end
            }
            return answer;
        }
        public int Task5(int[,] matrix)
        {
            int sum = 0;

            // code here
            if (matrix == null) return 0;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            if (n != m) return 0;
            for(int i = 0; i<n;i++)
            {
                sum += matrix[i, i];
            }

            // end

            return sum;
        }
        public void Task6(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            
            for (int i = 0; i < rows; i++)
            {
               
                int firstNegIndex = -1;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        firstNegIndex = j;
                        break;
                    }
                }

               
                if (firstNegIndex <= 0)
                {
                    continue;
                }

                
                int maxIndex = 0;
                for (int j = 1; j < firstNegIndex; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }

                int lastNegIndex = -1;
                for (int j = cols - 1; j >= 0; j--)
                {
                    if (matrix[i, j] < 0)
                    {
                        lastNegIndex = j;
                        break;
                    }
                }

                int temp = matrix[i, maxIndex];
                matrix[i, maxIndex] = matrix[i, lastNegIndex];
                matrix[i, lastNegIndex] = temp;
            }
        }


        // end


        public int[] Task7(int[,] matrix)
        
            {
            int[] negatives = null;

            // code here
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int k = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        k++;
                    }
                }
            }
            if (k == 0)
            {
                return null;
            }
            negatives = new int[k];
            int v = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        negatives[v] = matrix[i, j];
                        v++;
                    }
                }
            }

            // end

            return negatives;
            }

        public void Task8(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (cols <= 1) return;

            for (int i = 0; i < rows; i++)
            {
                int maxIdx = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIdx])
                    {
                        maxIdx = j;
                    }
                }

                if (maxIdx == 0)
                {
                    matrix[i, 1] *= 2; // Только правый сосед
                }
                else if (maxIdx == cols - 1)
                {
                    matrix[i, cols - 2] *= 2; // Только левый сосед
                }
                else if (matrix[i, maxIdx - 1] <= matrix[i, maxIdx + 1])
                {
                    matrix[i, maxIdx - 1] *= 2; // Левый меньше или равен правому
                }
                else
                {
                    matrix[i, maxIdx + 1] *= 2; // Правый меньше левого
                }
            }
        }


            // end
        public void Task9(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols / 2; j++)
                {
                    int opposite = cols - 1 - j;
                    (matrix[i, j], matrix[i, opposite]) = (matrix[i, opposite], matrix[i, j]);
                }
            }
            // end

        }
        public void Task10(int[,] matrix)
        {
            if (matrix.GetLength(0) != matrix.GetLength(1))
            {
                return;
            }
            int n = matrix.GetLength(0);
            //int m = matrix.GetLength(1);
            for (int i = n / 2; i < n; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    matrix[i, j] = 1;
                }
            }

        } 
        public int[,] Task11(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            bool[] hasZero = new bool[rows];
            int validRows = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] == 0)
                    {
                        hasZero[i] = true;
                        break; 
                    }
                }

                if (!hasZero[i])
                {
                    validRows++;
                }
            }

            int[,] result = new int[validRows, cols];
            int newRow = 0;

            for (int i = 0; i < rows; i++)
            {
                if (hasZero[i]) continue; 

                for (int j = 0; j < cols; j++)
                {
                    result[newRow, j] = matrix[i, j];
                }
                newRow++;
            }

            return result;
            // end

 
        }
        public void Task12(int[][] array)
        {

            // code here
            if (array == null || array.Length <= 1) return;

            int n = array.Length;
            int[] sums = new int[n];
            for (int i = 0; i < n; i++)
            {
                if (array[i] == null) continue;

                foreach (int num in array[i])
                {
                    sums[i] += num;
                }
            }
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (sums[j] > sums[j + 1])
                    {
                        (sums[j], sums[j + 1]) = (sums[j + 1], sums[j]);
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    }
                }
            }
            // end

        }
    }
}