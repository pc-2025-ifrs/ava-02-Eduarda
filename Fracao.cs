public class Fracao
{
    private int _numerador;
    private int _denominador;

    public Fracao(int numerador, int denominador)
    {
        ArgumentOutOfRangeException.ThrowIfZero(denominador);
        int divisor = Matematica.MDC(numerador, denominador);
        _numerador = numerador / divisor;
        _denominador = denominador / divisor;
    }

    public Fracao(int inteiro)
    {
        _numerador = inteiro;
        _denominador = 1;
    }

    public Fracao(string expressao)
    {
        string[] numeros = expressao.Split("/");
        int divisor = Matematica.MDC(int.Parse(numeros[0]), int.Parse(numeros[1]));
        _numerador = int.Parse(numeros[0]) / divisor;
        _denominador = int.Parse(numeros[1]) / divisor;
    }

    public Fracao(double valorDouble)
    {
        string texto = valorDouble.ToString();
        double casasDecimais = texto.Split(",")[1].Length;
        int inteiro = (int)(valorDouble * Math.Pow(10, casasDecimais));
        int divisor = Matematica.MDC(inteiro, (int)Math.Pow(10, casasDecimais));
        _numerador = inteiro / divisor;
        _denominador = ((int)Math.Pow(10, casasDecimais)) / divisor;
    }

    public override string ToString()
    {
        return _numerador + "/" + _denominador;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Fracao fracao)
        {
            return _numerador == fracao.Numerador && _denominador == fracao.Denominador;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_numerador, _denominador);
    }

    public Fracao Somar(Fracao fracao)
    {
        int denominador = Matematica.MMC(_denominador, fracao.Denominador);
        int numerador = (denominador / _denominador * _numerador) + 
                       (denominador / fracao.Denominador * fracao.Numerador);
        return new Fracao(numerador, denominador);
    }

    public Fracao Somar(int num1, int num2)
    {
        return this.Somar(new Fracao(num1, num2));
    }

    public Fracao Somar(string expressao)
    {
        return this.Somar(new Fracao(expressao));
    }

    public Fracao Somar(int inteiro)
    {
        return this.Somar(new Fracao(inteiro));
    }

    public Fracao Somar(double valorDouble)
    {
        return this.Somar(new Fracao(valorDouble));
    }

    public static Fracao operator +(Fracao a, Fracao b)
    {
        return a.Somar(b);
    }

    public static Fracao operator +(Fracao a, int b)
    {
        return a.Somar(b);
    }

    public static Fracao operator +(Fracao a, string b)
    {
        return a.Somar(b);
    }

    public static Fracao operator +(Fracao a, double b)
    {
        return a.Somar(b);
    }

    public static bool operator ==(Fracao a, Fracao b)
    {
        return a.Equals(b);
    }

    public static bool operator !=(Fracao a, Fracao b)
    {
        return !a.Equals(b);
    }

    public static bool operator <(Fracao a, Fracao b)
    {
        return a.Double < b.Double;
    }

    public static bool operator >(Fracao a, Fracao b)
    {
        return a.Double > b.Double;
    }

    public static bool operator >=(Fracao a, Fracao b)
    {
        return a.Double >= b.Double;
    }

    public static bool operator <=(Fracao a, Fracao b)
    {
        return a.Double <= b.Double;
    }

    public int Numerador => _numerador;
    public int Denominador => _denominador;
    public double Double => ((double)_numerador) / ((double)_denominador);
    public bool IsImpropria => _numerador >= _denominador;
    public bool IsPropria => _numerador < _denominador;
    public bool IsAparente => _denominador == 1;
    public bool IsUnitaria => _numerador == 1;
}