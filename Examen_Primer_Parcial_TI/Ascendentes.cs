namespace Examen_Primer_Parcial_TI;

public class Ascendentes : IVector
{
    private orden ordenascende = new orden();
    public int vector(int n, int i, int k = 0)
    {
        return ordenascende.ascendente(n, i);

    }
}
