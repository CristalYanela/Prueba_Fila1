namespace Examen_Primer_Parcial_TI;

public class orden
{
    int k = 0;
    public int ascendente(int n, int i)
    {
        int[] v = new int[n];
        int[] v2 = new int[n];
        bool[] b = new bool[n];
        while (i < n)
        {
            Console.Write("Ingrese valor [" + i + "]: ");
            v[i] = int.Parse(Console.ReadLine());
            i++;
        }
        if (v.Length > 0)
        {
            throw new BusinessRuleException(
                $"No ingresar numeros negativos "
             );

        }
        //ascendente
        k = 0;
        while (k < n)
        {
            int m = 999999;
            int pos = -1;

            for (i = 0; i < n; i++)
            {
                if (b[i] == false)
                {
                    if (v[i] < m)
                    {
                        m = v[i];
                        pos = i;
                    }
                }
            }

            v2[k] = pos;
            b[pos] = true;
            k++;
        }
       return k;
        for (i = 0; i < n; i++)
        {
            return k;
        }
    }
    public int descendente(int n, int i)
    {
        int[] v = new int[n];
        int[] v2 = new int[n];
        bool[] b = new bool[n];
        while (i < n)
        {
            Console.Write("Ingrese valor [" + i + "]: ");
            v[i] = int.Parse(Console.ReadLine());
            i++;
        }
        if (v.Length > 0)
        {
            throw new BusinessRuleException(
                $"No ingresar numeros negativos "
             );

        }

        //descendente
        while (k < n)
        {
            int m = -999999;
            int pos = -1;

            for (i = 0; i < n; i++)
            {
                if (b[i] == false)
                {
                    if (v[i] > m)
                    {
                        m = v[i];
                        pos = i;
                    }
                }
            }

            v2[k] = pos;
            b[pos] = true;
            k++;
        }
        return k;
        for (i = 0; i < n; i++)
        {
            return k;
        }

    }
}
