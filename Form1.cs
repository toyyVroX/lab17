using System;
using System.Windows.Forms;

namespace lab17
{
    // ===== Абстрактний базовий клас =====
    abstract class Pair
    {
        public abstract Pair Add(Pair other);
        public abstract Pair Subtract(Pair other);
        public abstract Pair Multiply(Pair other);
        public abstract Pair Divide(Pair other);
        public abstract override string ToString();
    }

    // ===== Комплексні числа =====
    class Complex : Pair
    {
        public double Real { get; set; }
        public double Imag { get; set; }

        public Complex(double real, double imag)
        {
            Real = real;
            Imag = imag;
        }

        public override Pair Add(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(Real + c.Real, Imag + c.Imag);
        }

        public override Pair Subtract(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(Real - c.Real, Imag - c.Imag);
        }

        public override Pair Multiply(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(
                Real * c.Real - Imag * c.Imag,
                Real * c.Imag + Imag * c.Real
            );
        }

        public override Pair Divide(Pair other)
        {
            Complex c = (Complex)other;
            double denom = c.Real * c.Real + c.Imag * c.Imag;

            return new Complex(
                (Real * c.Real + Imag * c.Imag) / denom,
                (Imag * c.Real - Real * c.Imag) / denom
            );
        }

        public override string ToString()
        {
            return $"{Real} {(Imag >= 0 ? "+" : "-")} {Math.Abs(Imag)}i";
        }
    }

    // ===== Раціональні дроби =====
    class Rational : Pair
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public Rational(int num, int den)
        {
            Numerator = num;
            Denominator = den == 0 ? 1 : den;
            Simplify();
        }

        private void Simplify()
        {
            int gcd = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
            Numerator /= gcd;
            Denominator /= gcd;

            if (Denominator < 0)
            {
                Numerator *= -1;
                Denominator *= -1;
            }
        }

        private int GCD(int a, int b)
        {
            return b == 0 ? a : GCD(b, a % b);
        }

        public override Pair Add(Pair other)
        {
            Rational r = (Rational)other;
            return new Rational(
                Numerator * r.Denominator + r.Numerator * Denominator,
                Denominator * r.Denominator
            );
        }

        public override Pair Subtract(Pair other)
        {
            Rational r = (Rational)other;
            return new Rational(
                Numerator * r.Denominator - r.Numerator * Denominator,
                Denominator * r.Denominator
            );
        }

        public override Pair Multiply(Pair other)
        {
            Rational r = (Rational)other;
            return new Rational(
                Numerator * r.Numerator,
                Denominator * r.Denominator
            );
        }

        public override Pair Divide(Pair other)
        {
            Rational r = (Rational)other;
            return new Rational(
                Numerator * r.Denominator,
                Denominator * r.Numerator
            );
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }

    // ===== WinForms =====
    public partial class Form1 : Form
    {
        Pair p1;
        Pair p2;

        public Form1()
        {
            InitializeComponent();

            // Демонстрація поліморфізму
            p1 = new Complex(2, 3);
            p2 = new Complex(1, -4);

            // Для тесту дробів можна замінити:
            // p1 = new Rational(1, 2);
            // p2 = new Rational(3, 4);
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text =
                "P1: " + p1 + "\r\n" +
                "P2: " + p2;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text += "\r\nP1 + P2 = " + p1.Add(p2);
        }

        private void buttonSub_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text += "\r\nP1 - P2 = " + p1.Subtract(p2);
        }

        private void buttonMul_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text += "\r\nP1 * P2 = " + p1.Multiply(p2);
        }

        private void buttonDiv_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text += "\r\nP1 / P2 = " + p1.Divide(p2);
        }
    }
}