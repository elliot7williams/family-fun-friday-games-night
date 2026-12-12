using System;
using System.IO;
using System.Linq;
using Lea.Engine;
internal static class EmptyValueRegression {
    static int Main(string[] args) {
        var page = new E().Go(args[0]);
        var expect = new[] { "", "on", "custom", "", "on", "custom" };
        var controls = page.Fs.Where(f => f.K == "checkbox" || f.K == "radio").ToArray();
        if (controls.Length != expect.Length) {
            Console.Error.WriteLine("Expected 6 fields, got " + controls.Length);
            return 2;
        }
        int failures = 0;
        for (int i = 0; i < expect.Length; ++i) {
            bool ok = (i < 3 ? "checkbox" : "radio") == controls[i].K && controls[i].V == expect[i];
            Console.WriteLine("{0} {1}: expected [{2}], got [{3}]", ok ? "PASS" : "FAIL", controls[i].N, expect[i], controls[i].V);
            if (!ok) failures++;
        }
        return failures == 0 ? 0 : 1;
    }
}
