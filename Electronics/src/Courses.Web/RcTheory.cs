namespace Courses.Web;

internal static class RcTheory
{
    public const string Text = """
        ## Why charging slows down

        Just after the switch closes, an initially uncharged capacitor has zero voltage across its terminals. The whole supply voltage appears across the resistor, so the current starts at $V/R$. As the capacitor voltage rises, the voltage across the resistor decreases. The current gets smaller and the capacitor gains charge more slowly.

        At any instant the charging rate is proportional to the voltage still missing. Kirchhoff's voltage law and the capacitor equation give

        $$
        \frac{dv_C}{dt}=\frac{V-v_C}{RC}.
        $$

        With $v_C(0)=0$, the voltage is $v_C(t)=V(1-e^{-t/(RC)})$. After another time constant, the remaining gap becomes $1/e$ of its previous value, wherever you started measuring.

        ## Choosing a settling time

        Five time constants leave about 0.67% of the original gap. If your circuit must settle to within 0.1%, solve $e^{-t/(RC)} \le 0.001$. The required time is $RC\ln(1000)$, about $6.91\,RC$.

        In the Lab tab, try doubling the resistance while keeping the supply and threshold fixed. The threshold crossing takes twice as long. Raising the threshold toward the supply makes the crossing later even with the same $RC$.

        ## A real capacitor leaks

        Model leakage as a resistance $R_L$ in parallel with the capacitor. The final capacitor voltage is $V R_L/(R+R_L)$ and the time constant is $C(R\parallel R_L)$. If the timer's threshold lies above that final voltage, the timer never trips. This matters when you use a large charging resistance to get a long delay.

        ## Further reading

        Paul Scherz and Simon Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016. See §2.23.8 and §3.6.4 for the RC time constant, and §3.6.6–3.6.7 for real capacitors and their specifications. Page numbers in the printed edition start at 105, 327, and 329 respectively.
        """;
}


