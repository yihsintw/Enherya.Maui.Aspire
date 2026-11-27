using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using BeautyCoreDAL.Models;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeautyCoreBase
{


    public class BaseFactory
    {
        public enum enuConnectTarget
        {
            ClinicConn,
            EdocConn
        }

        public static ClinicContext db;
        public static EDocContext dbEDoc;
        public static string connStr_clinic;
        public static string connStr_edoc;
        public BaseFactory(ClinicContext dc, EDocContext dcEDoc)
        {
            db = dc;
            dbEDoc = dcEDoc;
        }

        #region Encrypt/Decrypt
        public static string Decode(object a)
        {
            string DecodeRet = default;
            const string default_key_value = "COGCC";
            object result, Key, src;
            string dest = "";
            object srcpos, keylen, keypos, offset, srcasc;
            short tmpsrcasc;

            Key = "";
            result = "";
            keypos = 0;
            src = a.ToString().Trim();

            if (Strings.Len(src) > 0)
            {
                keylen = Strings.Len(Key);

                if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Key, "", false)))
                {
                    Key = default_key_value;

                }

                offset = Conversions.ToShort(("&H" + Strings.Mid(Conversions.ToString(src), 1, 2).ToString()).ToString());
                srcpos = 3;

                do
                {
                    srcasc = Conversions.ToShort(("&H" + Strings.Mid(Conversions.ToString(src), Conversions.ToInteger(srcpos), 2).ToString()).ToString());
                    if (Conversions.ToBoolean(Operators.ConditionalCompareObjectLess(keypos, keylen, false)))
                    {
                        keypos = Operators.AddObject(keypos, 1);
                    }
                    else
                    {
                        keypos = 1;
                    }
                    tmpsrcasc = Conversions.ToShort(Operators.XorObject(srcasc, Strings.AscW(Strings.Mid(Conversions.ToString(Key), Conversions.ToInteger(keypos), 1))));
                    if (Conversions.ToBoolean(Operators.ConditionalCompareObjectLessEqual(tmpsrcasc, offset, false)))
                    {
                        tmpsrcasc = Conversions.ToShort(Operators.SubtractObject(255 + tmpsrcasc, offset));
                    }
                    else
                    {
                        tmpsrcasc = Conversions.ToShort(Operators.SubtractObject(tmpsrcasc, offset));
                    }

                    dest = dest + Strings.ChrW(tmpsrcasc);
                    offset = srcasc;
                    srcpos = Operators.AddObject(srcpos, 2);
                }
                while (!Operators.ConditionalCompareObjectGreaterEqual(srcpos, Strings.Len(src), false));
                DecodeRet = dest;
            }
            else
            {
                DecodeRet = "";
            }

            return DecodeRet;


        }

        // -------Encode
        public static string Encrypt(object a)
        {
            object result, Key, src;
            string dest;
            object offset, range, keypos, keylen, srcpos;
            short srcasc;


            const string default_key_value = "COGCC";

            Key = "";

            result = "";

            keypos = 0;
            src = a;
            range = 256;

            if (Strings.Len(src) > 0)
            {

                keylen = Strings.Len(Key);

                if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(Key, "", false)))
                {
                    Key = default_key_value;
                }

                VBMath.Randomize();

                offset = Conversion.Int(Operators.MultiplyObject(range, VBMath.Rnd()));
                if (Conversions.ToBoolean(Operators.ConditionalCompareObjectGreaterEqual(offset, 16, false)))
                {
                    dest = Conversion.Hex(offset);
                }
                else
                {
                    dest = "0" + Conversion.Hex(offset);
                }
                srcpos = 1;

                do
                {
                    srcasc = Conversions.ToShort(Operators.ModObject(Operators.AddObject(Strings.AscW(Strings.Mid(Conversions.ToString(src), Conversions.ToInteger(srcpos), 1)), offset), 255));
                    if (Conversions.ToBoolean(Operators.ConditionalCompareObjectLess(keypos, keylen, false)))
                    {
                        keypos = Operators.AddObject(keypos, 1);
                    }
                    else
                    {
                        keypos = 1;
                    }

                    srcasc = (short)(srcasc ^ Strings.AscW(Strings.Mid(Conversions.ToString(Key), Conversions.ToInteger(keypos), 1)));

                    if (srcasc >= 16)
                    {
                        dest = dest + Conversion.Hex(srcasc);
                    }
                    else
                    {
                        dest = dest + "0" + Conversion.Hex(srcasc);
                    }
                    offset = srcasc;
                    srcpos = Operators.AddObject(srcpos, 1);
                }
                while (!Operators.ConditionalCompareObjectGreater(srcpos, Strings.Len(src), false));
                // Encrypt = dest
                return dest;
            }
            else
            {
                return "";
            }
        }
        #endregion

        // Public Shared Function Login(userName As String, password As String) As UserLoginInfo

        // 'var context = New ApplicationDbContext();

        // Return New UserLoginInfo()
        // End Function

        public static List<T1> SQLtoLinqCollection<T1>(string sql, enuConnectTarget cnstrTarget, int cmdTimeout = 30)
        {
            string cnstr = "";
            List<T1> retVal = null;
            switch (cnstrTarget)
            {
                case enuConnectTarget.ClinicConn:
                    {
                        cnstr = connStr_clinic;
                        break;
                    }
                case enuConnectTarget.EdocConn:
                    {
                        cnstr = connStr_edoc;
                        break;
                    }

                default:
                    {
                        cnstr = connStr_edoc;
                        break;
                    }
            }

            retVal = SQLtoLinqCollection<T1>(sql, cnstr, cmdTimeout);

            return retVal;
        }

        public static string PropNameFromDbToSys(string nm)
        {
            switch ((nm + "").ToLower() ?? "")
            {
                case "heal_detail_no":
                    {
                        return "HealDetailNo";
                    }

                default:
                    {
                        return nm;
                    }
            }
        }

        public static List<T1> SQLtoLinqCollection<T1>(string sql, string cnstr, int cmdTimeout = 30)
        {
            Microsoft.Data.SqlClient.SqlConnection conn = null;
            if (!string.IsNullOrEmpty(cnstr))
            {
                conn = new Microsoft.Data.SqlClient.SqlConnection(cnstr);
            }
            else
            {
                conn = new Microsoft.Data.SqlClient.SqlConnection(cnstr);
            }

            var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn);
            cmd.CommandTimeout = cmdTimeout;
            List<T1> retVal = null;
            try
            {
                retVal = new List<T1>();
                conn.Open();
                var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    var obj = Activator.CreateInstance<T1>();
                    retVal.Add(obj);

                    for (int i = 0, loopTo = rdr.FieldCount - 1; i <= loopTo; i++)
                    {
                        try
                        {
                            if ((rdr.GetName(i) + "").Substring(0, 1) == "!")
                            {
                                continue;
                            }


                            var pi = obj.GetType().GetProperty(PropNameFromDbToSys(rdr.GetName(i)));
                            if (pi is not null)
                            {
                                if (ReferenceEquals(rdr[i].GetType(), typeof(Guid)))
                                {
                                    if (!Operators.ConditionalCompareObjectEqual(rdr[i], Guid.Empty, false))
                                    {
                                        pi.SetValue(obj, rdr[i], (object[])null);
                                    }
                                }
                                else if (!rdr.IsDBNull(i))
                                {
                                    if (pi.PropertyType.FullName.ToLower().Contains("system.char"))
                                    {
                                        pi.SetValue(obj, Convert.ToChar(rdr[i]), (object[])null);
                                    }
                                    else if (pi.PropertyType.FullName.ToLower().Contains("system.dateonly"))
                                    {
                                        pi.SetValue(obj, DateOnly.Parse(rdr.GetString(i)), (object[])null);
                                    }
                                    else
                                    {
                                        pi.SetValue(obj, rdr[i], (object[])null);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Trace.WriteLine("DataTableToLINQ:Err:" + ex.Message);
                        }
                    }

                }
                if (!rdr.IsClosed)
                {
                    rdr.Close();
                }
                rdr = null;
            }
            catch (Exception ex)
            {
                throw new Exception("SQL Script執行錯誤:" + ex.Message);
            }
            finally
            {
                if (conn is not null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Dispose();
                conn = null;
            }
            return retVal;
        }

        public static byte[] ConvertStreamToByteArry(Stream inputStream)
        {
            byte[] fileData = new byte[(int)(inputStream.Length - 1L + 1)];
            using (var streamReader = new StreamReader(inputStream))
            {
                for (int i = 0, loopTo = (int)(inputStream.Length - 1L); i <= loopTo; i++)
                    fileData[i] = (byte)inputStream.ReadByte();
            }
            return fileData;
        }
    }
}