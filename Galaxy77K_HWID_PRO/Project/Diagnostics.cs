using System;
using System.Management;
using System.Text;

namespace Galaxy77K_HWID_PRO.Resources
{
    public static class Diagnostics
    {
        public static string GetHardwareID()
        {
            try
            {
                string cpuId = GetWMI("Win32_Processor", "ProcessorId");
                string diskId = GetWMI("Win32_DiskDrive", "SerialNumber");
                string baseId = GetWMI("Win32_BaseBoard", "SerialNumber");
                string biosId = GetWMI("Win32_BIOS", "SerialNumber");
                string gpuId = GetWMI("Win32_VideoController", "PNPDeviceID");

                string raw = $"{cpuId}-{diskId}-{baseId}-{biosId}-{gpuId}";
                byte[] bytes = Encoding.UTF8.GetBytes(raw);
                return Convert.ToBase64String(bytes);
            }
            catch
            {
                return "HWID_ERROR";
            }
        }

        private static string GetWMI(string wmiClass, string wmiProperty)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher($"SELECT {wmiProperty} FROM {wmiClass}"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        var value = obj[wmiProperty];
                        if (value != null)
                            return value.ToString().Trim();
                    }
                }
                return "N/A";
            }
            catch
            {
                return "N/A";
            }
        }

        public static string GetSystemSecurityInfo()
        {
            try
            {
                bool hasTPM = false;
                bool secureBoot = false;

                try
                {
                    using (var tpm = new ManagementObjectSearcher("root\\CIMV2\\Security\\MicrosoftTpm", "SELECT * FROM Win32_Tpm"))
                    {
                        foreach (ManagementObject obj in tpm.Get())
                        {
                            hasTPM = true;
                            break;
                        }
                    }
                }
                catch { }

                try
                {
                    using (var secure = new ManagementObjectSearcher("root\\Microsoft\\Windows\\HardwareManagement\\SecureBoot", "SELECT * FROM MS_SecureBoot"))
                    {
                        foreach (ManagementObject obj in secure.Get())
                        {
                            var enabled = obj["SecureBootEnabled"];
                            if (enabled != null && enabled.ToString() == "1")
                                secureBoot = true;
                        }
                    }
                }
                catch { }

                return $"TPM2.0: {(hasTPM ? "Activo" : "No detectado")} | Secure Boot: {(secureBoot ? "Activo" : "Desactivado")}";
            }
            catch
            {
                return "Error al verificar seguridad del sistema.";
            }
        }

        public static string GetFullReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== GALAXY 77K HWID DIAGNOSTIC REPORT ===");
            sb.AppendLine($"Fecha: {DateTime.Now}");
            sb.AppendLine($"HWID: {GetHardwareID()}");
            sb.AppendLine($"Seguridad: {GetSystemSecurityInfo()}");
            sb.AppendLine("==========================================");
            return sb.ToString();
        }
    }
}
