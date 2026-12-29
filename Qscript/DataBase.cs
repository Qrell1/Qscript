using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Qscript
{
    public class DataBase
    {
        public static string INDICATORtype = "dd";
        public static string INDICATORtypearg = "DWORD";
        public static string INDICATORtypearglow = "dword";
        public static int    INDICATORalign = 4;
        public static string INDICATORtypereg = "eax";
        public static int    MainBitDepth = 32;
        public static int    LongPtrSize = 4;
        public static int    RegsTop = 1;

        public static string StackPtrReg = "esp";
        public static string OnStackPtrReg = "ebp";

        public static string LongAX = "eax";
        public static string LongBX = "ebx";
        public static string LongDX = "edx";
        public static string LongCX = "ecx";
        public static string LongDI = "edi";
        public static string LongSI = "esi";

        public static Dictionary<string, string> types = new Dictionary<string, string>()
        {
            {"int64", "dq"},
            {"int32", "dd"},
            {"int16", "dw"},
            {"int8", "db"},
            {"number", "dd"},
            {"byte", "db"},
            {"string", "du"},
            {"char", "db"},
            {"wchar", "dw"},
            {"float", "dd"},
            {"double", "dq"},
            {"int32_a", "dd"},
            {"bool", "db"},
            {"long", "dd"},
            {"half", "dw"},
            {"function", "dd"},
            {"dq", "dq"},
            {"dd", "dd"},
            {"dw", "dw"},
            {"db", "db"}
        };
        public static Dictionary<string, string> typesarg = new Dictionary<string, string>()
        {
            {"int64", "QWORD"},
            {"int32", "DWORD"},
            {"int16", "WORD"},
            {"int8", "BYTE"},
            {"number", "DWORD"},
            {"byte", "BYTE"},
            {"string", "WORD"},
            {"char", "BYTE"},
            {"wchar", "WORD"},
            {"float", "DWORD"},
            {"double", "QWORD"},
            {"int32_a", "DWORD"},
            {"bool", "BYTE"},
            {"long", "DWORD"},
            {"half", "WORD"},
            {"function", "DWORD"},
            {"dq", "QWORD"},
            {"dd", "DWORD"},
            {"dw", "WORD"},
            {"db", "BYTE"},
            {"QWORD", "QWORD"},
            {"DWORD", "DWORD"},
            {"WORD", "WORD"},
            {"BYTE", "BYTE"},
        };
        public static Dictionary<string, int> aligns = new Dictionary<string, int>()
        {
            {"int64",   8},
            {"int32",   4},
            {"int16",   2},
            {"int8",    1},
            {"number",  4},
            {"byte",    1},
            {"string",  2},
            {"char",    1},
            {"wchar",   2},
            {"float",   4},
            {"double",  8},
            {"int32_a", 4},
            {"bool",    1},
            {"long",    4},
            {"half",    2},
            {"function",4},
            {"dq",      8},
            {"dd",      4},
            {"dw",      2},
            {"db",      1}
        };
        public static Dictionary<string, string> typesregs = new Dictionary<string, string>()
        {
            {"int64",   "rax"},
            {"int32",   "eax"},
            {"int16",   "ax"},
            {"int8",    "al"},
            {"number",   "eax"},
            {"byte",    "al"},
            {"string",  "ax"},
            {"char",    "al"},
            {"wchar",   "ax"},
            {"float",   "eax"},
            {"double",  "rax"},
            {"int32_a", "eax"},
            {"bool",    "al"},
            {"long",    "eax"},
            {"half",    "ax"},
            {"function", "eax"},
            {"dq",      "rax"},
            {"dd",      "eax"},
            {"dw",      "ax"},
            {"db",      "al"}
        };
        public static Dictionary<string, string[]> regs = new Dictionary<string, string[]>()
        {
            {"ah", new string[] {"rax","eax","ax","al"}},
            {"ch", new string[] {"rcx","ecx","cx","cl"}},
            {"dh", new string[] {"rdx","edx","dx","dl"}},
            {"bh", new string[] {"rbx","ebx","bx","bl"}},

            {"al", new string[] {"rax","eax","ax","al"}},
            {"cl", new string[] {"rcx","ecx","cx","cl"}},
            {"dl", new string[] {"rdx","edx","dx","dl"}},
            {"bl", new string[] {"rbx","ebx","bx","bl"}},
            {"dil", new string[] {"rdi","edi","di","ah"}},
            {"sil", new string[] {"rsi","esi","si","ch"}},
            {"spl", new string[] {"rsp","esp","sp","spl"}},
            {"bpl", new string[] {"rbp","ebp","bp","bpl"}},

            {"ax", new string[] {"rax","eax","ax","al"}},
            {"cx", new string[] {"rcx","ecx","cx","cl"}},
            {"dx", new string[] {"rdx","edx","dx","dl"}},
            {"bx", new string[] {"rbx","ebx","bx","bl"}},
            {"di", new string[] {"rdi","edi","di","ah"}},
            {"si", new string[] {"rsi","esi","si","ch"}},
            {"sp", new string[] {"rsp","esp","sp","spl"}},
            {"bp", new string[] {"rbp","ebp","bp","bpl"}},

            {"eax", new string[] {"rax","eax","ax","al"}},
            {"ecx", new string[] {"rcx","ecx","cx","cl"}},
            {"edx", new string[] {"rdx","edx","dx","dl"}},
            {"ebx", new string[] {"rbx","ebx","bx","bl"}},
            {"edi", new string[] {"rdi","edi","di","ah"}},
            {"esi", new string[] {"rsi","esi","si","ch"}},
            {"esp", new string[] {"rsp","esp","sp","spl"}},
            {"ebp", new string[] {"rbp","ebp","bp","bpl"}},
            
            {"rax", new string[] {"rax","eax","ax","al"}},
            {"rcx", new string[] {"rcx","ecx","cx","cl"}},
            {"rdx", new string[] {"rdx","edx","dx","dl"}},
            {"rbx", new string[] {"rbx","ebx","bx","bl"}},
            {"rdi", new string[] {"rdi","edi","di","dil"}},
            {"rsi", new string[] {"rsi","esi","si","sil"}},
            {"rsp", new string[] {"rsp","esp","sp","spl"}},
            {"rbp", new string[] {"rbp","ebp","bp","bpl"}},
            {"r8",  new string[] {"r8",  "r8d", "r8w", "r8b"}},
            {"r9",  new string[] {"r9",  "r9d", "r9w", "r9b"}},

            {"r10", new string[] {"r10", "r10d", "r10w", "r10b"}},
            {"r11", new string[] {"r11", "r11d", "r11w", "r11b"}},
            {"r12", new string[] {"r12", "r12d", "r12w", "r12b"}},
            {"r13", new string[] {"r13", "r13d", "r13w", "r13b"}},
            {"r14", new string[] {"r14", "r14d", "r14w", "r14b"}},
            {"r15", new string[] {"r15", "r15d", "r15w", "r15b"}},

            {"r8d",  new string[] {"r8",  "r8d", "r8w", "r8b"}},
            {"r9d",  new string[] {"r9",  "r9d", "r9w", "r9b"}},
            {"r10d", new string[] {"r10", "r10d", "r10w", "r10b"}},
            {"r11d", new string[] {"r11", "r11d", "r11w", "r11b"}},
            {"r12d", new string[] {"r12", "r12d", "r12w", "r12b"}},
            {"r13d", new string[] {"r13", "r13d", "r13w", "r13b"}},
            {"r14d", new string[] {"r14", "r14d", "r14w", "r14b"}},
            {"r15d", new string[] {"r15", "r15d", "r15w", "r15b"}},

            {"r8w",  new string[] {"r8",  "r8d", "r8w", "r8b"}},
            {"r9w",  new string[] {"r9",  "r9d", "r9w", "r9b"}},
            {"r10w", new string[] {"r10", "r10d", "r10w", "r10b"}},
            {"r11w", new string[] {"r11", "r11d", "r11w", "r11b"}},
            {"r12w", new string[] {"r12", "r12d", "r12w", "r12b"}},
            {"r13w", new string[] {"r13", "r13d", "r13w", "r13b"}},
            {"r14w", new string[] {"r14", "r14d", "r14w", "r14b"}},
            {"r15w", new string[] {"r15", "r15d", "r15w", "r15b"}},

            {"r8b",  new string[] {"r8",  "r8d", "r8w", "r8b"}},
            {"r9b",  new string[] {"r9",  "r9d", "r9w", "r9b"}},
            {"r10b", new string[] {"r10", "r10d", "r10w", "r10b"}},
            {"r11b", new string[] {"r11", "r11d", "r11w", "r11b"}},
            {"r12b", new string[] {"r12", "r12d", "r12w", "r12b"}},
            {"r13b", new string[] {"r13", "r13d", "r13w", "r13b"}},
            {"r14b", new string[] {"r14", "r14d", "r14w", "r14b"}},
            {"r15b", new string[] {"r15", "r15d", "r15w", "r15b"}},
        };
        public static Dictionary<string, string> uregs = new Dictionary<string, string>()
        {
            {"rax", "eax"},
            {"eax", "eax"},
            {"ax",  "eax"},
            {"al",  "eax"},
            {"ah",  "eax"},
            {"rcx", "ecx"},
            {"ecx", "ecx"},
            {"cx",  "ecx"},
            {"cl",  "ecx"},
            {"ch",  "ecx"},
            {"rdx", "edx"},
            {"edx", "edx"},
            {"dx",  "edx"},
            {"dl",  "edx"},
            {"dh",  "edx"},
            {"rbx", "ebx"},
            {"ebx", "ebx"},
            {"bx",  "ebx"},
            {"bl",  "ebx"},
            {"bh",  "ebx"},
            {"rdi", "edi"},
            {"edi", "edi"},
            {"di",  "edi"},
            {"rsi", "esi"},
            {"esi", "esi"},
            {"si",  "esi"},
            {"rsp", "esp"},
            {"esp", "esp"},
            {"sp",  "esp"},
            {"spl", "esp"},
            {"rbp", "ebp"},
            {"ebp", "ebp"},
            {"bp",  "ebp"},
            {"bpl", "ebp"},
            {"r8",  "r8"},
            {"r8d", "r8"},
            {"r8w", "r8"},
            {"r8b", "r8"},
            {"r9", "r9"},
            {"r9d", "r9"},
            {"r9w", "r9"},
            {"r9b", "r9"},
            {"r10", "r10"},
            {"r10d", "r10"},
            {"r10w", "r10"},
            {"r10b", "r10"},
            {"r11", "r11"},
            {"r11d", "r11"},
            {"r11w", "r11"},
            {"r11b", "r11"},
            {"r12", "r12"},
            {"r12d", "r12"},
            {"r12w", "r12"},
            {"r12b", "r12"},
            {"r13", "r13"},
            {"r13d", "r13"},
            {"r13w", "r13"},
            {"r13b", "r13"},
            {"r14", "r14"},
            {"r14d", "r14"},
            {"r14w", "r14"},
            {"r14b", "r14"},
            {"r15", "r15"},
            {"r15d", "r15"},
            {"r15w", "r15"},
            {"r15b", "r15"},
        };
        public static Dictionary<string, int> aregs = new Dictionary<string, int>()
        {
            {"rax", 0},
            {"eax", 1},
            {"ax",  2},
            {"al",  3},
            {"ah",  3},
            {"rcx", 0},
            {"ecx", 1},
            {"cx",  2},
            {"cl",  3},
            {"ch",  3},
            {"rdx", 0},
            {"edx", 1},
            {"dx",  2},
            {"dl",  3},
            {"dh",  3},
            {"rbx", 0},
            {"ebx", 1},
            {"bx",  2},
            {"bl",  3},
            {"bh",  3},
            {"rdi", 0},
            {"edi", 1},
            {"di",  2},
            {"rsi", 0},
            {"esi", 1},
            {"si",  2},
            {"rsp", 0},
            {"esp", 1},
            {"sp",  2},
            {"rbp", 0},
            {"ebp", 1},
            {"bp",  2},
            {"r8",  0},
            {"r8d", 1},
            {"r8w", 2},
            {"r8b", 3},
            {"r9",  0},
            {"r9d", 1},
            {"r9w", 2},
            {"r9b", 3},
            {"r10", 0},
            {"r10d", 1},
            {"r10w", 2},
            {"r10b", 3},
            {"r11",  0},
            {"r11d", 1},
            {"r11w", 2},
            {"r11b", 3},
            {"r12",  0},
            {"r12d", 1},
            {"r12w", 2},
            {"r12b", 3},
            {"r13",  0},
            {"r13d", 1},
            {"r13w", 2},
            {"r13b", 3},
            {"r14",  0},
            {"r14d", 1},
            {"r14w", 2},
            {"r14b", 3},
            {"r15",  0},
            {"r15d", 1},
            {"r15w", 2},
            {"r15b", 3},
        };
        public static Dictionary<string, int> uaregs = new Dictionary<string, int>()
        {
            {"rax", 8},
            {"eax", 4},
            {"ax",  2},
            {"al",  1},
            {"ah",  1},
            {"rcx", 8},
            {"ecx", 4},
            {"cx",  2},
            {"cl",  1},
            {"ch",  1},
            {"rdx", 8},
            {"edx", 4},
            {"dx",  2},
            {"dl",  1},
            {"dh",  1},
            {"rbx", 8},
            {"ebx", 4},
            {"bx",  2},
            {"bl",  1},
            {"bh",  1},
            {"rdi", 8},
            {"edi", 4},
            {"di",  2},
            {"rsi", 8},
            {"esi", 4},
            {"si",  2},
            {"rsp", 8},
            {"esp", 4},
            {"sp",  2},
            {"rbp", 8},
            {"ebp", 4},
            {"bp",  2},
            {"r8",  8},
            {"r8d", 4},
            {"r8w", 2},
            {"r8b", 1},
            {"r9",  8},
            {"r9d", 4},
            {"r9w", 2},
            {"r9b", 1},
            {"r10",  8},
            {"r10d", 4},
            {"r10w", 2},
            {"r10b", 1},
            {"r11",  8},
            {"r11d", 4},
            {"r11w", 2},
            {"r11b", 1},
            {"r12",  8},
            {"r12d", 4},
            {"r12w", 2},
            {"r12b", 1},
            {"r13",  8},
            {"r13d", 4},
            {"r13w", 2},
            {"r13b", 1},
            {"r14",  8},
            {"r14d", 4},
            {"r14w", 2},
            {"r14b", 1},
            {"r15",  8},
            {"r15d", 4},
            {"r15w", 2},
            {"r15b", 1},
        };
        public static Dictionary<int, string> sizes = new Dictionary<int, string>()
        {
            {8, "qword"},
            {4, "dword"},
            {2,  "word"},
            {1,  "byte"},
        };
        public static Dictionary<string, string> regschars = new Dictionary<string, string>()
        {
            {"eax", "a"},
            {"ebx", "b"},
            {"edx", "d"},
            {"ecx", "c"}
        };

        public static int isRightOperator (string operation, CommonNode leftType, CommonNode rightType, ref VarSpace varSpace, ref ProgramNode ast)
        {
            int index = 0;
            foreach (var oper in ast.operatorFunctions)
            {
                if (oper.Key.Item1 == operation &&
                    (
                    (oper.Key.Item2._equals(leftType) && oper.Key.Item3._equals(rightType))
                    || (oper.Key.Item2.token.value.Contains(leftType.token.value) && types.ContainsKey(leftType.token.value) && getTypeSize(oper.Key.Item2, ref ast) == getFormulaNodeSize(leftType, ref varSpace, ref ast) && 
                        oper.Key.Item3.token.value.Contains(rightType.token.value) && types.ContainsKey(rightType.token.value) && getTypeSize(oper.Key.Item3, ref ast) == getFormulaNodeSize(rightType, ref varSpace, ref ast)
                        )
                    ))
                {
                    return index;
                }
                index++;
            }
            return -1;
        }
        //public static int isRightSizeOperator(int index, ref ProgramNode ast)
        //{
        //   
        //}
        public static bool isTypeNodeEquels (CommonNode left,  CommonNode right, ref VarSpace varSpace, ref ProgramNode ast)
        {
            if (left._equals(right)) return true;
            (CommonNode leftType, int leftSize) = getFormulaNodeInfo(left, ref varSpace, ref ast);
            (CommonNode rightType, int rightSize) = getFormulaNodeInfo(right, ref varSpace, ref ast);

            if (leftType._equals(rightType)) return true;
            if (leftSize == rightSize) return true;
            return false;
        }

        public static (CommonNode, int) getFormulaNodeInfo(CommonNode node, ref VarSpace varSpace, ref ProgramNode ast)
        {
            int size = 0;
            CommonNode type = node;
            //try
            //{
                switch (node.type)
                {
                    case NT.OFFSET:
                        (type, size) = getFormulaNodeInfo(node.childs[1], ref varSpace, ref ast);
                        break;
                    case NT.LAMBDA:
                        type = new CommonNode(NT.TYPE, new Token(TT.VAR, "function", node.token.pos));
                        size = LongPtrSize;
                        break;
                    case NT.VAR:
                        type = externGetTypeVar(node, ref varSpace, ref ast);
                        size = getTypeSize(type, ref ast);
                        break;
                    case NT.POSTUNAROPER:
                    case NT.PREUNAROPER:

                    (type, size) = getFormulaNodeInfo(node.childs[0], ref varSpace, ref ast);
                        //type = externGetTypeVar(node.childs[0], ref varSpace, ref ast);
                        //size = getTypeSize(type, ref ast);
                        break;
                    case NT.NUMBER:
                        type = new CommonNode(NT.TYPE, new Token(TT.NUMBER, "int", node.token.pos));
                        size = 4;
                        break;
                    case NT.SIZEOF:
                    case NT.TYPEOF:
                    case NT.ADDRESS:
                        type = new CommonNode(NT.TYPE, new Token(TT.VAR, "int", node.token.pos));
                        size = LongPtrSize;
                        break;
                    case NT.BINOPER:
                        type = new CommonNode(NT.TYPE, new Token(TT.VAR, "int", node.token.pos));
                        size = LongPtrSize;

                        (CommonNode _type1, int _size1) = getFormulaNodeInfo(node.childs[0], ref varSpace, ref ast);
                        (CommonNode _type2, int _size2) = getFormulaNodeInfo(node.childs[1], ref varSpace, ref ast);

                        if (_size1 == _size2 || _type1._equals(_type2)) {
                            type = _type1;    
                            size = _size1;
                        }

                        //Console.WriteLine(_type1.token.value + $" {_type1.type} || {_type2.type} " + _type2.token.value);

                        int temp = isRightOperator(node.token.value, _type1, _type2, ref varSpace, ref ast);
                        if (temp > -1) {
                            string OperatorName = ast.operatorFunctions.ElementAt(temp).Value;
                            type = ast.resualtFunc[OperatorName];
                            size = getTypeSize(ast.resualtFunc[OperatorName], ref ast);
                        }

                        break;
                    case NT.FLOAT:
                    case NT.FLOATOPER:
                    case NT.FLOATBINOPER:
                        type = new CommonNode(NT.TYPE, new Token(TT.FLOAT, "float", node.token.pos));
                        size = LongPtrSize;
                        break;
                    case NT.ASTRING:
                        type = new CommonNode(NT.INDICATOR, new Token(TT.ASTRING, "byte", node.token.pos));
                        size = 1;
                        break;
                    case NT.STRING:
                        type = new CommonNode(NT.INDICATOR, new Token(TT.STRING, "string", node.token.pos));
                        size = LongPtrSize;
                        break;
                    case NT.CHAR:
                        type = new CommonNode(NT.TYPE, new Token(TT.CHAR, "char", node.token.pos));
                        size = 2;
                        break;
                    case NT.BOOL:
                        type = new CommonNode(NT.TYPE, new Token(TT.NUMBER, "int", node.token.pos));
                        size = 1;
                        break;
                    case NT.TYPEOPER:
                    case NT.TYPE: 
                        node.type = NT.TYPE;
                        if (node.token.value == "void")
                        {
                            type = node;
                            size = 0;
                        }
                        else
                        {
                            type = node;
                            size = getTypeSize(type, ref ast);
                        }
                        break;
                    case NT.CALL:
                        if (varSpace.ContainsKey(node.token.value)) type = varSpace.GetType(node.token.value);
                        else if (!ast.resualtFunc.ContainsKey(node.token.value) && isVarOfStruct(node, ref varSpace, ref ast)) type = new CommonNode(NT.TYPE, new Token(TT.NUMBER, "int", node.token.pos));
                        else if (ast.resualtFunc.ContainsKey(node.token.value)) type = ast.resualtFunc[node.token.value];
                        else Syntax.SyntaxError("Вызываемой функции не существует!", node);
                        size = getTypeSize(type, ref ast);
                        break;
                    case NT.JMP:
                        type = new CommonNode(NT.TYPE, new Token(TT.NUMBER, "int", node.token.pos));
                        size = LongPtrSize;
                        break;
                default:
                        type = new CommonNode(NT.TYPE, new Token(TT.NUMBER, "int", node.token.pos));
                        size = LongPtrSize;
                        break;
                }
            //}
            //catch (Exception e) {
            //    Console.WriteLine($"\n{e.Message}\n{e.Data}\n{e.StackTrace}"); Console.ReadKey();
            //    type = new CommonNode(NT.TYPE, new Token(TT.VAR, "int", node.token.pos));
            //    size = 4;
            //}
            return (type, size);
        }
        public static int getFormulaNodeSize(CommonNode node, ref VarSpace varSpace, ref ProgramNode ast)
        {
            return getFormulaNodeInfo(node, ref varSpace, ref ast).Item2;
        }
        public static CommonNode getFormulaNodeType(CommonNode node, ref VarSpace varSpace, ref ProgramNode ast)
        {
            return getFormulaNodeInfo(node, ref varSpace, ref ast).Item1;
        }
        public static CommonNode getFormulaNodeType(CommonNode node, ref Dictionary<string, CommonNode> vars, ref ProgramNode ast)
        {
            VarSpace varSpace = new VarSpace();
            varSpace.VarsSpaces.Push(vars);
            return getFormulaNodeInfo(node, ref varSpace, ref ast).Item1;
        }
        public static int getStructSize(string type, ref ProgramNode ast)
        {
            int size = 0;
            //Console.WriteLine(type);
            foreach (var _var in ast.structs[type].Values)
            {
                //Console.WriteLine("$" + _var.token.value);
                if (_var.childs.Count > 0 && _var.childs[0].type == NT.STATICARRAY)
                {
                    int _size = 1;
                    foreach (var counter in _var.childs[0].childs)
                        if (counter.type == NT.COUNTERARRAY) _size *= Convert.ToInt32(counter.token.value);
                    if (_var.type == NT.INDICATOR) _size *= INDICATORalign;
                    else _size *= (aligns.ContainsKey(_var.token.value) == true) ? aligns[_var.token.value] : getStructSize(_var.token.value, ref ast);
                    size += _size;
                }
                else if (_var.type == NT.INDICATOR) size += LongPtrSize;
                else if (!ast.classUnaligment.Contains(type) && DataBase.types.ContainsKey(_var.token.value))
                {
                    size += INDICATORalign;
                }
                else if (DataBase.types.ContainsKey(_var.token.value))
                {
                    string classsize = DataBase.types[_var.token.value];
                    if (classsize == "dq") size += 8;
                    else if (classsize == "dd") size += 4;
                    else if (classsize == "du") size += 2;
                    else if (classsize == "dw") size += 2;
                    else if (classsize == "db") size += 1;
                }
                else size += getStructSize(_var.token.value, ref ast);
            }
            return size;
        }
        public static int getTypeSize(CommonNode type, ref ProgramNode ast)
        {
            if (type.childs.Count > 0 && type.childs[0].type == NT.STATICARRAY)
            {
                int size = 1;
                foreach (var counter in type.childs[0].childs)
                    if (counter.type == NT.COUNTERARRAY) size *= Convert.ToInt32(counter.token.value);
                size *= (aligns.ContainsKey(type.token.value) == true) ? aligns[type.token.value] : getStructSize(type.token.value, ref ast);
                return size;
            }
            if (type.type == NT.NULL) return LongPtrSize;
            if (type.type == NT.INDICATOR) return LongPtrSize;
            if (aligns.ContainsKey(type.token.value)) return aligns[type.token.value];
            else return getStructSize(type.token.value, ref ast);
        }
        public static CommonNode externGetTypeVar(CommonNode var, ref VarSpace varSpace, ref ProgramNode ast)
        {
            CommonNode type;
            string name = var.token.value;

            if (name.Contains(".") || name.Contains(","))
            {
                int n = 0;
                string[] strs = name.Split('.', ',');
                CommonNode vartype = varSpace.GetType(strs[0]);
                if (vartype == null) Syntax.SyntaxError($"Переменной: {var.token.value} не существует в текущей области видимости!", var);
                string strct = vartype.token.value;

            start:

                if (
                    !ast.structs.ContainsKey(strct) ||
                    !ast.structs[strct].ContainsKey(strs[n + 1])
                    )
                {
                    Console.WriteLine(strct);
                    Syntax.SyntaxError($"Ошибка Поле:{strs[n + 1]} не существует в {strct}", var);
                }
                type = ast.structs[strct][strs[n + 1]];
                strct = type.token.value;

                if (n + 2 != strs.Length) { n++; goto start; } // strct = ProgramAst.structs[strct][strs[n]].token.value; 
            }
            else { type = varSpace.GetType(name); if (type == null) Syntax.SyntaxError($"Переменной: {var.token.value} не существует в текущей области видимости!", var); }
            return type;
        }

        public static bool isVarOfStruct(CommonNode var, ref VarSpace varSpace, ref ProgramNode ast)
        {
            CommonNode type;
            string name = var.token.value;

            if (name.Contains(".") || name.Contains(","))
            {
                int n = 0;
                string[] strs = name.Split('.', ',');
                CommonNode vartype = varSpace.GetType(strs[0]);
                if (vartype == null) return false;//Syntax.SyntaxError($"Переменной: {var.token.value} не существует в текущей области видимости!", var);
                string strct = vartype.token.value;

            start:
                if (
                    !ast.structs.ContainsKey(strct) ||
                    !ast.structs[strct].ContainsKey(strs[n + 1])
                    )
                {
                    return false;
                }
                type = ast.structs[strct][strs[n + 1]];
                strct = type.token.value;

                if (n + 2 != strs.Length) { n++; goto start; } // strct = ProgramAst.structs[strct][strs[n]].token.value; 
            } else { type = varSpace.GetType(name); if (type == null) return false; }// Syntax.SyntaxError($"Переменной: {var.token.value} не существует в текущей области видимости!", var); }

            return true;
        }

        public static void PrintAllStructs (ref ProgramNode ast)
        {
            for (int i = 0; i < ast.structs.Count; i++)
            {
                Console.WriteLine($"[{ast.structs.ElementAt(i).Key}] - ");
                foreach (var child in ast.structs.ElementAt(i).Value)
                {
                    Console.WriteLine($"  [{child.Key}] = {child.Value.token.value}, {child.Value.type}");
                }
            }
        }
    }
}
