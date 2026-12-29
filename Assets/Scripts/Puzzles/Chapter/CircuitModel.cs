namespace Repaired.Puzzles
{
    public static class CircuitModel
    {
        public readonly struct Result
        {
            public bool Valid { get; }
            public bool PoweredA { get; }
            public bool PoweredB { get; }
            public bool Shorted { get; }
            public bool Solved => PoweredA && PoweredB && !Shorted;

            internal Result(bool a, bool b, bool shorted)
            {
                Valid = true;
                PoweredA = a;
                PoweredB = b;
                Shorted = shorted;
            }
        }

        private const int N = 1, E = 2, S = 4, W = 8;

        public static Result EvaluateBoard(int[] draft) =>
            draft != null && draft.Length == 9 ? Evaluate(draft, draft[7], draft[8]) : default;

        public static Result EvaluateBoard(int[] turns, int[] sockets) =>
            turns != null && turns.Length == 7 && sockets != null && sockets.Length == 2
                ? Evaluate(turns, sockets[0], sockets[1]) : default;

        private static int Rotate(int ports, int turns) =>
            ((ports << turns) | (ports >> (4 - turns))) & 15;

        // Seven movable tiles in row-major order. Socket 0 is empty,
        // 1 joins copper ends and 2 joins two isolated pads.
        private static Result Evaluate(int[] turns, int socketA, int socketB)
        {
            if ((uint)socketA > 2 || (uint)socketB > 2)
                return default;
            for (int i = 0; i < 7; i++)
                if ((uint)turns[i] > 3)
                    return default;

            int a11 = Rotate(N | S, turns[0]);
            int a12 = Rotate(E | S, turns[1]);
            int a22 = Rotate(W | N, turns[2]);
            int a23 = Rotate(N | S, turns[3]);
            int b32 = Rotate(W | S, turns[4]);
            int b34 = Rotate(N | S, turns[5]);
            int b42 = Rotate(N | E, turns[6]);

            // The fixed horizontal traces at A24, B33 and B41 leave only
            // one possible path per network and one possible cross-contact.
            bool shorted = (a22 & S) != 0 && (b32 & N) != 0;
            bool a = a11 == (W | E) && a12 == (W | S) && a22 == (N | E)
                && a23 == (W | E) && socketA == 1;
            bool b = b42 == (W | N) && b32 == (S | E) && b34 == (W | E) && socketB == 1;
            return new Result(a, b, shorted);
        }
    }
}
