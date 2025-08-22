using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SL1_Log_Parser
{
    internal class Reg
    {
        /// <summary>
        /// Open Root key (or create if missing)
        /// </summary>
        /// <returns></returns>
        private static RegistryKey OpenAppKey(string key)
        {
            RegistryKey regkey = Registry.CurrentUser.OpenSubKey(key);
            if (regkey == null) { regkey = Registry.CurrentUser.CreateSubKey(key); }
            return regkey;
        }

        private static int GetDWord(string key, string value, int default_value, out string error)
        {
            error = string.Empty;
            int data = default_value;

            RegistryKey regkey = OpenAppKey(key);
            if (regkey == null) 
            {
                error = string.Format("Failed to access registry: {0}", key);
                return default_value;
            }

            try { data = (int)regkey.GetValue(value, default_value); }
            catch (Exception e) when (e is SecurityException || e is UnauthorizedAccessException)
            {
                error = string.Format("Access denied reading registry key:\n\nKey Name: {0}\nValue: {1}\n\nError:\n\n{2}", key, value, e.Message);
            }
            catch (Exception e) when (e is IOException)
            {
                error = string.Format("IO Exception reading registry key:\n\nKey Name: {0}\nValue: {1}\n\nError:\n\n{2}", key, value, e.Message);
            }
            catch (Exception e)
            {
                error = string.Format("Unknown Exception reading registry key:\n\nKey Name: {0}\nValue: {1}\n\nError:\n\n{2}", key, value, e.Message);
            }

            return data;
        }


        /// <summary>
        /// Set a DWord value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private static bool SetDWord(string key, string value, int data, out string error)
        {
            error = string.Empty;
            bool ok = false;

            RegistryKey regkey = OpenAppKey(key);
            if (regkey == null) 
            {
                error = string.Format("Failed to access registry: {0}", key);
                return ok;
            }

            string root = Registry.CurrentUser.ToString() + "\\" + key;

            try
            {
                Registry.SetValue(root, value, data, RegistryValueKind.DWord);
                ok = true;
            }
            catch (Exception e) when (e is SecurityException || e is UnauthorizedAccessException)
            {
                error = string.Format("Access denied to registry key:\n\nKey Name: {0}\nValue: {1}\n\nError:\n\n{2}", root, value, e.Message);
            }
            catch (Exception e) when (e is IOException)
            {
                error = string.Format("IO Exception setting registry key:\n\nKey Name: {0}\nValue: {1}\n\nError:\n\n{2}", root, value, e.Message);
            }
            catch (Exception e) when (e is ArgumentException || e is ArgumentNullException)
            {
                error = string.Format("Invalid arhuments setting registry key:\n\nKey Name: {0}\nValue: {1}\n\nError:\n\n{2}", root, value, e.Message);
            }
            catch (Exception e) 
            {
                error = string.Format("Unknown Exception setting registry key:\n\nKey Name: {0}\nValue: {1}\n\nError:\n\n{2}", root, value, e.Message);
            }
            return ok;
        }

        /// <summary>
        /// Save form main position etc.
        /// </summary>
        /// <param name=""></param>
        /// <param name="error"></param>
        /// <returns></returns>
        public static bool SaveFormMainSettings(Config.FORM_MAIN frm, out string error)
        {
            error = string.Empty;
            bool ok = false;

            // Prepare the registry access
            RegistryKey regkey = OpenAppKey(Config.REG_ROOT);
            if (regkey == null) 
            {
                error = "Unable to access registry to save settings";
                return ok;
            }

            // Not required by us
            regkey = null;

            ok = SetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_TOP, frm.top, out error);
            if (!ok) { return  ok; }

            ok = SetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_HEIGHT, frm.height, out error);
            if (!ok) { return ok; }

            ok = SetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_LEFT, frm.left, out error);
            if (!ok) { return ok; }

            ok = SetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_WIDTH, frm.width, out error);

            return ok;
        }
        /// <summary>
        /// Read the registry for saved positional settings for the Main form
        /// </summary>
        /// <param name="error"></param>
        /// <returns></returns>
        public static Config.FORM_MAIN GetFormMainSavedSettings(out string error)
        {
            error = string.Empty;
            Config.FORM_MAIN frm = new Config.FORM_MAIN();

            // Set the defaults
            frm.name = Config.APP_NAME;
            frm.top = Config.UNSET;
            frm.height = Config.UNSET;
            frm.width = Config.UNSET;
            frm.left = Config.UNSET;
            frm.centre = true;

            // Prepare the registry access
            RegistryKey regkey = OpenAppKey(Config.REG_ROOT);
            if (regkey == null)
            {
                error = "Unable to access registry to read saved settings, form is positioned with defaults";
                return frm;
            }

            // We don;t actually need the regkey here
            regkey = null;

            frm.top = GetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_TOP, Config.UNSET, out error);
            if (error != string.Empty) { return frm; }

            frm.height = GetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_HEIGHT, Config.UNSET, out error);
            if (error != string.Empty) { return frm; }

            frm.left = GetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_LEFT, Config.UNSET, out error);
            if (error != string.Empty) { return frm; }

            frm.width = GetDWord(Config.REG_FORM_MAIN, Config.REG_FORM_MAIN_WIDTH, Config.UNSET, out error);

            // If we reach here then we should have values to allow us to position the form
            frm.centre = false;
            return frm;
        }
    }
}
