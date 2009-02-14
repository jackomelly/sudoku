using System;
using System.Collections.Generic;

namespace Sudoku
{
    
    public class BruteForceSolver : Solver
    {
        #region costruttore

        public BruteForceSolver(ushort[,] table)
        {
            this.Table = table;
            this.WithHistory = false; // importante per la RAM!!!
        }

        public BruteForceSolver()
            : this(null)
        { }

        #endregion

        #region passo di soluzione

        public override bool Step()
        {
            // se la tavola è legale
            if (Definitions.TableIsLegal(this.tbl))
            {
                // se ho riempito tutte le caselle
                if (this.empties.Count == 0)
                    return false;
                // prossima casella vuota
                Square sq = this.empties[0];
                this.empties.RemoveAt(0);
                // imposto e ricordo
                SquareValued sv = new SquareValued(sq.X, sq.Y, 1);
                this.tbl[sv.X, sv.Y] = sv.Value;
                this.filled.Add(sv);
            }
            else  // la tavola NON è legale
            {
                // l'ultimo tentativo era sbagliato
                while (this.filled.Count > 0)
                {
                    int pos = this.filled.Count - 1;
                    SquareValued last = this.filled[pos];
                    if (last.Value == 9)
                    {
                        this.filled.RemoveAt(pos);
                        this.empties.Insert(0, new Square(last.X, last.Y));
                        this.tbl[last.X, last.Y] = 0;
                    }
                    else
                    {
                        // un altro tentativo
                        last.Value++;
                        this.tbl[last.X, last.Y] = last.Value;
                        // esco dal ciclo
                        break;
                    }
                }
                // ho finito i tentativi
                if (this.filled.Count == 0)
                    return false;
            }
            // ok
            return true;
        }

        #endregion
    }
}
