namespace Examen_Primer_Parcial_TI;

internal class descendente : IVector
{
    private orden ordenDescendente = new orden();
    public int vector(int n, int i, int k = 0)
    {
        return ordenDescendente.descendente(n, i);

    }
}
