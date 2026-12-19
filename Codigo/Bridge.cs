// SPDX-License-Identifier: GPL-3.0-only
internal static class Bridge {
 public static void Link(string url){System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url){UseShellExecute=true});}
}
