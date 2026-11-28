using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class Green
    {
        public int[] Task1(int[,] matrix)
        {
            int[] res = null;

            int rows = matrix.GetLength(0);
            
            int cols = matrix.GetLength(1);
            int idx = 0;
            int currentMin;
            res = new int[rows];

            while (idx < rows)
            {
                currentMin = matrix[idx, 0];
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[idx, j] < currentMin)
                    {
                        currentMin = matrix[idx, j];
                    }
                }

                for (int j = 0; j < cols; j++)
                {
                    if (matrix[idx, j] == currentMin)
                    {
                        res[idx] = j;
                        break;
                    }
                }
                idx++;
            }

            return res;
        }

        public void Task2(int[,] matrix)
        {
            int r = matrix.GetLength(0), c = matrix.GetLength(1);
            int maxVal, maxPos = 0, counter;

            for (int i = 0; i < r; i++)
            {
                counter = 0;
                maxVal = matrix[i, 0];
                

                for (int j = 0; j < c; j++)
                {
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                    }
                }

                for (int j = 0; j < c; j++)
                {
                    if (matrix[i, j] == maxVal)
                    {
                        maxPos = j;
                        break;
                    }
                }

                for (int j = 0; j < maxPos; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        counter++;
                    }
                }

                if (counter != 0)
                {
                    for (int j = 0; j < maxPos; j++)
                    {
                        if (matrix[i, j] < 0)
                            
                        {
                            matrix[i, j] = (int)Math.Floor((double)matrix[i, j] / maxVal);
                        }
                    }
                }
            }
        }

        public void Task3(int[,] matrix, int k)
        {
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int[] diag = new int[m];
            int ptr = 0;

            if (n == m && k >= 0 && k < m)
            {
                for (int i = 0; i < n; i++)
                {
                    diag[ptr] = matrix[i, ptr];
                    ptr++;
                }

                int maxEl = diag[0], maxIdx = 0;
                for (int i = 0; i < m; i++)
                {
                    if (diag[i] > maxEl)
                    {
                        maxEl = diag[i];
                    }
                }

                for (int i = 0; i < m; i++)
                {
                    if (diag[i] == maxEl)
                    {
                        maxIdx = i;
                        break;
                    }
                }

                ptr = 0;
                int[] targetCol = new int[n];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (j == k)
                        {
                            targetCol[ptr] = matrix[i, j];
                            ptr++;
                        }
                    }
                }

                ptr = 0;
                if (k != maxIdx)
                {
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < m; j++)
                        {
                            if (j == maxIdx)
                            {
                                matrix[i, k] = matrix[i, j];
                                matrix[i, j] = targetCol[ptr];
                                ptr++;
                            }
                        }
                    }
                }
            }
        }

        public void Task4(int[,] matrix)
        {
            
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            int maxVal = matrix[0, 0], rowIdx = 0, colIdx = 0;
            int temp = 0;

            if (rows == cols)
            {
                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, temp] > maxVal)
                    {
                        maxVal = matrix[i, temp];
                    }
                    temp++;
                }

                temp = 0;
                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, temp] == maxVal)
                    {
                        rowIdx = i;
                        colIdx = temp;
                    }
                    temp++;
                }

                temp = 0;
                int[] buffer = new int[cols];

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (i == rowIdx)
                        {
                            buffer[temp] = matrix[i, j];
                            temp++;

                            
                        }
                    }
                }

                temp = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (j == colIdx)
                        {
                            matrix[j, i] = matrix[i, j];
                            matrix[i, j] = buffer[temp];
                            temp++;
                        }
                    }
                }
            }
        }

        public int[,] Task5(int[,] matrix)
        {
            int[,] res = null;
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int s, maxS = 0, maxRowIndex = 0;

            for (int i = 0; i < n; i++)
            {
                s = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0) s += matrix[i, j];
                }
                if (s > maxS) maxS = s;


                

            for (int i = 0; i < n; i++)
            {
                
                s = 0;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] > 0) s += matrix[i, j];
                }
                if (s == maxS)
                {
                    maxRowIndex = i;
                    break;
                }
            }

            res = new int[n - 1, m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (i < maxRowIndex)
                    {
                        res[i, j] = matrix[i, j];
                    }
                    else if (i > maxRowIndex)
                    {
                        res[i - 1, j] = matrix[i, j];
                        
                    }
                }
            }

            return res;
        }
            

        public void Task6(int[,] matrix)
        {
            int r = matrix.GetLength(0), m = matrix.GetLength(1);
            int cnt, prevCnt, minNeg = r - 1, maxNeg = 0, sameCount = 1;
            int idxMin = 0, idxMax = 0;

            for (int i = 0; i < r; i++)
            {
                cnt = 0;
                prevCnt = cnt;
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] < 0) cnt++;
                }

                if (prevCnt == cnt) sameCount++;
                
                if (cnt < minNeg) minNeg = cnt;
                if (cnt > maxNeg) maxNeg = cnt;
            }

            if (sameCount - 1 != r)
            {
                for (int i = 0; i < r; i++)
                {
                    cnt = 0;
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] < 0) cnt++;
                    }
                    if (cnt == minNeg) { idxMin = i; break; }
                    
                    if (cnt == maxNeg) { idxMax = i; break; }
                }

                for (int i = 0; i < r; i++)
                {
                    cnt = 0;
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] < 0) cnt++;
                    }
                    if (cnt == maxNeg) { idxMax = i; break; }
                }
            }

            for (int i = 0; i < r; i++)
                
            {
                for (int j = 0; j < m; j++)
                {
                    if (i == idxMin)
                    {
                        int tmp = matrix[i, j];
                        matrix[i, j] = matrix[idxMax, j];
                        matrix[idxMax, j] = tmp;
                    }
                }
            }
        }

        public int[,] Task7(int[,] matrix, int[] array)
        {
            int[,] res = null;
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int minVal = matrix[0, 0], colIdx = 0;

            res = new int[n, m + 1];

            if (n == array.Length)
            {
                for (int i = 0; i < n; i++)
                    
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] < minVal)
                        {
                            minVal = matrix[i, j];
                        }
                    }
                }

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (matrix[i, j] == minVal)
                        {
                            colIdx = j;
                            break;
                        }
                    }
                }

                for (int j = 0; j < m; j++)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (j <= colIdx)
                        {
                            res[i, j] = matrix[i, j];
                            
                        }
                        if (j == colIdx)
                        {
                            res[i, j + 1] = array[i];
                        }
                        if (j > colIdx)
                        {
                            res[i, j + 1] = matrix[i, j];
                        }
                    }
                }
            }
            else { return matrix; }

            return res;
        }

        public void Task8(int[,] matrix)
        {
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            int posCnt, negCnt, maxVal;

            for (int j = 0; j < cols; j++)
            {
                posCnt = 0;
                negCnt = 0;
                maxVal = matrix[0, j];

                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, j] > 0) posCnt++;
                    
                    else if (matrix[i, j] < 0) negCnt++;
                }

                if (posCnt > negCnt)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        if (matrix[i, j] > maxVal) maxVal = matrix[i, j];
                    }
                    for (int i = 0; i < rows; i++)
                    {
                        if (matrix[i, j] == maxVal)
                        {
                            matrix[i, j] = 0;
                            break;
                        }
                    }
                }
                else if (posCnt < negCnt)
                {
                    for (int i = 0; i < rows; i++)
                    {
                        if (matrix[i, j] > maxVal) maxVal = matrix[i, j];
                    }
                    for (int i = 0; i < rows; i++)
                    {
                        if (matrix[i, j] == maxVal)
                        {
                            matrix[i, j] = i;
                            break;
                        }
                    }
                }
            }
        }

        public void Task9(int[,] matrix)
        {
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int row = 0, col = 0;

            if (n == m)
            {
                while (row < n)
                {
                    if ((row == 0 || col == 0 || row == n - 1 || col == m - 1) && row != n && col != m)
                    {
                        matrix[row, col] = 0;
                    }
                    if (col < m)
                    {
                        col++;
                    }
                    if (col == m)
                    {
                        row++;
                        col = 0;
                    }
                }
            }
        }

        public (int[] A, int[] B) Task10(int[,] matrix)
        {
            int[] arrA = null, arrB = null;
            int dim = matrix.GetLength(0), m = matrix.GetLength(1);
            int sizeA = 0, sizeB = 0;

            if (dim == m)
            {
                for (int i = 0; i < dim; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (i <= j) sizeA++;
                        if (i > j) sizeB++;
                    }
                }

                arrA = new int[sizeA];
                arrB = new int[sizeB];
                int ptrA = 0, ptrB = 0;

                for (int i = 0; i < dim; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (i <= j)
                        {
                            arrA[ptrA] = matrix[i, j];
                            ptrA++;
                        }
                        if (i > j)
                        {
                            arrB[ptrB] = matrix[i, j];
                            ptrB++;
                        }
                    }
                }
            }

            return (arrA, arrB);
        }

        public void Task11(int[,] matrix)
        {
            int n = matrix.GetLength(0), m = matrix.GetLength(1);
            int[] evenCol = new int[n];
            int[] oddCol = new int[n];
            int ptrE = 0, ptrO = 0;

            for (int j = 0; j < m; j++)
            {
                ptrE = 0; ptrO = 0;
                for (int i = 0; i < n; i++)
                {
                    if (j % 2 == 0)
                    {
                        evenCol[ptrE] = matrix[i, j];
                        ptrE++;
                    }
                    else
                    {
                        oddCol[ptrO] = matrix[i, j];
                        ptrO++;
                    }
                }

                int k1 = 1, k2 = 2;
                while (k1 < evenCol.Length)
                {
                    if (k1 == 0 || evenCol[k1] <= evenCol[k1 - 1])
                    {
                        k1 = k2;
                        k2++;
                    }
                    else
                    {
                        (evenCol[k1], evenCol[k1 - 1]) = (evenCol[k1 - 1], evenCol[k1]);
                        k1--;
                    }
                }

                k1 = 1; k2 = 2;
                while (k1 < oddCol.Length)
                {
                    if (k1 == 0 || oddCol[k1] >= oddCol[k1 - 1])
                    {
                        k1 = k2;
                        k2++;
                    }
                    else
                    {
                        (oddCol[k1], oddCol[k1 - 1]) = (oddCol[k1 - 1], oddCol[k1]);
                        k1--;
                    }
                }

                ptrE = 0; ptrO = 0;
                for (int i = 0; i < n; i++)
                {
                    if (j % 2 == 0)
                    {
                        matrix[i, j] = evenCol[ptrE];
                        ptrE++;
                    }
                    else
                    {
                        matrix[i, j] = oddCol[ptrO];
                        ptrO++;
                    }
                }
            }
        }

        public void Task12(int[][] array)
        {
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
                    int sumCurr = 0, sumPrev = 0;
                    for (int k = 0; k < array[i].Length; k++)
                    {
                        sumCurr += array[i][k];
                    }
                    for (int k = 0; k < array[i - 1].Length; k++)
                    {
                        sumPrev += array[i - 1][k];
                    }

                    if (sumCurr > sumPrev)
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
        }
    }
}
