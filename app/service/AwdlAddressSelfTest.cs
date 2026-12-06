// SPDX-License-Identifier: GPL-2.0-only
namespace NekoDrop.Service;

/// <summary>
/// The AWDL address keeps to one value per PC (#142).  It used to include the boot
/// time, so it changed at every reboot and an Apple device kept a neighbour and
/// mDNS entry pointing at the address of the previous boot.
/// </summary>
static class AwdlAddressSelfTest
{
    public static List<string> Run()
    {
        var failures = new List<string>();
        void Check(bool ok, string why) { if (!ok) failures.Add("awdl address: " + why); }

        const string guid = "7f3c0d8e-1b52-4a6f-9c11-2d5e8b0a4c77";
        const string salt = "00112233445566778899aabbccddeeff";

        string mac = Supervisor.AwdlAddressFor(guid, 0x1a2b3c4d, salt);
        Check(mac == "02:b8:4f:f8:61:26", "the derivation is the one peers already saw: " + mac);
        Check(mac == Supervisor.AwdlAddressFor(guid, 0x1a2b3c4d, salt),
              "the same machine and salt give the same address");
        Check(mac == "02:" + mac[3..], "it is locally administered");
        Check((Convert.ToByte(mac[..2], 16) & 1) == 0, "it is a unicast address");
        Check(mac.Length == 17 && mac.Count(c => c == ':') == 5, "it is six octets");
        Check(mac != Supervisor.AwdlAddressFor(guid, 0x1a2b3c4d, "00112233445566778899aabbccddeefe"),
              "a new salt gives a new address");
        Check(mac != Supervisor.AwdlAddressFor(guid, 0x1a2b3c4d + 1, salt),
              "another system volume gives another address");
        Check(mac != Supervisor.AwdlAddressFor(guid[..35] + "0", 0x1a2b3c4d, salt),
              "another copy of Windows gives another address");
        Check(Supervisor.AwdlAddressFor(guid, 0x1a2b3c4d, salt) == mac,
              "nothing in it changes between calls");

        return failures;
    }
}
