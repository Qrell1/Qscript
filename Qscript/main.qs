include "qsrt\qsr.qh"
qsr.init(1024*32)

const DEBUG = true

print ("\nStart Compilation...")

// Memory
print ("\nInit Memory...")
StrMap @HeapFiber strfibers?
strfibers.init()

// Preprocessor
defif true {
// ReadFile
    print ("\nReadFile...")
    string* path = "main.qs"
    FileStream filemain = File.Open(path)
    string* _data = File.ReadAll(filemain)
    string* datamain = replace (_data, "\n", "")
    File.Close(filemain)
// Lexing
    print ("\nMain Lexing...")
    HeapFiber fiber?
    fiber.init(qsr.len_string(datamain) * 4)
    //List* @Token tokens = Lexing(data, fiber)
    strfibers.add("main.qs", fiber)
    mfree(_data)
    mfree(datamain)
}

defif DEBUG == true ..2
print ("\nDebug Tokens")
enumerator int32 i, tokens.Count
{
    Token token = tokens.get(i)
    printq @string("\n" + token.value)
}


read_lineq()
