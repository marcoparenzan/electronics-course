# 1.7 Nodal analysis: the circuit becomes a matrix

**Question.** Solder twelve resistors of 1 kΩ along the edges of a cube. What resistance does an ohmmeter read between two opposite corners?

**You need:** [chapter 1.3](../03-kirchhoffs-two-laws/lesson.m.md) (the current law) and some practice with matrices. **You get:** a procedure that writes the equations of any resistor network, with no loops to draw and no ideas to have.

## The circuit

The cube is drawn flat: the outer square is one face, the inner square is the opposite one. Corner 7 is the farthest from corner 1.

| Symbol | Meaning | Unit |
|---|---|---|
| $v_k$ | voltage of node $k$ with respect to a node chosen as zero | V |
| $G = 1/R$ | conductance of a resistor | S |
| $s_k$ | current pushed into node $k$ from outside | A |

```ndsharp
Schematic("A cube of twelve resistors, 1 kohm each",
    "resistor 0,0 8,0",
    "resistor 8,0 8,8",
    "resistor 8,8 0,8",
    "resistor 0,8 0,0",
    "resistor 2.5,2.5 5.5,2.5",
    "resistor 5.5,2.5 5.5,5.5",
    "resistor 5.5,5.5 2.5,5.5",
    "resistor 2.5,5.5 2.5,2.5",
    "resistor 0,0 2.5,2.5",
    "resistor 8,0 5.5,2.5",
    "resistor 8,8 5.5,5.5",
    "resistor 0,8 2.5,5.5",
    "text -0.5,-0.3 1",
    "text 8.5,-0.3 2",
    "text 8.5,8.3 3",
    "text -0.5,8.3 4",
    "text 3,3 5",
    "text 5,3 6",
    "text 5,5 7",
    "text 3,5 8");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### Fewer unknowns

Kirchhoff's method of chapter 1.3 has one unknown per branch: twelve currents here, and five loops to choose. There is a better choice. Give every node a **voltage**, measured from one node that we declare to be zero, the **ground**. Then the voltage across any resistor is a difference, and the voltage law is automatic: around a loop the differences cancel by themselves.

$$(v_1 - v_2) + (v_2 - v_3) + (v_3 - v_1) = 0 \tag{1}$$

Only the current law is left to write, one equation per node.

### One equation per node

The current that leaves node $k$ through a resistor toward node $j$ is $G_{kj}(v_k - v_j)$. The sum of what leaves equals what we push in:

$$\sum_{j} G_{kj}\,(v_k - v_j) = s_k \tag{2}$$

Collect the terms. The voltage $v_k$ is multiplied by the sum of the conductances at the node, and each neighbour by minus the conductance that joins it:

$$\Big(\sum_j G_{kj}\Big) v_k - \sum_j G_{kj} v_j = s_k, \qquad\text{that is}\qquad \mathbf{G}\,\mathbf{v} = \mathbf{s} \tag{3}$$

### One resistor at a time

We do not have to look at the nodes at all. A resistor of conductance $G$ between $a$ and $b$ appears in exactly four places of the matrix:

$$\begin{array}{c|cc} & a & b \\ \hline a & +G & -G \\ b & -G & +G \end{array} \tag{4}$$

This is its **stamp**. Start from a matrix of zeros, stamp every resistor, and the equations are written. A list of parts is enough; the drawing is for people.

### Why we need the ground

In each row of (4) the sum is zero, so it is zero in the full matrix: $\mathbf{G}$ times a vector of ones gives zero. Raising all the voltages by the same amount changes no current. The matrix is **singular**: the system cannot tell us the voltages, only their differences. We fix one node at zero and delete its row and its column. The deleted equation is the one that chapter 1.3 found to be superfluous.

## Compute

The cube as a list: one row per resistor, with its two nodes and its value.

```ndsharp
double k = 1e3;
(int a, int b, double R)[] cube = {
    (1, 2, k), (2, 3, k), (3, 4, k), (4, 1, k),        // outer face
    (5, 6, k), (6, 7, k), (7, 8, k), (8, 5, k),        // inner face
    (1, 5, k), (2, 6, k), (3, 7, k), (4, 8, k) };      // the edges between them

double[,] ConductanceMatrix((int a, int b, double R)[] links, int nodes)
{
    var G = new double[nodes, nodes];
    foreach (var (first, second, R) in links)           // nodes are numbered from 1
    {
        int a = first - 1, b = second - 1;
        var g = 1 / R;
        G[a, a] += g;                                   // the stamp (4)
        G[b, b] += g;
        G[a, b] -= g;
        G[b, a] -= g;
    }
    return G;
}

var G = ConductanceMatrix(cube, 8);
for (int i = 0; i < 8; i++)                             // in mS
    Console.WriteLine(Show(Enumerable.Range(0, 8).Select(j => 1000 * G[i, j]), "0;-0;0"));
```

```text
[3 -1 0 -1 -1 0 0 0]
[-1 3 -1 0 0 -1 0 0]
[0 -1 3 -1 0 0 -1 0]
[-1 0 -1 3 0 0 0 -1]
[-1 0 0 0 3 -1 0 -1]
[0 -1 0 0 -1 3 -1 0]
[0 0 -1 0 0 -1 3 -1]
[0 0 0 -1 -1 0 -1 3]
```

Three resistors at each corner, hence the 3 on the diagonal. The zeros are pairs of corners with no edge between them.

Now the ohmmeter: push 1 A into corner 1, take it out at corner 7, which is our ground. By Ohm's law the resistance is the voltage of corner 1 divided by that current.

```ndsharp
(double R, double[] v) ResistanceBetween(double[,] G, int a, int b)
{
    var n = G.GetLength(0);
    var keep = Enumerable.Range(0, n).Where(i => i != b - 1).ToArray();     // delete the ground b
    var reduced = new double[keep.Length, keep.Length];
    for (int i = 0; i < keep.Length; i++)
        for (int j = 0; j < keep.Length; j++)
            reduced[i, j] = G[keep[i], keep[j]];
    var s = Zeros(n);
    s[a - 1] = 1;
    var solution = Solve(reduced, s.At(keep));                              // (3)
    var v = Zeros(n);
    for (int i = 0; i < keep.Length; i++) v[keep[i]] = solution[i];
    return (v[a - 1] / 1, v);
}

var (R17, v) = ResistanceBetween(G, 1, 7);
Console.WriteLine($"R17 = {R17:F4} ohm");
for (int node = 1; node <= v.Length; node++)
    Console.WriteLine($"node {node}: {v[node - 1],6:F1} V");
```

```text
R17 = 833.3333 ohm
node 1:  833.3 V
node 2:  500.0 V
node 3:  333.3 V
node 4:  500.0 V
node 5:  500.0 V
node 6:  333.3 V
node 7:    0.0 V
node 8:  333.3 V
```

The answer is 833.3 Ω. The voltages show groups of equal nodes: 2, 4 and 5 are neighbours of the entrance, 3, 6 and 8 are neighbours of the exit. We shall use that in the check.

### The same code, a thousand nodes

Nothing in the procedure knows about cubes. Take a square net of 31 × 31 nodes with a 1 Ω resistor on every link, and measure between two neighbours in the middle.

```ndsharp
var side = 31;

int Node(int row, int column) => column * side + row + 1;      // numbered column by column, from 1

var across = from c in Enumerable.Range(0, side - 1)
             from r in Enumerable.Range(0, side)
             select (a: Node(r, c), b: Node(r, c + 1), R: 1.0);
var down = from c in Enumerable.Range(0, side)
           from r in Enumerable.Range(0, side - 1)
           select (a: Node(r, c), b: Node(r + 1, c), R: 1.0);
var net = across.Concat(down).ToArray();

var Gnet = ConductanceMatrix(net, side * side);
var (Rnet, vnet) = ResistanceBetween(Gnet, Node(15, 15), Node(15, 16));
Console.WriteLine($"{side * side} nodes, {net.Length} resistors: {Rnet:F4} ohm");
```

```text
961 nodes, 1860 resistors: 0.5006 ohm
```

```ndsharp
var vmid = vnet.Map(u => u - Rnet / 2);                // zero halfway between the two probes
var grid = Enumerable.Range(0, side).Select(r => Enumerable.Range(0, side).Select(c => vmid[Node(r, c) - 1]).ToArray()).ToArray();
double[] levels = { -0.08, -0.06, -0.04, -0.02, 0.02, 0.04, 0.06, 0.08 };
var axis = Arange(1, side + 1);

NewFigure();
Image(grid, 0.5, side + 0.5, side + 0.5, 0.5, topFirst: true, min: -0.1, max: 0.1);
Colorbar();
Contour(axis, axis, grid, levels, Black);
Title("Voltage in the net (V), 1 A between two neighbours");
XLabel("column"); YLabel("row");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-010-1.png)

The colours stop at ±0.1 V to show the far field; the two probes are at ±0.25 V.

Nearly half an ohm between neighbours, although the link between the probes is 1 Ω: all the other paths together are worth one more ohm in parallel.

## Check

**The cube by symmetry.** Corner 1 sees three identical edges, so the current 1 A splits in three. At the next corners each third splits in two, so the six middle edges carry one sixth. Then three edges carry one third again. Walk from 1 to 7 along any path and add the voltages:

$$R_{17} = \frac{R}{3} + \frac{R}{6} + \frac{R}{3} = \frac{5}{6}\,R \tag{5}$$

**The net by superposition** (chapter 1.6). In an infinite net, push 1 A into a node and collect it very far away. By symmetry each of the four links takes 1/4 A. Now instead take 1 A out of the neighbour: again 1/4 A in each of its links. The two together are our measurement, and the link between the two nodes carries 1/4 + 1/4 = 1/2 A, so it has 0.5 V:

$$R_{\text{neighbours}} = \frac{R}{2} \tag{6}$$

Our net is finite, so it must be slightly above.

**Energy.** The power we push in, $1\text{ A} \times v_1$, must equal the sum of $(v_a - v_b)^2/R$ over all the resistors.

**Ground.** The choice of the ground must not matter: measuring from 7 to 1 gives the same, and the full matrix must be singular.

```ndsharp
Check(Abs(R17 - 5.0 / 6 * k) < 1e-9 * k, "symmetry says 5/6 R");                    // (5)
Check(0.5 < Rnet && Rnet < 0.502, "a large net must be close to 1/2");             // (6)

double Heat((int a, int b, double R)[] links, double[] v)
    => links.Sum(l => Pow(v[l.a - 1] - v[l.b - 1], 2) / l.R);

Check(Abs(Heat(cube, v) - R17) < 1e-9 * k && Abs(Heat(net, vnet) - Rnet) < 1e-9, "energy");

Check(Abs(ResistanceBetween(G, 7, 1).R - R17) < 1e-9 * k, "the ground must not matter");
Check(MatrixRank(G) == 7 && Norm(Multiply(G, Ones(8))) < 1e-15, "one equation too many");
for (int i = 0; i < 8; i++)
    for (int j = 0; j < 8; j++)
        Check(Abs(G[i, j] - G[j, i]) < 1e-12, "the stamps are symmetric");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Five sixths of one resistor: 833 Ω. Symmetry finds it in three lines for a cube of equal resistors. Change one of the twelve and symmetry is lost, while the matrix does not notice.

## Limits

- **Ideal voltage sources do not fit.** They have no conductance to stamp: the current is whatever the circuit asks. With a resistor in series we can turn them into Norton sources (exercise 3). In general we need one idea more, in the next chapter.
- **A part of the circuit with no path to ground** has no defined voltage, and the matrix is singular again. A simulator that complains about a "singular matrix" almost always means this.
- **Very different conductances hurt.** With 1 mΩ and 1 GΩ at the same node, the small conductance disappears in the rounding of the large one.
- **The matrix grows, but stays empty.** With $n$ nodes it has $n^2$ places, and only about five per row are used in our net. Large simulators store only those. We will not need it for circuits of this course.

## Exercises

1. Find the resistance of the cube between two corners of the same edge, and between two opposite corners of a face.
2. The edge between corners 1 and 2 breaks. What does the ohmmeter read between 1 and 7 now?
3. Solve the car of chapter 1.3 with one nodal equation: 14 V with 0.1 Ω, 12.6 V with 0.05 Ω, three lamps worth 2 Ω. Turn both sources into Norton first.

### Solutions

```ndsharp
// 1
Console.WriteLine($"1.  edge {ResistanceBetween(G, 1, 2).R:F1} ohm (7/12 R), face {ResistanceBetween(G, 1, 3).R:F1} ohm (3/4 R)");

// 2: the list without its first row
Console.WriteLine($"2.  {ResistanceBetween(ConductanceMatrix(cube[1..], 8), 1, 7).R:F1} ohm");

// 3: one node besides the ground, so the matrix is a number
var v3 = (14 / 0.1 + 12.6 / 0.05) / (1 / 0.1 + 1 / 0.05 + 1.0 / 2);
Console.WriteLine($"3.  {v3:F3} V; the battery gives {(12.6 - v3)/0.05:F2} A, that is, it charges");
```

```text
1.  edge 583.3 ohm (7/12 R), face 750.0 ohm (3/4 R)
2.  1100.0 ohm
3.  12.852 V; the battery gives -5.05 A, that is, it charges
```

## Summary

- Unknowns: the node voltages. Equations: the current law at each node but one. The voltage law is free.
- Each resistor stamps four numbers: $+G$ twice on the diagonal, $-G$ twice outside it.
- Without a ground the matrix is singular, because only differences of voltage have a meaning.

**Next:** [chapter 1.8](../08-modified-nodal-analysis/lesson.m.md) adds voltage sources and controlled sources, and the procedure becomes our first simulator.

**Further reading** (not consulted while writing this lesson). The cube and the infinite net are classic puzzles of physics teaching. Nodal analysis by stamps is the method of the SPICE family of simulators; the derivation and the code are written for this lesson.
