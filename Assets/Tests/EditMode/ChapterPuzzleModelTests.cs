using System;
using System.Reflection;
using NUnit.Framework;

namespace Repaired.Tests
{
    public sealed class ChapterPuzzleModelTests
    {
        // Assembly-CSharp is downstream of the test asmdef.
        private static MethodInfo Method(string model, string method, params Type[] types) =>
            Type.GetType("Repaired.Puzzles." + model + "Model, Assembly-CSharp", true)
                .GetMethod("Evaluate" + method, types);

        private static readonly MethodInfo Gear = Method("Gear", "Gear", typeof(int[]));
        private static readonly MethodInfo Board = Method("Circuit", "Board", typeof(int[]));

        private static bool Flag(object result, string name) =>
            (bool)result.GetType().GetProperty(name).GetValue(result);

        [TestCase(1, 12, 0, 30)]
        [TestCase(2, 24, 0, 60)]
        [TestCase(3, 12, 1, -30)]
        [TestCase(4, 24, 1, -60)]
        [TestCase(3, 12, 0, 0)]
        [TestCase(4, 24, 0, 0)]
        [TestCase(0, 0, 0, 0)]
        public void GearRoutes(int route, int teeth, int idler, int rpm)
        {
            var draft = new[] { route, teeth, idler };
            for (int i = 0; i < 2; i++)
            {
                object result = Gear.Invoke(null, new object[] { draft });
                Assert.IsTrue(Flag(result, "Valid"));
                Assert.AreEqual(rpm, result.GetType().GetProperty("SignedRpm").GetValue(result));
                Assert.AreEqual(rpm != 0, Flag(result, "Connected"));
                Assert.AreEqual(rpm == 30, Flag(result, "Solved"));
                CollectionAssert.AreEqual(new[] { route, teeth, idler }, draft);
            }
        }

        [Test]
        public void RejectsMalformedAndIncompatibleGears()
        {
            foreach (int[] draft in new int[][] { null, new int[2], new int[4],
                new[] { 0, 12, 0 }, new[] { 1, 12, 1 }, new[] { 2, 12, 0 },
                new[] { 3, 24, 1 }, new[] { 4, 12, 1 }, new[] { 5, 24, 0 },
                new[] { 1, 13, 0 }, new[] { 1, 12, -1 } })
            {
                var result = Gear.Invoke(null, new object[] { draft });
                Assert.IsFalse(Flag(result, "Valid"));
                Assert.IsFalse(Flag(result, "Solved"));
            }
        }

        [Test]
        public void EveryBoardArrangementHasIndependentPowerAndOnlyEightSolvedEncodings()
        {
            var draft = new int[9];
            var args = new object[] { draft };
            var type = Board.ReturnType;
            var a = type.GetProperty("PoweredA");
            var b = type.GetProperty("PoweredB");
            var solved = type.GetProperty("Solved");
            int count = 0;
            for (int mask = 0; mask < 16384; mask++)
            {
                for (int i = 0; i < 7; i++)
                    draft[i] = (mask >> (2 * i)) & 3;

                bool pathA = draft[0] % 2 == 1 && draft[1] == 1 && draft[2] == 1 && draft[3] % 2 == 1;
                bool pathB = draft[4] == 3 && draft[5] % 2 == 1 && draft[6] == 3;
                for (int x = 0; x <= 2; x++)
                for (int y = 0; y <= 2; y++)
                {
                    draft[7] = x;
                    draft[8] = y;
                    var result = Board.Invoke(null, args);
                    bool expectedA = pathA && x == 1;
                    bool expectedB = pathB && y == 1;
                    if ((bool)a.GetValue(result) != expectedA || (bool)b.GetValue(result) != expectedB
                        || (bool)solved.GetValue(result) != (expectedA && expectedB))
                        Assert.Fail(string.Join(",", draft));
                    if ((bool)solved.GetValue(result)) count++;
                }
            }
            Assert.AreEqual(8, count);
        }

        [Test]
        public void CrossContactAndRetryLeaveInputsUntouched()
        {
            var test = Method("Circuit", "Board", typeof(int[]), typeof(int[]));
            var turns = new[] { 1, 1, 3, 1, 1, 1, 3 };
            var sockets = new[] { 1, 1 };
            var args = new object[] { turns, sockets };
            var shorted = test.Invoke(null, args);
            Assert.IsTrue(Flag(shorted, "Shorted"));
            Assert.IsFalse(Flag(shorted, "Solved"));
            turns[2] = 1;
            turns[4] = 3;
            var repaired = test.Invoke(null, args);
            Assert.IsTrue(Flag(repaired, "Valid"));
            Assert.IsTrue(Flag(repaired, "Solved"));
            Assert.IsFalse(Flag(repaired, "Shorted"));
            CollectionAssert.AreEqual(new[] { 1, 1, 1, 1, 3, 1, 3 }, turns);
            CollectionAssert.AreEqual(new[] { 1, 1 }, sockets);
        }

        [Test]
        public void RejectsMalformedBoards()
        {
            foreach (int[] draft in new int[][] { null, new int[8], new int[10],
                new[] { 1, 1, 1, 1, 3, 1, -1, 1, 1 }, new[] { 4, 1, 1, 1, 3, 1, 3, 1, 1 },
                new[] { 1, 1, 1, 1, 3, 1, 3, 3, 1 }, new[] { 1, 1, 1, 1, 3, 1, 3, 1, -1 } })
            {
                var result = Board.Invoke(null, new object[] { draft });
                Assert.IsFalse(Flag(result, "Valid"));
                Assert.IsFalse(Flag(result, "Solved"));
            }
        }
    }
}
