include "qsrt\qsr.qh"
include "lexer\lexer.qh"
include "parser\parser.qh"

qsr.init(1024*32)

NanoWatcher clock?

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
    string* datamain = File.ReadAll(filemain)
    File.Close(filemain)
// Lexing
    print ("\nMain Lexing...")
    HeapFiber fiber?
    fiber.init(qsr.len_string(datamain) * 4)
    clock.Start()
    Vector @Token ltokens = Lexing(datamain, fiber)
    PostLexing(ltokens)
    float lextime = clock.GetFrame()
    print ("\nLex ns: ") printq @float (lextime)
    strfibers.add("main.qs", fiber)
    mfree(datamain)
}

// Parse
print ("\nParser...")
parse(ltokens)

//defif false ..2
print ("\nDebug Tokens")
ltokens.for_each(lambda -> (Token* token) => {
    print ("\n| Token: ") print (token.value) print (" type : ") print (token.type)
})



read_lineq()
