namespace Examen_Primer_Parcial_TI;

public class Servicio
{
    private readonly IVector vector;
    public Servicio( IVector vect)
    {
        this.vector = vect;
    }

    public int orden(int i, int j){
        return vector.vector(i, j);
    }
}
