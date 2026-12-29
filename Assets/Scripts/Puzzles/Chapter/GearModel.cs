namespace Repaired.Puzzles
{
    public static class GearModel
    {
        public readonly struct Result
        {
            public bool Valid { get; }
            public int SignedRpm { get; }
            public bool Connected => SignedRpm != 0;
            public bool Solved => SignedRpm == 30;

            internal Result(int rpm)
            {
                Valid = true;
                SignedRpm = rpm;
            }
        }

        public static Result EvaluateGear(int[] draft)
        {
            if (draft == null || draft.Length != 3 || (draft[2] != 0 && draft[2] != 1))
                return default;

            return EvaluateGear(draft[0], draft[1], draft[2] == 1);
        }

        // Input to compound always spans 90. Each keyed mount fixes the
        // compound-to-output distance in pitch units (radius = 2.5 per tooth).
        public static Result EvaluateGear(int route, int driverTeeth, bool idler)
        {
            if (route == 0)
                return driverTeeth == 0 && !idler ? new Result(0) : default;

            int span = route switch { 1 => 90, 2 => 120, 3 => 150, 4 => 180, _ => 0 };
            if (span == 0 || (driverTeeth != 12 && driverTeeth != 24))
                return default;

            int gap = span - (driverTeeth + 24) * 5 / 2;
            const int idlerDiameter = 60;
            if (gap != 0 && gap != idlerDiameter || gap == 0 && idler)
                return default;
            if (gap == idlerDiameter && !idler)
                return new Result(0);

            const int shaftRpm = -120 * 12 / 24;
            int directRpm = -shaftRpm * driverTeeth / 24;
            return new Result(idler ? -directRpm : directRpm);
        }
    }
}
