using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Qscript
{
    enum arg
    { 
        r,v,m,n,c,o,t,s
    }

    public class patternNode {
        public string key;
        public string value;

        public patternNode(string _key, string _value) { key = _key; value = _value; }
    }
    public class inst
    {
        public string value = "";
        public List<patternNode> pattern = new List<patternNode>();

        public override string ToString() 
        {
            string resualt = value + " ";
            int i = 0;
            bool flag = true;
            foreach (patternNode node in pattern)
            {
                if (node.key == "t" && !flag) flag = true;
                else if (node.key == "t") continue;
                else flag = false;

                resualt += node.value;
                i++;
            }
            if (resualt.Length > 0) resualt.Remove(resualt.Length - 1);
            if (resualt.Replace(" ", "").Length == 0) resualt = "";
            if (resualt.Length > 0) resualt += "\n";
            return resualt;
        }
    }

    // str
    // NODE INSTRACT -> ARGS (m,v,r,c)
    public static class PostGen
    {
        public static readonly Dictionary<string, string> match = new Dictionary<string, string>()
        {
            //{ "r", "(eax|edx|ebx|ecx|esi|edi|esp|ebp)"},
            { "t", " "},
            { "ri", @".reg[0-9]*[!?a-zA-Z]*"},
            { "r", @"\b(rax|rdx|rbx|rcx|rsi|rdi|rsp|rbp|eax|edx|ebx|ecx|esi|edi|esp|ebp|sil|dil|spl|bpl|r10d|r10w|r10b|r11d|r11w|r11b|r12d|r12w|r12b|r13d|r13w|r13b|r14d|r14w|r14b|r15d|r15w|r15b|r8d|r8w|r8b|r9d|r9w|r9b|r10|r11|r12|r13|r14|r15|al|bl|dl|cl|ah|bh|dh|ch|dx|ax|bx|cx|si|di|sp|bp|r8|r9|r10|r11|r12|r13|r14|r15)\b"},
            //{ "c", @"\b[A-Z_A-Z_]+[0-9]*\b"},
            { "i", "\\.?[a-zA-Z_][a-zA-Z0-9_]*\\:"},//"\\.[a-z\\.A-Z_][a-z\\.A-Z\\.0-9_]*\\:" },
            //{ "m", "\\[[^\\[\\]]+\\]" },
            //{ "m", "\\[[a-zA-Z0-9\\+\\-]+\\]" },
            { "m", "\\[[^\\[\\]]+\\]" },
            //{ "m", @"\b\[^\[\]+\]\b" },
            //{ "m", @"\[^\[\]+\]" },
            { "v", @"\b[\\.a-z\\.A-Z_][\\.a-z\\.A-Z\\.0-9_]*\b" },
            //{ "c", @"(\b[A-Z_A-Z_]+[0-9]*\b|\$)"},
            //{ "c", @"\b[A-Z_A-Z_]+[0-9]*\b"},
            { "n", "-?[0-9]+" },
            { "o", "(/|\\*|\\-|\\+)"},
            { "s", "'[^'']*'" },
            { "ts", "(\\.|\\,)"},
            { "fg", "(\\{|\\})"},
            { "l", "(\n|\t)"}
            
            //{ "cm", @";^\[\]"}
        };
        public static readonly string[] registers =
        {
                /*"rax",
                "rdx",
                "rbx",
                "rcx",
                "rsi",
                "rdi",
                "rsp",
                "rbp",
                "eax",
                "edx",
                "ebx",
                "ecx",
                "esi",
                "edi",
                "esp",
                "ebp",
                "al",
                "dx",
                "bx",
                "cx",
                "si",
                "di",
                "sp",
                "bp",*/
                "rax", "eax", "ax", "al", "ah", "rbx", "ebx", "bx", "bl", "bh", "rcx", "ecx", "cx", "cl", "ch", "rdx", "edx", "dx", "dl", "dh", "rsi", "esi", "si", "sil", "rdi", "edi", "di","dil", "rbp", "ebp", "bp", "bpl", "rsp", "esp", "sp", "spl", "r8", "r8d", "r8w", "r8b", "r9", "r9d", "r9w", "r9b", "r10", "r10d", "r10w", "r10b", "r11", "r11d", "r11w", "r11b", "r12", "r12d", "r12w", "r12b", "r13", "r13d", "r13w", "r13b", "r14", "r14d", "r14w", "r14b", "r15", "r15d", "r15w", "r15b"
        };

        public static ProgramNode ProgramAst;

        //public static  pattern1;// = {{  }, {" mov","m","eax" }};
        //public static List<> patterns;
        static PostGen ()
        {

        }

        public static objProgram PostTranslation(objProgram _objProgram, ProgramNode _ProgramAst)
        {
            //Console.WriteLine(_objProgram.procData.ToString());
            objProgram objProgramResualt = new objProgram();
            objProgramResualt.stringsConsts = _objProgram.stringsConsts;
            objProgramResualt.macroData = _objProgram.macroData;
            objProgramResualt.codeData = _objProgram.codeData;
            objProgramResualt.includes = _objProgram.includes;
            
            ProgramAst = _ProgramAst;

            int line = 0;
            Dictionary<string, string> varGlobal = new Dictionary<string, string>();
            objProgramResualt.data = new StringData();
            for (int i = 0; i < _objProgram.data.Length; i++)
            {
                try
                {
                    string[] strs = _objProgram.data.Data[i].Split(' ');
                    if (strs.Length == 1 && strs[0].Trim().Last() == ':')
                    {
                        if (!varGlobal.ContainsKey(strs[0].Remove(strs[0].Length-1, 1))) varGlobal.Add(strs[0].Remove(strs[0].Length - 1, 1), "dd");
                    }
                    if (!varGlobal.ContainsKey(strs[0])) varGlobal.Add(strs[0], strs[1]);
                    if (strs[1].First() == '*') strs[1] = "dd";
                    string str = string.Empty;
                    foreach (string s in strs) str += s + " ";
                    objProgramResualt.data.Append(str);
                } catch { objProgramResualt.data.Append(_objProgram.data.Data[i]); }
            }

            int oldline = 0;
            int passes = 0;
            

            Task t1 = Task.Run(() => ProcDataCode());
            Task t2 = Task.Run(() => CodeDataCode());
            Task t3 = Task.Run(() => MacroDataCode());

            Task.WaitAll(t1, t2, t3);

            async Task ProcDataCode ()
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("ProcData...");
                Console.ResetColor();

                StringData procData = new StringData();
                List<inst> procList = LexInstructs(_objProgram.procData);
                procList = LexInstructs(RegisterMachine(procList, true));
                //objProgramResualt.procData = Translation(procList, varGlobal);
                //procList.Clear();
                //procList = LexInstructs(objProgramResualt.procData);
                objProgramResualt.procData = new StringData();
                objProgramResualt.procData = IndicatorsCorrection(procList, varGlobal);
                objProgramResualt.procData = TranslationS(LexInstructs(objProgramResualt.procData), varGlobal);
                line = objProgramResualt.procData.Data.Count;
                oldline = line;
                passes = 0;
                do
                {
                    oldline = line;
                    Console.WriteLine($"Start Translation ..{passes} '{line}");
                    objProgramResualt.procData = Translation(LexInstructs(objProgramResualt.procData), varGlobal);
                    line = objProgramResualt.procData.Data.Count;
                    passes++; // qsr out -arch=x86_64
                } while (false);//(line != oldline);
                                //objProgramResualt.procData = TranslationS(LexInstructs(objProgramResualt.procData), varGlobal);
            }

            async Task CodeDataCode()
            {
                StringData codeData = new StringData();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("CodeData...");
                Console.ResetColor();
                List<inst> codeList = LexInstructs(_objProgram.codeData);
                codeList = LexInstructs(RegisterMachine(codeList, false));
                //objProgramResualt.codeData = Translation(codeList, varGlobal);
                //codeList = LexInstructs(objProgramResualt.codeData);
                //objProgramResualt.codeData = Translation(codeList, varGlobal);
                //codeList.Clear();
                //codeList = LexInstructs(objProgramResualt.codeData);
                objProgramResualt.codeData = IndicatorsCorrection(codeList, varGlobal);
                objProgramResualt.codeData = TranslationS(LexInstructs(objProgramResualt.codeData), varGlobal);
                line = objProgramResualt.codeData.Data.Count;
                oldline = line;
                passes = 0;
                do
                {
                    oldline = line;
                    Console.WriteLine($"Start Translation ..{passes} '{line}");
                    //objProgramResualt.codeData = Translation(LexInstructs(objProgramResualt.codeData), varGlobal);
                    line = objProgramResualt.codeData.Data.Count;
                    passes++;
                } while (false);//(oldline != line);
                //objProgramResualt.codeData = TranslationS(LexInstructs(objProgramResualt.codeData), varGlobal);
            }

            async Task MacroDataCode()
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("MacroData...");
                Console.ResetColor();
                List<inst> macroList = LexInstructs(RegisterMachine(LexInstructs(_objProgram.macroData), true));
                objProgramResualt.macroData = IndicatorsCorrection(macroList, varGlobal);
                objProgramResualt.macroData = TranslationS(LexInstructs(objProgramResualt.macroData), varGlobal);
                //objProgramResualt.codeData = _objProgram.codeData;
            }

            return objProgramResualt;
        }

        public static List<inst> LexInstructs (StringData data)
        {
            List<inst> resualtList = new List<inst>();
            string str;
            string instruct;
            for (int i = 0; i < data.Length; i++)
            {
                str = data.Data[i];
                str = str.Trim();
                instruct = str.Split(' ')[0];
                if (str.StartsWith(";")) continue;
                int pos = instruct.Length;
                inst patt = new inst();
                patt.value = instruct.Replace("\t", "").Replace("\n", "");
                while (true)
                {
                    if (pos >= str.Length) break;
                    bool done = false;
                    foreach (var key in match)
                    {
                        Match regx = Regex.Match(str.Substring(pos), "^" + key.Value);
                        if (regx.Success && !string.IsNullOrEmpty(regx.Value))
                        {
                            patt.pattern.Add(new patternNode(key.Key, regx.Value));
                            pos += regx.Value.Length;
                            done = true;
                        }
                    }
                    //if (!done) pos++;
                }
                //List<patternNode> clearingList = new List<patternNode>();
                //for (int j = 0; j < patt.pattern.Count; j++)
                //{ if (patt.pattern[j].key != "t" && patt.pattern[j].key != "l") clearingList.Add(patt.pattern[j]); // && patt.pattern[j].key != "ts"
                //}
                //patt.pattern = clearingList;
                resualtList.Add(patt);
            }
            return resualtList;
        }
        public static Dictionary<string, string> CheakRegisterFunctions(List<inst> instructs)
        {
            bool func = false;
            string funcName = string.Empty;

            List<string> regs = new List<string>();

            Dictionary<string, string> resualt = new Dictionary<string, string>();

            for (int i = 0; i < instructs.Count; i++)
            {
                inst _inst = instructs[i];
                if (_inst.value ==  "proc" || _inst.value == "proci")
                {
                    foreach (var pat in _inst.pattern) { if (pat.key == "v") {  func = true; funcName = pat.value.Trim(); break; } }
                }

                if (func)
                {
                    foreach (var pat in _inst.pattern)
                    {
                        if (pat.key == "r" && !regs.Contains(pat.value))
                            regs.Add(pat.value);
                        else if (pat.key == "m")
                        {
                            string[] strs = pat.value.Remove(pat.value.Length-1, 1).Remove(0,1).Split('+','-','*','/',' ');
                            foreach (var str in strs)
                            {
                                string _str = str.Trim();
                                if (registers.Contains(_str) && !regs.Contains(_str)) regs.Add(_str);
                            }
                        }
                    }
                }

                if (_inst.value == "endp")
                {
                    func = false;

                    string regsStr = string.Empty;
                    foreach (var reg in regs) regsStr += reg + "|";
                    regsStr = regsStr.Remove(regsStr.Length-1, 1);

                    resualt.Add(funcName, regsStr);
                    regs = new List<string>();
                    funcName = string.Empty;
                }

            }

            return resualt;
        }
        public static StringData RegisterMachine(List<inst> instructs, bool line, Dictionary<string, string> functionRegisterData=null)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Start RegisterMachine...");
            Console.ResetColor();
            StringData resualt = new StringData();
            Dictionary<string, string> tableForms = new Dictionary<string, string>();
            Dictionary<string, string> tableRegisters = new Dictionary<string, string>();
            Dictionary<string, string> tableSafeRegisters = new Dictionary<string, string>();
            Dictionary<string, int> timelineRegisters = new Dictionary<string, int>();
            List<string> tasks = new List<string>();
            // ну ладно esi будет спец регистром пока что только для корректировки указателей

            string[] asmRegisters = { "ecx", "edx", "ebx", "edi", };

            if (DataBase.MainBitDepth == 32)
            {
                asmRegisters = new string[] { "ecx", "edx", "ebx", "edi", };
                if (line) asmRegisters = new string[] { "ebx", "ecx", "edx", "edi" };
            } else if (DataBase.MainBitDepth == 64)
            {
                asmRegisters = new string[] { "rcx", "rdx", "rbx", "rdi", "r8", "r9", "r10", "r11", "r12", "r13", "r14", "r15"};
                if (line) asmRegisters = new string[] { "rbx", "rcx", "rdx", "rdi", "r8", "r9", "r10", "r11", "r12", "r13", "r14", "r15"};
            }

            //string[] asmRegisters = { "ecx", "edx", "ebx", "edi", };
            //if (line) asmRegisters = new string[] { "ebx", "ecx", "edx", "edi" };

            Random rand = new Random();
            void removeRegTask (string task)
            {
                if (!tasks.Contains(task)) return;
                tasks.Remove(task);
            }
            bool regUsed (string reg)
            {
                int count = 0;
                if (tasks.Contains(reg)) return true;
                foreach (var value in tableRegisters.Values)
                {
                    if (value == reg) count++;
                }
                return (count > 1) ? true : false;
            }
            (string, string) getFreeReg (string reg)
            {
                string r;
                if (reg.EndsWith("!"))
                {
                    return (DataBase.LongAX, DataBase.LongAX);
                }
                if (reg.EndsWith("safe"))
                {
                    for (int i = 0; i < asmRegisters.Length; i++)
                    {
                        if (!tableSafeRegisters.ContainsValue(asmRegisters[i])) return (asmRegisters[i], asmRegisters[i]);
                    }
                    r = asmRegisters[rand.Next(0, 4)];
                    return (r,r);
                }
                else if (reg.EndsWith("qword") || reg.EndsWith("dword"))
                {
                    string regType = reg.Substring(reg.Length-5);
                    int regSize = (regType == "qword") ? 0 : 1;
                    reg = reg.Replace(regType, "");
                    if (reg.EndsWith("!"))
                    {
                        return (DataBase.regs[DataBase.LongAX][regSize], DataBase.LongAX);
                    }

                    string regReturn = string.Empty;
                    for (int i = 0; i < asmRegisters.Length; i++)
                    {
                        if (!tableRegisters.ContainsValue(asmRegisters[i])) regReturn = asmRegisters[i];
                    } if (regReturn == string.Empty) regReturn = asmRegisters[rand.Next(0, 5)];

                    return (DataBase.regs[regReturn][regSize], regReturn);
                }
                else if (reg.EndsWith("word") || reg.EndsWith("byte"))
                {
                    string regType = reg.Substring(reg.Length - 4);
                    int regSize = (regType == "word") ? 2 : 3;
                    reg = reg.Replace(regType, "");
                    if (reg.EndsWith("!"))
                    {
                        return (DataBase.regs[DataBase.LongAX][regSize], DataBase.LongAX);
                    }

                    string regReturn = string.Empty;
                    for (int i = 0; i < asmRegisters.Length; i++)
                    {
                        if (regType == "byte" && (asmRegisters[i] == "esi" || asmRegisters[i] == "edi")) continue;
                        if (!tableRegisters.ContainsValue(asmRegisters[i])) regReturn = asmRegisters[i];
                    }
                    if (regReturn == string.Empty) regReturn = asmRegisters[rand.Next(0, 5)];

                    return (DataBase.regs[regReturn][regSize], regReturn);
                }
                else if (reg.EndsWith("x") || reg.EndsWith("l") || reg.EndsWith("h"))
                {
                    string regPrefer = reg.Remove(0, 4);
                    string number = string.Empty;
                    try
                    {
                        for (int i = 0; i < regPrefer.Length; i++)
                        {
                            number += regPrefer[i];
                            int temp = Convert.ToInt32(number);
                        }
                    } catch { number = number.Remove(number.Length-1, 1); }
                    regPrefer = regPrefer.Replace(number, "");

                    if (!tableRegisters.ContainsValue(regPrefer)) return (regPrefer, DataBase.uregs[regPrefer]);
                    else return (regPrefer, "push" + DataBase.uregs[regPrefer]);
                }

                for (int i = 0; i < asmRegisters.Length; i++)
                {
                    if (!tableRegisters.ContainsValue(asmRegisters[i])) return (asmRegisters[i], asmRegisters[i]);
                }
                r = asmRegisters[rand.Next(0, 4)];
                return (r, "push" + r);
            }
            for (int i = 0; i < instructs.Count; i++)
            {
                inst _inst = instructs[i];
                foreach (var pat in _inst.pattern)
                {
                    if (pat.key == "ri")
                    {
                        if (!timelineRegisters.ContainsKey(pat.value)) timelineRegisters.Add(pat.value, i);
                        else timelineRegisters[pat.value] = i;
                    }
                    else if (pat.key == "m")
                    {
                        string[] strs = pat.value.Remove(pat.value.Length-1,1).Remove(0,1).Split('+','-','*','/',' ');
                        foreach (string str in strs)
                        {
                            string strtrim = str.Trim();
                            if (strtrim.StartsWith(".reg"))
                            {
                                if (!timelineRegisters.ContainsKey(strtrim)) timelineRegisters.Add(strtrim, i);
                                else timelineRegisters[strtrim] = i;
                            }
                        }
                    }
                }
            }
    
            string s1, s2;

            for (int i = 0; i < instructs.Count; i++)
            {
                inst _inst = instructs[i];
                //if (_inst.value == "precall") continue;
                if (_inst.value == "precall")
                {
                    /*foreach (var reg in tableRegisters)
                    {
                        if (!tasks.Contains(reg.Value))
                        {
                            List<string> data = new List<string>();
                            bool _break = false;
                            List<inst> insts = LexInstructs(resualt);
                            Console.WriteLine($"---PRECALL--- [{resualt.Data[0]}] {{{resualt.Data.Count}}} ({resualt.Data.Last()})");
                            //data.Add(insts.Last().ToString());
                            for (int j = insts.Count-1; j >= 0; j--)
                            {
                                if (_break)
                                {
                                    data.Add(InstructConcat(insts[j]));
                                    continue;
                                }

                                inst tempInst = insts[j];
 
                                foreach (var pat in tempInst.pattern)
                                {
                                    if (pat.key == "r" && pat.value == reg.Value)
                                    {
                                        data.Add($"push {reg.Value}\n");
                                        _break = true;
                                        //break;
                                    }
                                    else if (pat.key == "m")
                                    {
                                        string[] strs = pat.value.Remove(pat.value.Length-1, 1).Remove(0,1).Split('+','-','*','/',' ');
                                        foreach (string _str in strs)
                                        {
                                            string strtrim = _str.Trim();
                                            if (strtrim == reg.Value)
                                            {
                                                data.Add($"push {reg.Value}\n");
                                                _break = true;
                                                break;
                                            }
                                        }
                                    }
                                    if (_break) break;
                                }

                                data.Add(InstructConcat(insts[j]));
                            } foreach (string str in data) { Console.WriteLine(str); }
                            data.Reverse();
                            //resualt.Data.Clear();
                            resualt.Data = data;
                            tasks.Add(reg.Value);
                            //Console.WriteLine(resualt.ToString()); Console.ReadLine();
                        }
                    }*/
                    continue;
                }

                foreach (var pat in _inst.pattern)
                {
                    if (pat.key == "ri")
                    {
                        if (!tableRegisters.ContainsKey(pat.value) && !tableSafeRegisters.ContainsKey(pat.value))
                        {
                            if (pat.value.EndsWith("safe"))
                            {
                                (s1, s2) = getFreeReg(pat.value);
                                tableSafeRegisters.Add(pat.value, s2);
                                tableForms.Add(pat.value, s1);
                            }
                            else
                            {
                                (string freeReg, string fullReg) = getFreeReg(pat.value);
                                tableRegisters.Add(pat.value, (fullReg.StartsWith("push")) ? fullReg.Remove(0, 4).ToString() : fullReg);
                                tableForms.Add(pat.value, freeReg);
                            }
                            //if (freeReg.StartsWith("push")) resualt.Append($"push {freeReg.Remove(0,4)}\n");
                        } else
                        {
                            /*if (regUsed(tableRegisters[pat.value]))
                            {
                                resualt.Append($"pop {tableRegisters[pat.value]}\n");
                                removeRegTask(tableRegisters[pat.value]);
                            }*/
                        }
                        string oldReg = pat.value;
                        if (oldReg.EndsWith("safe")) pat.value = tableForms[oldReg];
                        else pat.value = tableForms[oldReg];
                        pat.key = "r";
                        if (oldReg.EndsWith("safe") && timelineRegisters[oldReg] == i) tableSafeRegisters.Remove(oldReg);
                        else if (timelineRegisters[oldReg] == i) { tableRegisters.Remove(oldReg); tableForms.Remove(oldReg); }
                    }
                    else if (pat.key == "m")
                    {
                        string[] strs = pat.value.Remove(pat.value.Length - 1, 1).Remove(0, 1).Split('+', '-', '*', '/', ' ');
                        foreach (string str in strs)
                        {
                            string strtrim = str.Trim();
                            if (strtrim.StartsWith(".reg"))
                            {
                                if (!tableRegisters.ContainsKey(strtrim) && !tableSafeRegisters.ContainsKey(strtrim))
                                {
                                    if (pat.value.EndsWith("safe"))
                                    {
                                        (s1, s2) = getFreeReg(pat.value);
                                        tableSafeRegisters.Add(strtrim, s2);
                                        tableForms.Add(strtrim, s1);
                                        continue;
                                    }
                                    else
                                    {
                                        (s1, s2) = getFreeReg(pat.value);
                                        tableRegisters.Add(strtrim, (s2.StartsWith("push")) ? s2.Remove(0, 4).ToString() : s2);
                                        tableForms.Add(strtrim, s1);
                                    }
                                }
                                else
                                {
                                    /*if (regUsed(tableRegisters[strtrim]))
                                    {
                                        resualt.Append($"pop {tableRegisters[strtrim]}\n");
                                        removeRegTask(tableRegisters[strtrim]);
                                    }*/
                                }
                                if (strtrim.EndsWith("safe")) pat.value = pat.value.Replace(strtrim, tableForms[strtrim]);
                                else pat.value = pat.value.Replace(strtrim, tableForms[strtrim]);
                                if (strtrim.EndsWith("safe") && timelineRegisters[strtrim] == i) { tableSafeRegisters.Remove(strtrim); tableForms.Remove(strtrim); }
                                else if (timelineRegisters[strtrim] == i) { tableRegisters.Remove(strtrim); tableForms.Remove(strtrim); }
                            }
                        }
                    }
                }

                resualt.Append(_inst.ToString());
            }
            //Console.WriteLine(resualt.ToString()); Console.ReadLine();
            return resualt;
        }
        public static StringData IndicatorsCorrection(List<inst> instructs, Dictionary<string, string> vars)
        {
            /*
             * Создать Строки Данных
             * Пробежаться по всем строкам
             * Пробежаться по всем патерннам 
             * И найти работу над памятью
             */
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Start IndicatorsCorrection...");
            Console.ResetColor();
            StringData resualt = new StringData();
            List <string> args = new List<string>();
            Dictionary <string, string> varsmemory = new Dictionary<string, string>();
            Dictionary <string, string> varsmemorytypes = new Dictionary<string, string>();
            int localvarsoffset = 0;
            int argssize = 0;
            int localvarssize = 0;
            Dictionary<string, string> oldVars = new Dictionary<string, string>();
            for (int i = 0; i < instructs.Count; i++)
            {
                try
                {
                    inst _inst = instructs[i];
                    (List<patternNode> patterns, string str) = GetPattern(_inst);// = new List<patternNode>();
                    //foreach (var child in _inst.pattern) if (child.key != "t" && child.key != "ts") patterns.Add(child);

                    //if (patterns.Count == 0 && _inst.value.EndsWith(":") && !_inst.value.StartsWith("."))
                    //{
                    //    _inst.value = "." + _inst.value;
                    //}

                    // proceture preparing
                    // // proc Name arg1:DWORD arg2:WORD
                    if (_inst.value == "proc" || _inst.value == "proci")
                    {
                        oldVars = new Dictionary<string, string>(vars);
                        
                        localvarsoffset = 0;
                        argssize = 0;
                        varsmemory.Clear();
                        varsmemorytypes.Clear();
                        string resualtProcString = $"{patterns[0].value}: ";//$"proc {patterns[0].value} ";
                        localvarssize = Convert.ToInt32(patterns[1].value);

                        /*
                         push ebp
                         mov ebp, esp
                         */
                        if (_inst.value == "proc")
                        {
                            resualtProcString += $"\n    push {DataBase.OnStackPtrReg}\n    mov {DataBase.OnStackPtrReg}, {DataBase.StackPtrReg}\n    sub {DataBase.StackPtrReg}, {((localvarssize == 0) ? "0" : Convert.ToString(localvarssize))}\n";
                            /*
                            push edi
                            mov edi, esp; edi = начало выделенной области
                            xor eax, eax
                            mov ecx, 100 / 4; 25 dword'ов = 100 байт
                            rep stosd
                            pop edi
                            */
                            if (localvarssize == 4)
                                resualtProcString += $"    mov {DataBase.INDICATORtypearglow}[{DataBase.OnStackPtrReg}-4], 0\n";
                            else if (localvarssize == 8)
                                resualtProcString += $"    mov {DataBase.INDICATORtypearglow}[{DataBase.OnStackPtrReg}-4], 0\n    mov {DataBase.INDICATORtypearglow}[{DataBase.OnStackPtrReg}-8], 0\n";
                            else if (localvarssize != 0)
                                resualtProcString += $"    push {DataBase.LongDI}\n    mov {DataBase.LongDI}, {DataBase.StackPtrReg}\n    xor {DataBase.LongAX}, {DataBase.LongAX}\n    mov {DataBase.LongCX}, {localvarssize / 4}\n    rep stosd\n    pop {DataBase.LongDI}\n";


                            for (int j = 2; j < patterns.Count; j++)
                            {
                                //Console.WriteLine(patterns[j].value);
                                //Console.WriteLine(patterns[j+1].value);
                                patterns[j].value = patterns[j].value.Remove(patterns[j].value.Length - 1, 1);

                                if (patterns[j + 1].value[0] == '*')
                                {
                                    if (vars.ContainsKey(patterns[j].value))
                                    { vars[patterns[j].value] = "*" + patterns[j + 2].value; }
                                    else { vars.Add(patterns[j].value, "*" + patterns[j + 2].value); }
                                    //resualtProcString += $" {patterns[j].value}:DWORD ,";
                                    varsmemory.Add(patterns[j].value, $"{DataBase.OnStackPtrReg}+{argssize + 8}");
                                    argssize += DataBase.LongPtrSize;
                                    j++;
                                }
                                else if (!DataBase.typesarg.ContainsValue(patterns[j + 1].value))
                                {
                                    //Console.WriteLine(patterns[j + 1].value + " : " + patterns[j].value);
                                    //resualtProcString += $" {patterns[j].value}:DWORD ,";
                                    if (vars.ContainsKey(patterns[j].value))
                                    { vars[patterns[j].value] = "*" + patterns[j + 1].value; }
                                    else { vars.Add(patterns[j].value, "*" + patterns[j + 1].value); }
                                    varsmemory.Add(patterns[j].value, $"{DataBase.OnStackPtrReg}+{argssize + 8}");
                                    argssize += DataBase.LongPtrSize;
                                }
                                else
                                {
                                    //resualtProcString += $" {patterns[j].value}:{patterns[j + 1].value} ,";
                                    if (vars.ContainsKey(patterns[j].value))
                                    { vars[patterns[j].value] = patterns[j + 1].value; }
                                    else { vars.Add(patterns[j].value, patterns[j + 1].value); }
                                    varsmemory.Add(patterns[j].value, $"{DataBase.OnStackPtrReg}+{argssize + 8}");
                                    argssize += DataBase.LongPtrSize;
                                }
                                args.Add(patterns[j].value);
                                j++;
                            }
                            if (patterns.Count > 1) resualtProcString = resualtProcString.Remove(resualtProcString.Length - 1, 1);
                        } 
                        //Console.WriteLine("Resualt Proc - " + resualtProcString);
                        resualt.Append(resualtProcString + "\n");
                        if (_inst.value == "proci") resualt.Append("pusha\n");
                        continue;
                    }

                    // endp preparing
                    if (_inst.value == "endp" || _inst.value == "endpi")
                    {
                        foreach (var child in args)
                        {
                            vars.Remove(child);
                        }
                        args.Clear();
                        /*
                         mov esp, ebp
                         pop ebp
                         ret
                         */
                        vars.Clear();
                        vars = new Dictionary<string, string>(oldVars);
                        oldVars.Clear();
                        if (_inst.value == "endp")
                        {
                            resualt.Append($"    add {DataBase.StackPtrReg}, {((localvarssize == 0) ? "0" : Convert.ToString(localvarssize))}");
                            resualt.Append($"    mov {DataBase.StackPtrReg}, {DataBase.OnStackPtrReg}\n");
                            resualt.Append($"    pop {DataBase.OnStackPtrReg}\n");
                            resualt.Append($"    ret\n\n");
                        } else
                        {
                            resualt.Append("    mov dx, 0x20\n");
                            resualt.Append("    mov al, 0x20\n");
                            resualt.Append("    out dx, al\n");
                            resualt.Append("    popa\n");
                            resualt.Append("    iretd\n\n");
                        }
                        continue;
                    }

                    // local vars
                    // // local Name dd 0
                    if (_inst.value == "local" || _inst.value == "mlocal")
                    {

                        //string resualtLocalString = $"local {patterns[0].value.Trim()} ";
                        //Console.WriteLine(resualtLocalString + " || " + patterns[1]);
                        if (patterns[1].value.Trim().First() == '+')
                        {
                            localvarsoffset += Convert.ToInt32(patterns[3].value.Trim());
                            //resualt.Append($"{patterns[0].value.Trim()} equ ebp-{localvarsoffset}\n");
                            //resualtLocalString += $" dd 0\n";
                            if (!vars.ContainsKey(patterns[0].value)) vars.Add(patterns[0].value.Trim(), patterns[2].value.Trim());
                            else vars[patterns[0].value] = patterns[2].value.Trim();
                            varsmemorytypes.Add($"{DataBase.OnStackPtrReg}-{localvarsoffset}", patterns[2].value.Trim());
                            varsmemory.Add(patterns[0].value.Trim(), $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                        } else if (patterns[1].value.Trim().First() == '*')
                        {
                            localvarsoffset += 4;
                            //resualtLocalString += $" dd 0\n";
                            if (!vars.ContainsKey(patterns[0].value)) vars.Add(patterns[0].value.Trim(), "*" + patterns[2].value);
                            else vars[patterns[0].value] = "*" + patterns[2].value;
                            varsmemorytypes.Add($"{DataBase.OnStackPtrReg}-{localvarsoffset}", "*" + patterns[2].value.Trim());
                            varsmemory.Add(patterns[0].value.Trim(), $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                        }
                        else if (!DataBase.typesregs.ContainsKey(patterns[1].value.Trim()))
                        {
                            void localingStaticStruct (string root, string prefix, bool aligment = true)
                            {
                                if (ProgramAst.classUnaligment.Contains(root)) aligment = false;
                                Dictionary<string, CommonNode> fields = ProgramAst.structs[root];
                                foreach (var field in fields.Reverse())
                                {
                                    if (field.Value.childs.Count == 1 && field.Value.childs[0].type == NT.STATICARRAY)
                                    {
                                        int size_ = 1;
                                        foreach (var counter in field.Value.childs[0].childs)
                                            if (counter.type == NT.COUNTERARRAY) size_ *= Convert.ToInt32(counter.token.value);
                                        if (field.Value.type == NT.INDICATOR) size_ *= DataBase.INDICATORalign;
                                        else size_ *= (DataBase.aligns.ContainsKey(field.Value.token.value) == true) ? DataBase.aligns[field.Value.token.value] : DataBase.getStructSize(field.Value.token.value, ref ProgramAst);
                                        localvarsoffset += size_;
                                        varsmemorytypes.Add($"{DataBase.OnStackPtrReg}-{localvarsoffset}", field.Value.token.value);
                                        varsmemory.Add(prefix + field.Key, $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                                        vars.Add(prefix + field.Key, field.Value.token.value);
                                    } else if (field.Value.type == NT.INDICATOR)
                                    {
                                        //Console.WriteLine("\\  " +  prefix + field.Key);
                                        localvarsoffset += 4;
                                        varsmemorytypes.Add($"{DataBase.OnStackPtrReg}-{localvarsoffset}", "*" + field.Value.token.value);
                                        varsmemory.Add(prefix + field.Key, $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                                        vars.Add(prefix + field.Key, "*" + field.Value.token.value);
                                    } else if (ProgramAst.structs.ContainsKey(field.Value.token.value))
                                    {
                                        //Console.WriteLine("#" + prefix + field.Key);
                                        localingStaticStruct(field.Value.token.value, prefix + field.Key + ".");
                                        varsmemory.Add(prefix + field.Key, $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                                        vars.Add(prefix + field.Key, field.Value.token.value);
                                    } else {
                                        if (aligment) localvarsoffset += 4;
                                        else localvarsoffset += DataBase.aligns[field.Value.token.value];
                                        //Console.WriteLine("||  " + prefix + field.Key);
                                        varsmemorytypes.Add($"{DataBase.OnStackPtrReg}-{localvarsoffset}", field.Value.token.value);
                                        varsmemory.Add(prefix + field.Key, $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                                        vars.Add(prefix + field.Key, field.Value.token.value);
                                    }
                                }
                            }
                            //Console.WriteLine(":::::::: " + patterns[0].value.Trim());

                            localingStaticStruct(patterns[1].value.Trim(), patterns[0].value.Trim() + ".");
                            vars.Add(patterns[0].value.Trim(), patterns[1].value.Trim());
                            //varsmemorytypes.Add($"ebp-{localvarsoffset+4}", patterns[1].value.Trim());
                            varsmemory.Add(patterns[0].value.Trim(), $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                        } else
                        {
                            localvarsoffset += 4;
                            //resualtLocalString += $" {patterns[1].value} 0\n";
                            if (!vars.ContainsKey(patterns[0].value)) vars.Add(patterns[0].value.Trim(), patterns[1].value.Trim());
                            else vars[patterns[0].value] = patterns[1].value.Trim();
                            varsmemorytypes.Add($"{DataBase.OnStackPtrReg}-{localvarsoffset}", patterns[1].value.Trim());
                            varsmemory.Add(patterns[0].value.Trim(), $"{DataBase.OnStackPtrReg}-{localvarsoffset}");
                        }
                        //if (_inst.value[0] != 'm') resualt.Append(resualtLocalString);
                        //if (_inst.value == "local") resualt.Append($"mov dword[ebp-{localvarsoffset}],0\n");

                        continue;
                    }

                    // memory preparing
                    // // mov eax, [List.Node.next]
                    for (int j = 0; j < _inst.pattern.Count; j++)
                    {
                        if ((_inst.pattern[j].key == "m")
                            && !_inst.pattern[j].value.Contains("+")
                            && !_inst.pattern[j].value.Contains("-")
                            && !_inst.pattern[j].value.Contains("*")
                            && !_inst.pattern[j].value.Contains("/")
                            //&& _inst.value != "lea"
                            && _inst.value != "lidt"
                            )
                        {
                            string resualtMemory = string.Empty;
                            string memory = _inst.pattern[j].value.Trim().Remove(0, 1);
                            memory = memory.Remove(memory.Length - 1, 1);
                            string[] strs = memory.Split('.', ',');
                            string type = string.Empty;
                            string typeVar = string.Empty;
                            string ParentType;
                            NT ParentTypeIndicator = NT.TYPE;

                            if (DataBase.uaregs.ContainsKey(strs[0]))
                            {
                                continue;
                            }

                            if (strs.Length >= 2)
                            {
                                //Console.WriteLine("var: " + strs[0]);
                                type = vars[strs[0]];
                                //if (type.First() == '*') { resualtMemory += "eax" + " + "; resualt.Append($"mov eax, [{strs[0]}]\n"); }
                                //else resualtMemory += strs[0];

                                ParentType = type;

                                if (type[0] == '*')
                                {
                                    ParentType = ParentType.Remove(0, 1);
                                    ParentTypeIndicator = NT.INDICATOR;
                                } else ParentTypeIndicator = NT.TYPE;

                                string temp = strs[0];
                                if (ParentTypeIndicator == NT.INDICATOR)
                                {
                                    if (varsmemory.ContainsKey(temp))
                                    {
                                        temp = varsmemory[temp];
                                    }
                                }
                                //if (varsmemory.ContainsKey(temp))
                                //{
                                //    temp = varsmemory[temp];
                                //}
                                for (int k = 1; k < strs.Length; k++)
                                {
                                    //Console.WriteLine("$" + strs[k]);
                                    if (ParentTypeIndicator == NT.TYPE)
                                    {
                                        temp += $".{strs[k]}";
                                        //Console.WriteLine("++ " + temp);
                                    } else
                                    {
                                        if (varsmemory.ContainsKey(temp))
                                        {
                                            temp = varsmemory[temp];
                                        }
                                        resualt.Append($"mov {DataBase.LongSI}, {DataBase.INDICATORtypearglow} [{temp}]\n");
                                        temp = $"{DataBase.LongSI} + {ParentType}.{strs[k]}";
                                        //Console.WriteLine("-- " + temp);
                                    }
                                    ParentTypeIndicator = ProgramAst.structs[ParentType][strs[k]].type;
                                    ParentType = ProgramAst.structs[ParentType][strs[k]].token.value;
                                }
                                resualtMemory = temp;
                                if (varsmemory.ContainsKey(temp.Trim()))
                                {
                                    resualtMemory = varsmemory[temp];
                                }
                                /*
                                 temp = [ ]"point.{str[1]}"
                                 eaxFlag = true // первый * в eax
                                 ebxUse = false // Использовали? сохранили!
                                 || [ ] |non last| temp += ".{str[n]}"
                                 || [*] |non last| mov (eaxFlag)?<eax|ebx>, [temp]; temp = "eax + ParentType.value" && eaxFlag = !eaxFlag  

                                   Point[ ].X[ ]
                                   [Point.X]

                                   -
                                   push ebx??
                                   push eax
                                   1step: temp = "Point"
                                   2step: mov eax, [Point]; temp = "eax + Point2D.X"
                                   finalStepResualt => resualt = temp
                                   
                                   pop if eaxFlag = false "eax" if eaxFlag = true && ebxUse = true "ebx"
                                   use, [m]
                                   

                                 || [ ] last
                                 || [*] last 
                                 */
                                /*for (int k = 1; k < strs.Length; k++)
                                {
                                    //Console.WriteLine(strs[k] + " | " + type);
                                    if (type.First() == '*' || typeVar == "INDICATOR")
                                    {
                                        if (type.First() == '*') type = type.Remove(0, 1);
                                        if (k + 1 < strs.Length)
                                        {
                                            resualtMemory += $"{type}.{strs[k]}";
                                            //resualt.Append($"mov eax, [{resualtMemory}]\n");
                                            //resualtMemory = "eax";
                                        }
                                        else resualtMemory += $"{type}.{strs[k]}";
                                    }
                                    else resualtMemory += $" + {type}." + strs[k] + "+";
                                    //Console.WriteLine("-- " + strs[k] + " | " + type);
                                    typeVar = ProgramAst.structs[type][strs[k]].type.ToString();
                                    type = ProgramAst.structs[type][strs[k]].token.value;
                                }
                                if (resualtMemory.EndsWith("+")) resualtMemory = resualtMemory.Remove(resualtMemory.Length - 1, 1);*/
                            }
                            else
                            {
                                resualtMemory = strs[0];
                                type = vars[strs[0]];

                                ParentType = type;
                                if (ParentType[0] == '*')
                                {
                                    ParentType = ParentType.Remove(0, 1);
                                    ParentTypeIndicator = NT.INDICATOR;
                                }
                                if (varsmemory.ContainsKey(resualtMemory))
                                {
                                    resualtMemory = varsmemory[resualtMemory];
                                }
                                //ParentTypeIndicator = ProgramAst.structs[ParentType][strs[1]].type;
                                //ParentType = ProgramAst.structs[ParentType][strs[1]].token.value;
                            }

                            string _size = string.Empty;
                            //if (DataBase.typesarg.ContainsKey(ParentType) && ParentTypeIndicator == NT.INDICATOR)
                            //    _size = DataBase.typesarg[ParentType].ToLower();
                            //else 
                            if (varsmemory.ContainsKey(resualtMemory.Trim()))
                            {
                                resualtMemory = varsmemory[resualtMemory.Trim()];
                            }
                            if (ParentTypeIndicator == NT.INDICATOR) _size = DataBase.INDICATORtypearglow;
                            else if (DataBase.typesarg.ContainsKey(ParentType)) _size = DataBase.typesarg[ParentType].ToLower();
                            else _size = DataBase.INDICATORtypearglow;

                            _inst.pattern[j].value = $"[" + resualtMemory + "]";
                            string _ins = InstructConcat(_inst);

                            if (!_ins.Contains(" qword") && !_ins.Contains(" dword")
                                && !_ins.Contains(" word") && !_ins.Contains(" byte")  && _inst.value != "lea")
                                //&& InstructPattern(str, "?|rm"))
                            { _inst.pattern[j].value = $" {_size} [" + resualtMemory + "]"; }
                            //else { _inst.pattern[j].value = $" {_size} [" + resualtMemory + "]"; }
                            //else 
                            //_inst.pattern[j].value = $" [" + resualtMemory + "]";
                            //if (type == string.Empty) type = vars[strs[0]];
                            //if (type != string.Empty) 
                            for (int k = 0; k < _inst.pattern.Count; k++)
                            {

                                if (_inst.pattern[k].key == "r")
                                {
                                    string size = string.Empty;
                                    int sizeIndex = 0;

                                    if (ParentTypeIndicator == NT.INDICATOR) size = DataBase.INDICATORtypearglow;
                                    else if (DataBase.typesarg.ContainsKey(ParentType)) size = DataBase.typesarg[ParentType].ToLower();
                                    else size = "";

                                    switch (size)
                                    {
                                        case "qword": sizeIndex = 0; break;
                                        case "dword": sizeIndex = 1; break;
                                        case "word": sizeIndex = 2; break;
                                        case "byte": sizeIndex = 3; break;
                                        default: sizeIndex = 1; break;
                                    }

                                    if (_inst.value != "call" && _inst.value != "lea" && _inst.value != "movsx")
                                    {
                                        _inst.pattern[k].value = DataBase.regs[DataBase.uregs[_inst.pattern[k].value]][sizeIndex];
                                        for (int h = 0; h < _inst.pattern.Count; h++)
                                        {
                                            if (_inst.pattern[h].key == "r")
                                                _inst.pattern[h].value = DataBase.regs[DataBase.uregs[_inst.pattern[h].value]][sizeIndex];
                                            else if (_inst.pattern[h].key == "m" && _inst.value == "mov" && !_inst.ToString().Contains("word") && !_inst.ToString().Contains("byte"))
                                            {
                                                _inst.pattern[h].value = _size + " " + _inst.pattern[h].value;
                                            }
                                        }
                                    }
                                }
                                /*if (patterns[0].key == "r"
                                    && _inst.pattern[k].key == "r"
                                    && _inst.pattern[k].value != "esi"
                                    && _inst.pattern[k].value != "edi"
                                    && !_inst.pattern[k].value.StartsWith("e")) _inst.value = (_inst.value == "mov") ? "movzx" : _inst.value;*/
                                //if (_inst.pattern[k].key == "r" && _inst.value == "mov" && !_inst.pattern[k].value.Contains("e")) _inst.value = "movzx";
                            }
                        }
                    }

                    string _ins1 = InstructConcat(_inst);
                    if (!_ins1.Contains(" qword") && !_ins1.Contains(" dword")
                                && !_ins1.Contains(" word") && !_ins1.Contains(" byte")
                                && 
                                InstructPattern(str, "mov|m?")) // && !InstructPattern(_ins1, "?|rm")
                    {
                        //Console.WriteLine(str);
                        string _sizeLeft = _inst.pattern[0].value.Trim();
                        string sizeLeft = string.Empty;
                        string typeLeft;

                        int index = _inst.pattern[0].value.IndexOf($"{DataBase.OnStackPtrReg}-");
                        if (index != -1)
                        {
                            string outstring = $"{DataBase.OnStackPtrReg}-";
                            for (int a = index; a < _inst.pattern[0].value.Length-index-1; a++)
                            {
                                if (_inst.pattern[0].value[a] >= '0' && _inst.pattern[0].value[a] <= '9')
                                {
                                    outstring += _inst.pattern[0].value[a];
                                }
                                else break;
                            }
                            typeLeft = varsmemorytypes[outstring];
                            switch (typeLeft)
                            {
                                case "dq": sizeLeft = "qword"; break;
                                case "dd": sizeLeft = "dword"; break;
                                case "dw": sizeLeft = "word";  break;
                                case "db": sizeLeft = "byte";  break;
                                default: sizeLeft = DataBase.INDICATORtypearglow; break;
                            }
                        }

                        int index2 = _inst.pattern[0].value.IndexOf("ebp+");
                        
                        if (index2 == -1 && index == -1) { resualt.Append(InstructConcat(_inst)); continue; }
                        else index = index2;

                        if (index != -1)
                        {
                            string outstring = $"{DataBase.OnStackPtrReg}+";
                            for (int a = index; a < _inst.pattern[0].value.Length - index; a++)
                            {
                                if (_inst.pattern[0].value[a] >= '0' && _inst.pattern[0].value[a] <= '9')
                                {
                                    outstring += _inst.pattern[0].value[a];
                                }
                                else break;
                            }
                            typeLeft = varsmemorytypes[outstring];
                            switch (typeLeft)
                            {
                                case "dq": sizeLeft = "qword"; break;
                                case "dd": sizeLeft = "dword"; break;
                                case "dw": sizeLeft = "word"; break;
                                case "db": sizeLeft = "byte"; break;
                                default: sizeLeft = DataBase.INDICATORtypearglow; break;
                            }
                        }
                        //for (int s = 0; s < _inst.pattern.Count; s++)
                        //{
                        //    if (_inst.pattern[s].key == "m")
                        //        _inst.pattern[s].value =  $"{sizeLeft} " + _inst.pattern[s].value;
                        //}
                        //string fdsfdf = varsmemorytypes.;

                        resualt.Append($"mov {sizeLeft} {_inst.pattern[0].value}, {_inst.pattern[1].value}\n");
                        continue;
                    }

                    resualt.Append(InstructConcat(_inst));
                }
                catch (Exception e)
                {
                    //if (e.ToString().Contains("Элемент с тем же ключом уже был добавлен."))
                    //Console.WriteLine(e.ToString());
                    //Console.ReadLine();
                    resualt.Append(instructs[i].ToString());
                }
            }

            return resualt;
        }

        public static StringData TranslationS (List<inst> instructs, Dictionary<string, string> varGlobal)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Start Alignment...");
            Console.ResetColor();
            StringData resualt = new StringData();

            for (int i = 0; i < instructs.Count; i++)
            {
                inst _instuct = instructs[i];
                (List<patternNode> pattern1, string str) = GetPattern(_instuct);

                //if (_instuct.value == "mov" && pattern1.Count == 2 && pattern1[0].value == "rax" && (pattern1[1].value == "r15" || pattern1[1].value == "r15d"))
                //{
                //    Console.WriteLine($"--{pattern1[0].value}-{pattern1[0].key} | {pattern1[1].value}-{pattern1[1].key}");
                //}
                //if (i >= 0 && i <= 200) Console.WriteLine(_instuct.ToString());
                

                if (_instuct.value == "push" && pattern1[0].key == "r")
                {
                    resualt.Append($"push {DataBase.regs[pattern1[0].value][DataBase.RegsTop]}\n");
                    continue;
                }
                if (_instuct.value == "pop" && pattern1[0].key == "r")
                {
                    resualt.Append($"pop {DataBase.regs[pattern1[0].value][DataBase.RegsTop]}\n");
                    continue;
                }

                if (_instuct.value == "mov" && InstructPattern(str, "mov|mr"))
                {
                    //Console.WriteLine(InstructConcat(_instuct));
                    int _sizeRight = DataBase.uaregs[pattern1[1].value.Trim()];
                    string sizeRight = string.Empty;
                    switch (_sizeRight)
                    {
                        case 8: sizeRight = "qword"; break;
                        case 4: sizeRight = "dword"; break;
                        case 2: sizeRight = "word"; break;
                        case 1: sizeRight = "byte"; break;
                    }
                    //Console.WriteLine($"mov {sizeRight} {pattern1[0].value}, {pattern1[1].value} ------- {_sizeRight} {sizeRight}\n");
                    resualt.Append($"mov {sizeRight} {pattern1[0].value}, {pattern1[1].value}\n");
                    continue;
                }
                //if (InstructPattern(str, "mov|rm"))
                //{
                //    string size = DataBase.uaregs[pattern1[1].value.Trim()];
                //    resualt.Append($"mov {pattern1[0].value}, {size} {pattern1[1].value}\n");
                //    continue;
                //}
                if (_instuct.value == "mov" && InstructPattern(str, "mov|rvm"))
                {
                    //Console.WriteLine(InstructConcat(_instuct));
                    string _size = pattern1[1].value.Trim();
                    int size;
                    switch (_size)
                    {
                        case "qword": size = 0; break;
                        case "dword": size = 1; break;
                        case "word":  size = 2; break;
                        case "byte":  size = 3; break;
                        default: size = 1; break;
                    }
                    string newReg;
                    if (size == DataBase.aregs[pattern1[0].value.Trim()]) newReg = pattern1[0].value.Trim();
                    else newReg = DataBase.regs[pattern1[0].value.Trim()][size];
                    //Console.WriteLine($"mov {sizeRight} {pattern1[0].value}, {pattern1[1].value} ------- {_sizeRight} {sizeRight}\n");
                    resualt.Append($"mov {newReg}, {pattern1[1].value} {pattern1[2].value}\n");
                    continue;
                }
                if (_instuct.value == "mov" && InstructPattern(str, "mov|vmr"))
                {
                    string _size = pattern1[0].value.Trim();
                    int size;
                    switch (_size)
                    {
                        case "qword": size = 0; break;
                        case "dword": size = 1; break;
                        case "word": size = 2; break;
                        case "byte": size = 3; break;
                        default: size = 1; break;
                    }
                    string newReg = DataBase.regs[pattern1[2].value.Trim()][size];
                    //Console.WriteLine($"mov {sizeRight} {pattern1[0].value}, {pattern1[1].value} ------- {_sizeRight} {sizeRight}\n");
                    resualt.Append($"mov {pattern1[0].value} {pattern1[1].value}, {newReg}\n");
                    continue;
                }

                if (DataBase.MainBitDepth == 64 && InstructPattern(str, "call|m"))
                {
                    resualt.Append($"mov {DataBase.LongSI}, {pattern1[0].value}\n");
                    resualt.Append($"call {DataBase.LongSI}\n");
                    continue;
                }

                if (_instuct.value == "mov" && InstructPattern(str, "mov|rr"))
                {
                    string reg1 = DataBase.regs[DataBase.uregs[pattern1[0].value]][DataBase.aregs[pattern1[1].value]];
                    resualt.Append($"mov {reg1}, {pattern1[1].value}\n");
                    continue;
                }
                if (_instuct.value == "movd" && InstructPattern(str, "movd|vr") && DataBase.aregs[pattern1[1].value] == 0)
                {
                    resualt.Append($"movd {pattern1[0].value}, {DataBase.regs[DataBase.uregs[pattern1[1].value]][1]}\n");
                    continue;
                }
                if (_instuct.value == "movd" && InstructPattern(str, "movd|rv") && DataBase.aregs[pattern1[0].value] == 0)
                {
                    resualt.Append($"movd {DataBase.regs[DataBase.uregs[pattern1[0].value]][1]}, {pattern1[1].value}\n");
                    continue;
                }
                if (_instuct.value == "movsx" && InstructPattern(str, "movsx|rr") && DataBase.aregs[pattern1[1].value] == 1)
                {
                    resualt.Append($"movsxd {pattern1[0].value}, {pattern1[1].value}\n");
                    continue;
                }
                if (_instuct.value == "movzx" && InstructPattern(str, "movzx|rr") && DataBase.aregs[pattern1[1].value] == 1)
                {
                    resualt.Append($"movzxd {pattern1[0].value}, {pattern1[1].value}\n");
                    continue;
                }

                resualt.Append(InstructConcat(_instuct));
            }

            return resualt;
        }
        public static StringData Translation (List<inst> instructs, Dictionary<string, string> varGlobal)
        {
            StringData resualt = new StringData();
            bool func = false;
            Dictionary<string, string> varLocal = new Dictionary<string, string>();
            List<string> args = new List<string>();
            for (int i = 0; i < instructs.Count; i++)
            {
                inst _instuct = instructs[i];
                inst _instructSecond = null;
                bool done = false;
                try
                {
                    _instructSecond = instructs[i + 1];

                    (List<patternNode> pattern1, string str) = GetPattern(_instuct);
                    (List<patternNode> pattern2, string str2) = GetPattern(_instructSecond);

                    bool flagI = true;
                    if (pattern1.Count == pattern2.Count)
                    {
                        for (int p = 0; p < pattern1.Count; p++)
                        {
                            if (pattern1[p].value == pattern2[p].value) { }
                            else { flagI = false; }
                        }

                        if (flagI && _instuct.value == _instructSecond.value && _instuct.value != "push" && _instuct.value != "pop")
                        {
                            resualt.Append(InstructConcat(_instuct));
                            i++;
                            continue;
                        }
                    }

                    if (InstructPattern(str, "?|rr") && _instuct.value != "call" && _instuct.value != "out" && _instuct.value != "in" && _instuct.value != "lea")
                    {  // sizeLeft == 4 & sizeRight == 1
                        int sizeLeft = DataBase.uaregs[pattern1[0].value];
                        int sizeRight = DataBase.uaregs[pattern1[1].value];
                        //if (pattern1[0].value == "rax" && pattern1[1].value == "r15d") Console.WriteLine(_instuct.ToString());
                        if (sizeRight > sizeLeft)
                        {
                            string reg = DataBase.regs[pattern1[1].value][DataBase.aregs[pattern1[0].value]];
                            bool flag = false;
                            for(int f = 0; f < _instuct.pattern.Count; f++)
                            {
                                if (_instuct.pattern[f].key == "r" && !flag) flag = true;
                                else if (_instuct.pattern[f].key == "r") _instuct.pattern[f].value = reg;
                            }
                        }
                        if (sizeRight < sizeLeft)
                        {
                            //if (pattern1[0].value == "rax" && pattern1[1].value == "r15d") Console.WriteLine(_instuct.ToString());
                            if (_instuct.value == "movsx")
                            {

                            }
                            else if (_instuct.value == "movzx")
                            {
                                
                            }
                            else if (_instuct.value == "mov")
                            {
                                _instuct.value = "movsx";
                            }
                            else
                            {
                                string reg = DataBase.regs[DataBase.uregs[pattern1[1].value]][DataBase.aregs[pattern1[0].value]];
                                //reg = DataBase.regs[DataBase.uregs[pattern1[0].value]][1];
                                //resualt.Append($"movsx {reg}, {pattern1[1].value}");

                                bool flag = false;
                                for (int f = 0; f < _instuct.pattern.Count; f++)
                                {
                                    if (_instuct.pattern[f].key == "r" && !flag) flag = true;
                                    else if (_instuct.pattern[f].key == "r") _instuct.pattern[f].value = reg;
                                }

                                //resualt.Append(InstructConcat(_instuct));
                                //continue;
                                //resualt.Append($"xor {reg}, {reg}");
                            }
                            resualt.Append(_instuct.ToString());
                            continue;
                        }
                    }

                    if (pattern1.Count == pattern2.Count && pattern1.Count == 2 && _instuct.value == _instructSecond.value &&
                        pattern1[0].value == pattern2[1].value && pattern1[1].value == pattern2[0].value)
                    {
                        resualt.Append(InstructConcat(_instuct)); i++;
                        continue;
                    }
                    if (_instuct.value == "imul" && pattern1[1].key == "n"  && Convert.ToInt32(pattern1[1].value) == 2)
                    {
                        resualt.Append($"shl {pattern1[0].value}, 1\n");
                        continue;
                    }
                    if (_instuct.value == "imul" && pattern1[1].key == "n" && Convert.ToInt32(pattern1[1].value) == 4)
                    {
                        resualt.Append($"shl {pattern1[0].value}, 2\n");
                        continue;
                    }
                    if (_instuct.value == "imul" && pattern1[1].key == "n" && Convert.ToInt32(pattern1[1].value) == 8)
                    {
                        resualt.Append($"shl {pattern1[0].value}, 3\n");
                        continue;
                    }

                    if (InstructPattern(str, "mov|rn") && InstructPattern(str2, "shl|rn") && InstructCmpReg(pattern1, pattern2))
                    {
                        int value = Convert.ToInt32(pattern1[1]) << Convert.ToInt32(pattern2[1]);
                        resualt.Append($"mov {pattern1[0]}, {value}\n");
                        continue;
                    }
                    if (InstructPattern(str, "mov|rn") && InstructPattern(str2, "shr|rn") && InstructCmpReg(pattern1, pattern2))
                    {
                        int value = Convert.ToInt32(pattern1[1]) >> Convert.ToInt32(pattern2[1]);
                        resualt.Append($"mov {pattern1[0]}, {value}\n");
                        continue;
                    }

                    /*if (_instuct.value == "mov" && pattern1[0].key == "m" && 
                        pattern1[1].key == "r" && pattern2[0].key == "r" && pattern1[1].value == pattern2[0].value)
                    {
                        continue;
                    }*/
                    // |case1| -- global
                    //if (InstructPattern(str, str2) && _instuct.value == "mov")
                    //{
                    //resualt.Append(InstructConcat(_instuct)); i++;
                    //continue;
                    //}
                    // |case1| -- cmp
                    if (InstructPattern(str, "mov|rm") && InstructPattern(str2, "cmp|rn") && InstructCmpReg(pattern1, pattern2))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "m"))); i++;
                        //continue;
                    }
                    // |case2| -- cmp
                    if (InstructPattern(str, "mov|rm") && InstructPattern(str2, "cmp|rc") && InstructCmpReg(pattern1, pattern2))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "m"))); i++;
                        //continue;
                    }
                    // |case3| - cmp
                    if (InstructPattern(str, "mov|rn") && InstructPattern(str2, "cmp|rm") && InstructCmpReg(pattern1, pattern2))
                    {
                        resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "n"))); i++;
                        continue;
                    }
                    // |case4| - cmp - not realistic
                    if (InstructPattern(str, "mov|rr") && InstructPattern(str2, "cmp|r?") && InstructCmpReg(pattern1, pattern2))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "r", 1))); i++;
                        //continue;
                    }
                    // |case5| - cmp
                    if (InstructPattern(str, "mov|rc") && InstructPattern(str2, "cmp|r?") && InstructCmpReg(pattern1, pattern2))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "c"))); i++;
                        //continue;
                    }
                    // |case6| - call
                    if (InstructPattern(str, "mov|rm") && InstructPattern(str2, "push|r") && InstructCmpReg(pattern1, pattern2))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "m"))); i++;
                        //continue;
                    }
                    // |case7| - call
                    if (InstructPattern(str, "mov|rv") && InstructPattern(str2, "push|r") && InstructCmpReg(pattern1, pattern2))
                    {
                        resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "v"))); i++;
                        continue;
                    }
                    // |case8| - call
                    if (InstructPattern(str, "mov|rn") && InstructPattern(str2, "push|r") && InstructCmpReg(pattern1, pattern2))
                    {
                        resualt.Append(InstructConcat(CopyArgInstruct(_instructSecond, _instuct, "n"))); i++;
                        continue;
                    }
                    // |case9| - void
                    if (InstructPattern(str, "mov|rm") && InstructPattern(str2, "mov|rr") && InstructCmpReg(pattern1, pattern2, 1))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instuct, _instructSecond, "r"))); i++;
                        //continue;
                    }
                    if (InstructPattern(str, "mov|rn") && InstructPattern(str2, "mov|rr") && InstructCmpReg(pattern1, pattern2, 1))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instuct, _instructSecond, "r"))); i++;
                        //continue;
                    }
                    // |case10| - void
                    if (InstructPattern(str, "mov|rc") && InstructPattern(str2, "mov|rr") && InstructCmpReg(pattern1, pattern2, 1))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instuct, _instructSecond, "r"))); i++;
                        //continue;
                    }
                    // |case11| - void
                    if (InstructPattern(str, "pop|r") && InstructPattern(str2, "mov|mr") && InstructCmpReg(pattern1, pattern2, 1))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instuct, _instructSecond, "m"))); i++;
                        //continue;
                    }
                    // |case12| - void
                    if (InstructPattern(str, "mov|rr") && InstructPattern(str2, "mov|rr") && InstructCmpReg(pattern1, pattern2, 1))
                    {
                        //resualt.Append(InstructConcat(CopyArgInstruct(_instuct, _instructSecond, "r"))); i++;
                        //continue;
                    }

                    // |case13| - void
                    if (InstructPattern(str, "mov|rn") && InstructPattern(str2, "push|n") && pattern1[1].value == pattern2[0].value)
                    {
                        //resualt.Append(InstructConcat(_instructSecond)); i++;
                        //continue;
                    }

                    // |case14| - void
                    if (InstructPattern(str, "mov|mr") && InstructPattern(str2, "mov|rm") && pattern1[1].value == pattern2[0].value)
                    {
                        //resualt.Append(InstructConcat(_instuct)); i++;
                        //continue;
                    }
                }
                catch { }
                resualt.Append(InstructConcat(_instuct));
            }

            return resualt;
        }

        public static StringData TranslationPushPop(List<inst> instructs, Dictionary<string, string> varGlobal)
        {
            throw new NotImplementedException();
            StringData resualt = new StringData();
            Stack<Dictionary<string, bool>> pushregs = new Stack<Dictionary<string, bool>>();

            for (int i = 0; i < instructs.Count; i++)
            {
                inst _instuct = instructs[i];
                
                if (pushregs.Count == 0)
                {
                    resualt.Append(InstructConcat(_instuct));
                    continue;
                }

                if (_instuct.value == "push")
                {
                    int j = i + 1;
                    (List<patternNode> pattern, string str) = GetPattern(_instuct);
                    string value = pattern[0].value;
                    bool flag = false;
                    while (true)
                    {
                        if (instructs[j].value == "pop") break;
                        (List<patternNode> _pattern, string _str) = GetPattern(instructs[j]);
                        foreach (var pat in _pattern)
                        {
                            if (pat.value == value) flag = true;
                        }
                        j++;
                    }
                    if (flag)
                    {

                    }
                    continue;
                }
            }

            return resualt;
        }

        public static string GetReg (string type)
        {
            return DataBase.typesregs[type];
        }
        public static (List<patternNode>, string) GetPattern (inst _instruct)
        {
            List<patternNode> pattern1 = new List<patternNode>();

            string str = _instruct.value + "|";
            foreach (var key in _instruct.pattern) { if (key.key == "ts" || key.key == "t") continue; str += key.key; pattern1.Add(key); }

            return (pattern1, str);
        }
        public static inst CopyArgInstruct (inst left, inst right, string patt, int index = 0)
        {
            int pos = 0;
            for (int i = 0; i < right.pattern.Count; i++)
            {
                if (right.pattern[i].key == patt && index == 0) { pos = i; break; }
                else if (right.pattern[i].key == patt && index != 0) index--;
            }
            int pos2 = 0;
            while (true)
            {
                if (left.pattern[pos2].key.Equals("t") || left.pattern[pos2].key.Equals("ts")) pos2++;
                else break;
            }
            left.pattern[pos2] = right.pattern[pos];
            return left;
        }
        public static bool InstructPattern(string str, string patt)
        {
            string istr = str.Split('|')[0];
            string ipatt = patt.Split('|')[0];
            if (ipatt == "?") ipatt = "?";
            else if (ipatt != istr) return false;

            char[] cstr = str.Split('|')[1].ToCharArray();
            char[] cpatt = patt.Split('|')[1].ToCharArray();

            if (cstr.Length != cpatt.Length) return false;

            if (cpatt[0] == '~') return true;
            for (int i = 0; i < cstr.Length; i++)
            {
                if (cpatt[i] == '?') continue;
                else if (cpatt[i] == cstr[i]) { continue; }
                else return false;
            }
            return true;
        }
        public static bool InstructCmpReg (List<patternNode> pattern1, List<patternNode> pattern2, int i = 0)
        {
            if ((pattern1[0].key == "r" && pattern2[i].key == "r") && pattern1[0].value == pattern2[i].value) return true;
            return false;
        }
        public static bool InstructCmp (inst left, inst right)
        {
            for (int i = 0; i < left.pattern.Count; i++)
            {
                if (left.pattern[i].key != right.pattern[i].key) return false;
            }
            return true;
        }
        public static string InstructConcat (inst instruct)
        {
            string resualt = instruct.value + " ";
            int i = 0;
            bool flag = true;
            foreach (patternNode node in instruct.pattern)
            {
                //if (node.key == "t") continue;
                if (node.key == "t" && !flag) flag = true;
                else if (node.key == "t") continue;
                else flag = false;

                resualt += node.value; //+ " ";
                i++;
                //if (i < instruct.pattern.Count && i != 1) resualt += ", ";
            }
            if (resualt.Length > 0) resualt.Remove(resualt.Length - 1); 
            if (resualt.Replace(" ", "").Length == 0) resualt = "";
            if (resualt.Length > 0) resualt += "\n";
            return resualt;
        }
    }
}
